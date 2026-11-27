using BookReviewApp.Domain.Interfaces;
using BookReviewApp.Domain.Models;
using BookReviewApp.Services.Implementations;
using FluentAssertions;
using Moq;

namespace BookReviewApp.Tests.Services
{
    public class AuthorServiceTests
    {
        private readonly Mock<IRepository<Author>> _mockAuthorRepository;
        private readonly AuthorService _authorService;

        public AuthorServiceTests()
        {
            _mockAuthorRepository = new Mock<IRepository<Author>>();
            _authorService = new AuthorService(_mockAuthorRepository.Object);
        }

        [Fact]
        public async Task GetAllAuthorsAsync_ShouldReturnAllAuthors()
        {
            var authors = new List<Author>
            {
                new Author { Id = "1", Name = "Author 1" },
                new Author { Id = "2", Name = "Author 2" }
            };
            _mockAuthorRepository
                .Setup(repo => repo.GetAllAsync(null, null))
                .ReturnsAsync(authors);

            var result = await _authorService.GetAllAuthorsAsync();

            result.Should().BeEquivalentTo(authors);
        }

        [Fact]
        public async Task GetAuthorByIdAsync_WhenNotFound_ShouldReturnNull()
        {
            _mockAuthorRepository
                .Setup(repo => repo.GetByIdAsync("missing", null))
                .ReturnsAsync((Author?)null);

            var result = await _authorService.GetAuthorByIdAsync("missing");

            result.Should().BeNull();
        }

        [Fact]
        public async Task AddAuthorAsync_ShouldDelegateToRepository()
        {
            var author = new Author { Id = "1", Name = "New Author" };

            await _authorService.AddAuthorAsync(author);

            _mockAuthorRepository.Verify(repo => repo.AddAsync(author), Times.Once);
        }

        [Fact]
        public async Task DeleteAuthorAsync_ShouldDelegateToRepository()
        {
            await _authorService.DeleteAuthorAsync("1");

            _mockAuthorRepository.Verify(repo => repo.DeleteAsync("1"), Times.Once);
        }

        [Fact]
        public async Task AuthorExistsAsync_WhenRepositoryReturnsTrue_ShouldReturnTrue()
        {
            _mockAuthorRepository
                .Setup(repo => repo.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Author, bool>>>()))
                .ReturnsAsync(true);

            var result = await _authorService.AuthorExistsAsync("1");

            result.Should().BeTrue();
        }

        [Fact]
        public async Task AuthorExistsAsync_WhenRepositoryReturnsFalse_ShouldReturnFalse()
        {
            _mockAuthorRepository
                .Setup(repo => repo.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Author, bool>>>()))
                .ReturnsAsync(false);

            var result = await _authorService.AuthorExistsAsync("missing");

            result.Should().BeFalse();
        }
    }
}
