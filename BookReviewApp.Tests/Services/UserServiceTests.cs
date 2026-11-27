using BookReviewApp.Domain.Interfaces;
using BookReviewApp.Domain.Models;
using BookReviewApp.Services.Implementations;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace BookReviewApp.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IRepository<User>> _mockUserRepository;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockUserRepository = new Mock<IRepository<User>>();
            _userService = new UserService(_mockUserRepository.Object);
        }

        [Fact]
        public async Task AddUserAsync_ShouldHashThePlainTextPassword()
        {
            var user = new User { Email = "test@example.com", Username = "tester", PasswordHash = "PlainTextPassword123" };

            await _userService.AddUserAsync(user);

            user.PasswordHash.Should().NotBe("PlainTextPassword123");
            _mockUserRepository.Verify(repo => repo.AddAsync(user), Times.Once);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_WithCorrectPassword_ShouldReturnTrue()
        {
            var user = CreateUserWithHashedPassword("test@example.com", "CorrectPassword123");
            _mockUserRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>(),
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>()))
                .ReturnsAsync(new List<User> { user });

            var result = await _userService.ValidateCredentialsAsync("test@example.com", "CorrectPassword123");

            result.Should().BeTrue();
        }

        [Fact]
        public async Task ValidateCredentialsAsync_WithWrongPassword_ShouldReturnFalse()
        {
            var user = CreateUserWithHashedPassword("test@example.com", "CorrectPassword123");
            _mockUserRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>(),
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>()))
                .ReturnsAsync(new List<User> { user });

            var result = await _userService.ValidateCredentialsAsync("test@example.com", "WrongPassword");

            result.Should().BeFalse();
        }

        [Fact]
        public async Task ValidateCredentialsAsync_WhenUserIsInactive_ShouldReturnFalse()
        {
            var user = CreateUserWithHashedPassword("test@example.com", "CorrectPassword123");
            user.IsActive = false;
            _mockUserRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>(),
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>()))
                .ReturnsAsync(new List<User> { user });

            var result = await _userService.ValidateCredentialsAsync("test@example.com", "CorrectPassword123");

            result.Should().BeFalse();
        }

        [Fact]
        public async Task ValidateCredentialsAsync_WhenUserDoesNotExist_ShouldReturnFalse()
        {
            _mockUserRepository
                .Setup(repo => repo.GetAllAsync(
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>(),
                    It.IsAny<Func<IQueryable<User>, IQueryable<User>>>()))
                .ReturnsAsync(new List<User>());

            var result = await _userService.ValidateCredentialsAsync("nobody@example.com", "AnyPassword");

            result.Should().BeFalse();
        }

        [Fact]
        public async Task EmailExistsAsync_WhenRepositoryReturnsTrue_ShouldReturnTrue()
        {
            _mockUserRepository
                .Setup(repo => repo.ExistsAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>()))
                .ReturnsAsync(true);

            var result = await _userService.EmailExistsAsync("test@example.com");

            result.Should().BeTrue();
        }

        private static User CreateUserWithHashedPassword(string email, string plainTextPassword)
        {
            var user = new User { Email = email, Username = "tester", IsActive = true };
            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, plainTextPassword);
            return user;
        }
    }
}
