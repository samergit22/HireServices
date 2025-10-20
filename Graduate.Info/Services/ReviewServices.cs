using Graduate.Application.Contracts.Review;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Infrastructure.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Graduate.Infrastructure.Services
{
    public class ReviewServices : IReviewService
    {
        private readonly HireDataContext _context;

        public ReviewServices(HireDataContext context)
        {
            _context = context;
        }
        // Get all reviews
        public async Task<IEnumerable<ReviewResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var reviews = await _context.Review
                .Include(r => r.Technician)
                .Include(r => r.User)
                .ToListAsync(cancellationToken);

            return reviews.Adapt<IEnumerable<ReviewResponse>>();
        }

        // Get reviews by Technician ID
        public async Task<IEnumerable<ReviewResponse>> GetByTechnicianIdAsync(int technicianId, CancellationToken cancellationToken = default)
        {
            var reviews = await _context.Review
                .Where(r => r.TechnicianId == technicianId)
                .Include(r => r.Technician)
                .Include(r => r.User)
                .ToListAsync(cancellationToken);

            return reviews.Adapt<IEnumerable<ReviewResponse>>();
        }

        // Get review by ID
        public async Task<ReviewResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var review = await _context.Review
                .Include(r => r.Technician)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

            return review?.Adapt<ReviewResponse>();
        }

        // Add a new review
        public async Task<ReviewResponse> AddAsync(ReviewRequest request, CancellationToken cancellationToken = default)
        {
            var review = request.Adapt<Review>();
            _context.Review.Add(review);
            await _context.SaveChangesAsync(cancellationToken);

            return review.Adapt<ReviewResponse>();
        }

        // Delete a review
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var review = await _context.Review.FindAsync(id);
            if (review == null)
                return false;

            _context.Review.Remove(review);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public int GetTotalReviews()
        {
            return _context.Review.Count();
        }
    }
}
