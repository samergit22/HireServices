using Graduate.Data.Models;

namespace Graduate.Application.Contracts.Techinican
{
    public record TechinicanResponse(
        int Id,
        int JobId,
        string JobTitle,
        TechnicianStatus Status,
        string UserName,
        string? FullName,
        string? Email,
        string SkillDescription,
        int ExperienceYears,
        string Location,
        decimal HourlyRateAtHire,
        string? NationalImage,
        string UserId
    );

}
