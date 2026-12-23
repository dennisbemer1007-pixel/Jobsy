using System.Security.Cryptography;
using System.Text;
using Jobsy.Core.Entities.Scholen;
using Jobsy.Core.Enums;
using Jobsy.Core.Scholen;
using Jobsy.Core.Scholen.MboHbo;
using Jobsy.Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Jobsy.Infrastructure.Scholen;

public interface IPupilCodeService
{
    Task<IReadOnlyList<PupilCode>> GenerateAsync(int count, SchoolClass schoolClass, CancellationToken cancellationToken = default);

    string LookupHash(string normalizedCode);

    string Protect(string normalizedCode);

    string? Unprotect(string protectedPayload);

    string ParentLookupHash(string normalizedParentCode);

    string ProtectParent(string normalizedParentCode);

    string? UnprotectParent(string? protectedPayload);

    void AssignNewParentCode(PupilCode row, ISet<string> usedParentHashes);

    Task EnsureParentCodesForClassAsync(Guid schoolClassId, CancellationToken cancellationToken = default);

    Task<(PupilCode? Code, string? Error)> ResetParentCodeAsync(
        PupilCode code,
        CancellationToken cancellationToken = default);

    Task<PupilCode> ReplaceAsync(PupilCode existing, CancellationToken cancellationToken = default);
}

public sealed class PupilCodeService : IPupilCodeService
{
    public const string ProtectPurpose = "Scholen.PupilCode";
    public const string ParentProtectPurpose = "Scholen.ParentCode";
    private const string ParentHashPurposePrefix = "parent-v1:";
    private const string DevKeyFileName = "scholen-code-hmac.key";

    private readonly JobsyDbContext _db;
    private readonly IDataProtector _protector;
    private readonly IDataProtector _parentProtector;
    private readonly byte[] _hmacKey;

    public PupilCodeService(
        JobsyDbContext db,
        IDataProtectionProvider dataProtection,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        _db = db;
        _protector = dataProtection.CreateProtector(ProtectPurpose);
        _parentProtector = dataProtection.CreateProtector(ParentProtectPurpose);
        _hmacKey = ResolveHmacKey(configuration, environment);
    }

    public async Task<IReadOnlyList<PupilCode>> GenerateAsync(
        int count,
        SchoolClass schoolClass,
        CancellationToken cancellationToken = default)
    {
        if (count is < 1 or > 40)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Aantal codes moet 1–40 zijn.");
        }

        ArgumentNullException.ThrowIfNull(schoolClass);

        var existingHashes = await _db.PupilCodes
            .AsNoTracking()
            .Where(c => c.SchoolClassId == schoolClass.Id)
            .Select(c => c.CodeLookupHash)
            .ToListAsync(cancellationToken);
        var used = new HashSet<string>(existingHashes, StringComparer.Ordinal);
        var maxNumber = await _db.PupilCodes
            .Where(c => c.SchoolClassId == schoolClass.Id)
            .Select(c => (int?)c.Number)
            .MaxAsync(cancellationToken) ?? 0;

