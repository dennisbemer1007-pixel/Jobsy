namespace Jobsy.Core.Entities;

public class VacancyClick
{
    public Guid Id { get; set; }
    public Guid VacancyId { get; set; }
    public Vacancy Vacancy { get; set; } = null!;
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public string? AnonymousKey { get; set; }

    /// <summary>Acceptatie demo click of one gemeente; a query filter hides it outside that scope. Never set via API/UI.</summary>
    public Guid? DemoMunicipalityId { get; set; }
    public DateTime CreatedAt { get; set; }
}
