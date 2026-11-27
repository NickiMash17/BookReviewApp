using BookReviewApp.Domain.Interfaces;
using BookReviewApp.Domain.Models;
using BookReviewApp.Services.Implementations;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BookReviewApp.Tests.Services
{
    public class BookServiceTests
    {
        private readonly Mock<IRepository<Book>> _mockBookRepository;
        private readonly BookService _bookService;

        public BookServiceTests()
        {
            _mockBookRepository = new Mock<IRepository<Book>>();
            _bookService = new BookService(_mockBookRepository.Object);
        }

        [Fact]
        public async Task GetAllBooksWithAuthorsAsync_ShouldReturnBooksWithAuthors()
        {
            // Arrange
            var testData = new List<Book>
            {
                new Book
                {
                    Id = "1",
                    Title = "Test Book 1",
                    Author = new Author { Id = "1", Name = "Test Author 1" }
                },
                new Book
                {
                    Id = "2",
                    Title = "Test Book 2",
                    Author = new Author { Id = "2", Name = "Test Author 2" }
                }
            };

            _mockBookRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(testData);

            // Act
            var result = await _bookService.GetAllBooksWithAuthorsAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().BeEquivalentTo(testData, options =>
                options.Including(b => b.Id)
                       .Including(b => b.Title)
                       .Including(b => b.Author!.Id)
                       .Including(b => b.Author!.Name));

            _mockBookRepository.Verify(
                repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()),
                Times.Once);
        }

        [Fact]
        public async Task GetBookByIdAsync_WhenBookExists_ShouldReturnBook()
        {
            var book = new Book { Id = "1", Title = "Test Book" };
            _mockBookRepository
                .Setup(repo => repo.GetByIdAsync("1", null))
                .ReturnsAsync(book);

            var result = await _bookService.GetBookByIdAsync("1");

            result.Should().BeSameAs(book);
        }

        [Fact]
        public async Task GetBookByIdAsync_WhenBookDoesNotExist_ShouldReturnNull()
        {
            _mockBookRepository
                .Setup(repo => repo.GetByIdAsync("missing", null))
                .ReturnsAsync((Book?)null);

            var result = await _bookService.GetBookByIdAsync("missing");

            result.Should().BeNull();
        }

        [Fact]
        public async Task AddBookAsync_ShouldDelegateToRepository()
        {
            var book = new Book { Id = "1", Title = "New Book" };

            await _bookService.AddBookAsync(book);

            _mockBookRepository.Verify(repo => repo.AddAsync(book), Times.Once);
        }

        [Fact]
        public async Task UpdateBookAsync_ShouldDelegateToRepository()
        {
            var book = new Book { Id = "1", Title = "Updated Book" };

            await _bookService.UpdateBookAsync(book);

            _mockBookRepository.Verify(repo => repo.UpdateAsync(book), Times.Once);
        }

        [Fact]
        public async Task DeleteBookAsync_ShouldDelegateToRepository()
        {
            await _bookService.DeleteBookAsync("1");

            _mockBookRepository.Verify(repo => repo.DeleteAsync("1"), Times.Once);
        }

        [Fact]
        public async Task GetBooksByAuthorIdAsync_ShouldFilterByAuthor()
        {
            var testData = new List<Book>
            {
                new Book { Id = "1", Title = "Book by Author 1", AuthorId = "author-1" }
            };

            _mockBookRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>(),
                    It.IsAny<Func<IQueryable<Book>, IQueryable<Book>>>()))
                .ReturnsAsync(testData);

            var result = await _bookService.GetBooksByAuthorIdAsync("author-1");

            result.Should().BeEquivalentTo(testData);
        }
    }
}