        var created = new List<PupilCode>(count);
        var alphabet = PupilCodeFormat.Alphabet.ToCharArray();
        // Allocate once per batch — never stackalloc inside the collision retry loop (CA2014).
        Span<char> pupilChars = stackalloc char[PupilCodeFormat.Length];
        var parentHashes = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < count; i++)
        {
            var code = NextUniquePlainCode(alphabet, pupilChars, used, LookupHash, PupilCodeFormat.Length);
            var hash = LookupHash(code);

            var row = new PupilCode
            {
                Id = Guid.NewGuid(),
                SchoolClassId = schoolClass.Id,
                Number = ++maxNumber,
                CodeLookupHash = hash,
                CodeProtected = Protect(code),
                Status = PupilCodeStatus.NotStarted,
                SessionVersion = 0,
                CreatedAtUtc = DateTime.UtcNow
            };
            AssignNewParentCode(row, parentHashes);
            _db.PupilCodes.Add(row);
            created.Add(row);
        }

        await _db.SaveChangesAsync(cancellationToken);
        return created;
    }

    public string LookupHash(string normalizedCode)
    {
        var code = PupilCodeFormat.Normalize(normalizedCode);
        var hash = HMACSHA256.HashData(_hmacKey, Encoding.UTF8.GetBytes(code));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public string Protect(string normalizedCode)
    {
        var code = PupilCodeFormat.Normalize(normalizedCode);
        return _protector.Protect(code);
    }

    public string? Unprotect(string protectedPayload)
    {
        if (string.IsNullOrWhiteSpace(protectedPayload))
        {
            return null;
        }

        try
        {
            return _protector.Unprotect(protectedPayload);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public string ParentLookupHash(string normalizedParentCode)
    {
        var code = ParentCodeFormat.Normalize(normalizedParentCode);
        var material = ParentHashPurposePrefix + code;
        var hash = HMACSHA256.HashData(_hmacKey, Encoding.UTF8.GetBytes(material));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public string ProtectParent(string normalizedParentCode)
    {
        var code = ParentCodeFormat.Normalize(normalizedParentCode);
        return _parentProtector.Protect(code);
    }

    public string? UnprotectParent(string? protectedPayload)
    {
        if (string.IsNullOrWhiteSpace(protectedPayload))
        {
            return null;
        }

        try
        {
            return _parentProtector.Unprotect(protectedPayload);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    public void AssignNewParentCode(PupilCode row, ISet<string> usedParentHashes)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(usedParentHashes);
        var alphabet = ParentCodeFormat.Alphabet.ToCharArray();
        Span<char> chars = stackalloc char[ParentCodeFormat.Length];
        var plain = NextUniquePlainCode(
            alphabet,
            chars,
            new HashSet<string>(usedParentHashes, StringComparer.Ordinal),
            ParentLookupHash,
            ParentCodeFormat.Length,
            "Kon geen unieke oudercode genereren.",
            maxAttempts: 200);
        row.ParentCodeHash = ParentLookupHash(plain);
        row.ParentCodeProtected = ProtectParent(plain);
        usedParentHashes.Add(row.ParentCodeHash);
    }

    public async Task EnsureParentCodesForClassAsync(Guid schoolClassId, CancellationToken cancellationToken = default)
    {
        var codes = await _db.PupilCodes
            .Where(c => c.SchoolClassId == schoolClassId && c.ParentCodeHash == null)
            .ToListAsync(cancellationToken);
        if (codes.Count == 0)
        {
            return;
        }

        var parentHashes = await _db.PupilCodes.AsNoTracking()
            .Where(c => c.SchoolClassId == schoolClassId && c.ParentCodeHash != null)
            .Select(c => c.ParentCodeHash!)
            .ToListAsync(cancellationToken);
        var used = new HashSet<string>(parentHashes, StringComparer.Ordinal);
        foreach (var code in codes)
        {
            AssignNewParentCode(code, used);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(PupilCode? Code, string? Error)> ResetParentCodeAsync(
        PupilCode code,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(code);
        var parentHashes = await _db.PupilCodes.AsNoTracking()
            .Where(c => c.SchoolClassId == code.SchoolClassId && c.Id != code.Id && c.ParentCodeHash != null)
            .Select(c => c.ParentCodeHash!)
            .ToListAsync(cancellationToken);
        var used = new HashSet<string>(parentHashes, StringComparer.Ordinal);
        AssignNewParentCode(code, used);
        code.ParentCodeVersion++;
        code.ParentCodeStripPrintedAtUtc = null;
        await ParentQuestionnaireService.RemoveAnswersAsync(_db, code.Id, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
        return (code, null);
    }

    public async Task<PupilCode> ReplaceAsync(PupilCode existing, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(existing);

        var schoolClass = await _db.SchoolClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == existing.SchoolClassId, cancellationToken);
        var questionSet = schoolClass?.QuestionSet ?? PupilQuestionSet.Groep78;

        var alphabet = PupilCodeFormat.Alphabet.ToCharArray();
        var classHashes = await _db.PupilCodes
            .AsNoTracking()
            .Where(c => c.SchoolClassId == existing.SchoolClassId && c.Id != existing.Id)
            .Select(c => c.CodeLookupHash)
            .ToListAsync(cancellationToken);
        var used = new HashSet<string>(classHashes, StringComparer.Ordinal);

        Span<char> chars = stackalloc char[PupilCodeFormat.Length];
        var code = NextUniquePlainCode(
            alphabet,
            chars,
            used,
            LookupHash,
            PupilCodeFormat.Length,
            "Kon geen nieuwe unieke leerlingcode genereren.");
        var hash = LookupHash(code);

        existing.CodeLookupHash = hash;
        existing.CodeProtected = Protect(code);
        existing.SessionVersion++;
        existing.LockedUntilUtc = null;
        var parentHashes = await _db.PupilCodes.AsNoTracking()
            .Where(c => c.SchoolClassId == existing.SchoolClassId && c.Id != existing.Id && c.ParentCodeHash != null)
            .Select(c => c.ParentCodeHash!)
            .ToListAsync(cancellationToken);
        AssignNewParentCode(existing, new HashSet<string>(parentHashes, StringComparer.Ordinal));
        existing.ParentCodeVersion++;
        existing.ParentCodeStripPrintedAtUtc = null;
        if (existing.Result is not null)
        {
            _db.PupilResults.Remove(existing.Result);
            existing.Result = null;
        }

        await ParentQuestionnaireService.RemoveAnswersAsync(_db, existing.Id, cancellationToken);
        PupilMboHboProgressReset.ApplyFreshStart(existing, questionSet);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    /// <summary>
    /// Generates a unique plain code by retrying into <paramref name="used"/>.
    /// The char buffer must be allocated by the caller (never inside the loop).
    /// </summary>
    internal static string NextUniquePlainCode(
        char[] alphabet,
        Span<char> chars,
        HashSet<string> used,
        Func<string, string> lookupHash,
        int length,
        string exhaustedMessage = "Kon geen unieke leerlingcode genereren.",
        int maxAttempts = 100)
    {
        ArgumentNullException.ThrowIfNull(alphabet);
        ArgumentNullException.ThrowIfNull(used);
        ArgumentNullException.ThrowIfNull(lookupHash);
        if (chars.Length < length)
        {
            throw new ArgumentException("Buffer is te klein voor een code.", nameof(chars));
        }

        var attempts = 0;
        while (true)
        {
            if (++attempts > maxAttempts)
            {
                throw new InvalidOperationException(exhaustedMessage);
            }

            RandomNumberGenerator.GetItems(alphabet, chars[..length]);
            var code = new string(chars[..length]);
            var hash = lookupHash(code);
            if (used.Add(hash))
            {
                return code;
            }
        }
    }

    private static byte[] ResolveHmacKey(IConfiguration configuration, IHostEnvironment environment)
    {
        var configured = configuration["Scholen:CodeHmacKey"];
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Encoding.UTF8.GetBytes(configured.Trim());
        }

        if (environment.IsProduction())
        {
            throw new InvalidOperationException(
                "Scholen:CodeHmacKey ontbreekt. Stel een geheime HMAC-sleutel in voor productie.");
        }

        var path = Path.Combine(environment.ContentRootPath, DevKeyFileName);
        if (File.Exists(path))
        {
            return Convert.FromBase64String(File.ReadAllText(path).Trim());
        }

        var key = RandomNumberGenerator.GetBytes(32);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, Convert.ToBase64String(key));
        return key;
    }
}
