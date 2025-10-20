using System.ComponentModel.DataAnnotations;

namespace Graduate.Application.Contracts.Review
{
    public record ReviewRequest(
        [Required]
        int TechnicianId,
        [Required] 
        string UserId,
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        int Rating,
        [MaxLength(500, ErrorMessage = "Comment cannot exceed 500 characters.")]
        string? Comment
        );
}
