using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;

namespace Jobsy.Core.Scholen;

/// <summary>Rate limits and cooldown for /ouder code login (same envelope as pupil login).</summary>
public interface IParentPassportLoginProtection
{
    string ClientPartition(string? ip, string? userAgent);

    bool TryAcquire(string partition);

    void RecordFailure(string partition);

    bool IsCoolingDown(string partition, out TimeSpan remaining);

    bool IsParentCodeLocked(Guid pupilCodeId, out TimeSpan remaining);

    void RecordParentCodeFailure(Guid pupilCodeId);
}

public sealed class ParentPassportLoginProtection : IParentPassportLoginProtection
{
    public const int FailLimit = 10;
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan Cooldown = TimeSpan.FromMinutes(15);

    public const int ParentCodeFailLimit = 10;
    public static readonly TimeSpan ParentCodeWindow = TimeSpan.FromHours(24);
    public static readonly TimeSpan ParentCodeCooldown = TimeSpan.FromHours(1);

    private readonly ConcurrentDictionary<string, Bucket> _buckets = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, Bucket> _parentCodeBuckets = new(StringComparer.Ordinal);
    private readonly byte[] _hmacKey;
    private readonly TimeProvider _clock;

    public ParentPassportLoginProtection(TimeProvider? clock = null, byte[]? hmacKey = null)
    {
        _clock = clock ?? TimeProvider.System;
        _hmacKey = hmacKey ?? Encoding.UTF8.GetBytes("Jobsy.ParentPassportLoginProtection.v1");
    }

    public string ClientPartition(string? ip, string? userAgent)
    {
        var family = string.IsNullOrWhiteSpace(userAgent) ? "unknown" : userAgent.Split('/')[0];
        var material = $"{ip ?? "unknown"}|{family}";
        var hash = HMACSHA256.HashData(_hmacKey, Encoding.UTF8.GetBytes(material));
        return Convert.ToHexString(hash.AsSpan(0, 8));
    }

    public bool TryAcquire(string partition)
        => !IsCoolingDown(partition, out _);

    public void RecordFailure(string partition)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var bucket = _buckets.GetOrAdd(partition, _ => new Bucket());
        lock (bucket)
        {
            if (bucket.CooldownUntilUtc is DateTime until && until > now)
            {
                return;
            }

            if (now - bucket.WindowStartUtc >= Window)
            {
                bucket.WindowStartUtc = now;
                bucket.Count = 0;
            }

            bucket.Count++;
            if (bucket.Count >= FailLimit)
            {
                bucket.CooldownUntilUtc = now.Add(Cooldown);
                bucket.Count = 0;
                bucket.WindowStartUtc = now;
            }
        }
    }

    public bool IsCoolingDown(string partition, out TimeSpan remaining)
        => IsBucketCoolingDown(_buckets, partition, out remaining);

    public bool IsParentCodeLocked(Guid pupilCodeId, out TimeSpan remaining)
        => IsBucketCoolingDown(_parentCodeBuckets, pupilCodeId.ToString("D"), out remaining);

    public void RecordParentCodeFailure(Guid pupilCodeId)
        => RecordBucketFailure(
            _parentCodeBuckets,
            pupilCodeId.ToString("D"),
            ParentCodeWindow,
            ParentCodeFailLimit,
            ParentCodeCooldown);

    private void RecordBucketFailure(
        ConcurrentDictionary<string, Bucket> store,
        string key,
        TimeSpan window,
        int failLimit,
        TimeSpan cooldown)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var bucket = store.GetOrAdd(key, _ => new Bucket());
        lock (bucket)
        {
            if (bucket.CooldownUntilUtc is DateTime until && until > now)
            {
                return;
            }

            if (now - bucket.WindowStartUtc >= window)
            {
                bucket.WindowStartUtc = now;
                bucket.Count = 0;
            }

            bucket.Count++;
            if (bucket.Count >= failLimit)
            {
                bucket.CooldownUntilUtc = now.Add(cooldown);
                bucket.Count = 0;
                bucket.WindowStartUtc = now;
            }
        }
    }

    private bool IsBucketCoolingDown(
        ConcurrentDictionary<string, Bucket> store,
        string key,
        out TimeSpan remaining)
    {
        remaining = TimeSpan.Zero;
        if (!store.TryGetValue(key, out var bucket))
        {
            return false;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        lock (bucket)
        {
            if (bucket.CooldownUntilUtc is not DateTime until || until <= now)
            {
                return false;
            }

            remaining = until - now;
            return true;
        }
    }

    private sealed class Bucket
    {
        public DateTime WindowStartUtc;
        public int Count;
        public DateTime? CooldownUntilUtc;
    }
}
