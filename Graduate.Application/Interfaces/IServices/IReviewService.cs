using Graduate.Application.Contracts.Review;
namespace Graduate.Application.Interfaces.IServices
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<ReviewResponse>> GetByTechnicianIdAsync(int technicianId, CancellationToken cancellationToken = default);
        Task<ReviewResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ReviewResponse> AddAsync(ReviewRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
        int GetTotalReviews();
    }
}
