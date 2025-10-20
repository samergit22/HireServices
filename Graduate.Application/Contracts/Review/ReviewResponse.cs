namespace Graduate.Application.Contracts.Review
{
    public record ReviewResponse(
        int Id,
        int TechnicianId,
        string UserId,
        int Rating,
        string? Comment,
        string? TechnicianName,
        string? UserName
    );
}
