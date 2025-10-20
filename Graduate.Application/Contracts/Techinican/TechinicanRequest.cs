namespace Graduate.Application.Contracts.Techinican
{
    public record TechinicanRequest(
        int JobId,
        string SkillDescription,
        int ExperienceYears,
        string Location,
        decimal HourlyRateAtHire,
        string? NationalImage,
        string UserId
    );
   
}
