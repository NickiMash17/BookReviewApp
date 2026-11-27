using BookReviewApp.Domain.Interfaces;
using BookReviewApp.Domain.Models;
using BookReviewApp.Services.Implementations;
using FluentAssertions;
using Moq;

namespace BookReviewApp.Tests.Services
{
    public class ReviewServiceTests
    {
        private readonly Mock<IRepository<Review>> _mockReviewRepository;
        private readonly ReviewService _reviewService;

        public ReviewServiceTests()
        {
            _mockReviewRepository = new Mock<IRepository<Review>>();
            _reviewService = new ReviewService(_mockReviewRepository.Object);
        }

        [Fact]
        public async Task AddReviewAsync_ShouldSetReviewDateAndDelegateToRepository()
        {
            var review = new Review { ReviewId = "1", BookId = "book-1", Rating = 5 };
            var before = DateTime.Now;

            await _reviewService.AddReviewAsync(review);

            review.ReviewDate.Should().BeOnOrAfter(before);
            _mockReviewRepository.Verify(repo => repo.AddAsync(review), Times.Once);
        }

        [Fact]
        public async Task GetAverageRatingForBookAsync_WithNoReviews_ShouldReturnZero()
        {
            _mockReviewRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<Review>, IQueryable<Review>>>(),
                    It.IsAny<Func<IQueryable<Review>, IQueryable<Review>>>()))
                .ReturnsAsync(new List<Review>());

            var result = await _reviewService.GetAverageRatingForBookAsync("book-1");

            result.Should().Be(0);
        }

        [Fact]
        public async Task GetAverageRatingForBookAsync_WithReviews_ShouldReturnAverage()
        {
            var reviews = new List<Review>
            {
                new Review { ReviewId = "1", BookId = "book-1", Rating = 4, IsApproved = true },
                new Review { ReviewId = "2", BookId = "book-1", Rating = 2, IsApproved = true }
            };

            _mockReviewRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<Review>, IQueryable<Review>>>(),
                    It.IsAny<Func<IQueryable<Review>, IQueryable<Review>>>()))
                .ReturnsAsync(reviews);

            var result = await _reviewService.GetAverageRatingForBookAsync("book-1");

            result.Should().Be(3);
        }

        [Fact]
        public async Task ReviewExistsAsync_WhenRepositoryReturnsTrue_ShouldReturnTrue()
        {
            _mockReviewRepository
                .Setup(repo => repo.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Review, bool>>>()))
                .ReturnsAsync(true);

            var result = await _reviewService.ReviewExistsAsync("1");

            result.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteReviewAsync_ShouldDelegateToRepository()
        {
            await _reviewService.DeleteReviewAsync("1");

            _mockReviewRepository.Verify(repo => repo.DeleteAsync("1"), Times.Once);
        }
    }
}
