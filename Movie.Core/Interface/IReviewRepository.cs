using Movie.Core.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Core.Interface;

public interface IReviewRepository
{
    Task<IEnumerable<ReviewDto>> GetReviews();
    Task<IEnumerable<ReviewDto?>> GetReviewsForMovie(int movieId);
    Task<ReviewCreateDto?> PostReview(int movieId, ReviewCreateDto incomingReview);
    Task<bool> PutReview(int? reviewId, ReviewUpdateDto reviewDto);
    Task<bool> DeleteReview(int? reviewId);
}
