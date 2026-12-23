using Jobsy.Core.Entities;
using Jobsy.Core.Privacy;
using Jobsy.Infrastructure.Data;

namespace Jobsy.Infrastructure.Services;

/// <summary>
/// Holds anonymous answers in memory until several finished tests can be written together. Written straight away,
/// they would share a transaction or a place in the table with the named result, which gives the person away to
/// anyone who can read the database. A crash loses what is waiting; for research data that is acceptable.
/// </summary>
public sealed class PsychometricResponseBuffer
{
    /// <summary>Finished tests that have to be waiting before a batch is written.</summary>
    public const int MinimumTests = 10;

    private readonly Lock _gate = new();
    private List<PsychometricResponse> _rows = [];
    private int _tests;

    public void Add(IReadOnlyList<PsychometricResponse> finishedTest)
    {
        if (finishedTest.Count == 0)
        {
            return;
        }

        lock (_gate)
        {
            _rows.AddRange(finishedTest);
            _tests++;
        }
    }

    /// <summary>
    /// Writes everything that is waiting as one batch in random order. Returns the number of rows, 0 while there
    /// are fewer than <paramref name="minimumTests"/> tests. After a failure the answers stay waiting.
    /// </summary>
    public async Task<int> WriteAsync(JobsyDbContext db, int minimumTests, CancellationToken cancellationToken)
    {
        List<PsychometricResponse> rows;
        int tests;
        lock (_gate)
        {
            if (_tests == 0 || _tests < minimumTests)
            {
                return 0;
            }

            (rows, tests) = (_rows, _tests);
            (_rows, _tests) = ([], 0);
        }

        try
        {
            db.PsychometricResponses.AddRange(PsychometricAnonymizer.Shuffle(rows));
            await db.SaveChangesAsync(cancellationToken);
            return rows.Count;
        }
        catch
        {
            lock (_gate)
            {
                _rows.AddRange(rows);
                _tests += tests;
            }

            throw;
        }
    }
}
