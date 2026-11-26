using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookVault.Application.DTOs.Auth;
using BookVault.Application.Exceptions;
using BookVault.Application.Interfaces.Auth;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Interfaces.Services;
using BookVault.Application.Services.Auth;
using BookVault.Domain.Entities;
using Moq;

namespace BookVault.Application.Test
{
    public class AuthServiceTest
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;

        private readonly Mock<IPasswordService> _passwordService;
        private readonly Mock<IUserRuleRepository> _userRuleRepositoryMock;
        private readonly Mock<IJwtService> _jwtService;

        private readonly IAuthService _authService;

        public AuthServiceTest()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordService = new Mock<IPasswordService>();
            _jwtService = new Mock<IJwtService>();
            _userRuleRepositoryMock = new Mock<IUserRuleRepository>();


            _authService = new AuthService(
                _userRepositoryMock.Object,
                _userRuleRepositoryMock.Object,
                _passwordService.Object,
                _jwtService.Object
            );
        }

        // Register Async Tests

        [Fact]

        public async Task RegisterAsync_WhenEmailAlreadyExists_TrowsConflictException()
        {
            // Arrage 
            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"
            };


            var existingUser = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com"
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync("john@example.com"))
                .ReturnsAsync(existingUser);


            //Act 
            var exception = await Assert.ThrowsAsync<ConflictException>(
                () => _authService.RegisterAsync(request)
                );

            //Asser
            Assert.Equal(
                "A user with this email already exists.",

                exception.Message
                );

            //Verify
            _userRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<User>()),
                Times.Never
                );

            _userRepositoryMock.Verify(
               repo => repo.SaveChangesAsync(),
               Times.Never
   );
        }


        [Fact]
        public async Task RegisterAsync_WhenUsernameAlreadyExists_ThrowsConflictException()
        {
            // Arrage 
            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"
            };

            var existingUser = new User
            {
                Id = Guid.NewGuid(),
                Username = "johndoe"
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync(existingUser);

            //Act 
            var exception = await Assert.ThrowsAsync<ConflictException>(
                () => _authService.RegisterAsync(request)
                );

            //Asser
            Assert.Equal(
                "A user with this username already exists.",

                exception.Message
                );

            //Verify
            _userRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<User>()),
                Times.Never
                );

            _userRepositoryMock.Verify(
               repo => repo.SaveChangesAsync(),
               Times.Never);
        }


        [Fact]
        public async Task RegisterAsync_WhenUserIsCreated_HashesPassword()
        {
            //Arrange 
            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"



            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync("john@example.com"))
                .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync((User)null);

            _passwordService
                .Setup(service => service.HashPassword(
                    It.IsAny<User>(),
                    request.Password))
                .Returns("hashed_password");


            //Act 

            await _authService.RegisterAsync(request);

            //Verify

            _passwordService.Verify(
                service => service.HashPassword(
                    It.IsAny<User>(),
                    request.Password
                    ),
                Times.Once
                );

            _userRepositoryMock.Verify(
                repo => repo.AddAsync(
                    It.Is<User>(user => user.Passwordhash == "hashed_password")
                    ),
                Times.Once
                );

        }
        [Fact]
        public async Task RegisterAsync_WhenUserIsCreated_AddsUserToRepository()
        {
            //Arrange
            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"
            };

            _userRepositoryMock
              .Setup(repo => repo.GetByEmailAsync("john@example.com"))
              .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync((User)null);

            //Act 

            await _authService.RegisterAsync(request);

            //Verify
            _userRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<User>()),
                Times.Once
            );
        }


        [Fact]
        public async Task RegisterAsync_WhenUserIsCreated_SavesChanges()
        {
            //Arrange
            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync("john@example.com"))
                .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync((User)null);


            //Act

            await _authService.RegisterAsync(request);

            //Verify


            _userRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Once
                );
        }

        [Fact]
        public async Task RegisterAsync_WhenUserIsCreated_ReturnsUserId()
        {
            //Arrange 


            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                UserName = "johndoe",
                Password = "Password123!"
            };

            User? createUser = null;

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync("john@example.com"))
                .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.AddAsync(It.IsAny<User>()))
                .Callback<User>(user => createUser = user)
                .Returns(Task.CompletedTask);

            //Act

            var result = await _authService.RegisterAsync(request);

            //Assert
            Assert.NotNull(createUser);
            Assert.Equal(createUser.Id, result);

        }


        [Fact]
        public async Task RegisterAsync_WhenUserIsCreated_NormalizesUserData()
        {
            //Arrange 

            var request = new RegisterRequest
            {
                FirstName = " John ",
                LastName = " Doe ",
                Email = " JOHN@EXAMPLE.COM ",
                UserName = " johndoe ",
                Password = "Password123!"
            };

            //var email = request.Email.Trim().ToLowerInvariant();
            //var username = request.UserName.Trim();
            //var firstname = request.FirstName.Trim();
            //var lastname = request.LastName.Trim();

            User? createUser = null;

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync("john@example.com"))
                .ReturnsAsync((User)null);

            _userRepositoryMock
                .Setup(repo => repo.GetByUsernameAsync("johndoe"))
                .ReturnsAsync((User)null);


            _userRepositoryMock
                .Setup(repo => repo.AddAsync(It.IsAny<User>()))
                .Callback<User>(user => createUser = user)
                .Returns(Task.CompletedTask);

            var resul = await _authService.RegisterAsync(request);

            Assert.NotNull(createUser);

            Assert.Equal("John", createUser.Firstname);
            Assert.Equal("Doe", createUser.Lastname);
            Assert.Equal("john@example.com", createUser.Email);
            Assert.Equal("johndoe", createUser.Username);


        }


        // Logyn Async Tests

        [Fact]
        public async Task LoginAsync_WhenUserDoesNotExist_ThrowsUnauthorizedAccessException()
        {
            //Arrange

            var userEmail = "john@example.com";
            var newLogin = new LoginRequest
            {
                Email = userEmail,
                Password = "Password123"
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync((User)null);

            //Act 
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authService.LoginAsync(newLogin));

            //Verify

            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once
                );

            _passwordService.Verify(
                service => service.VerifyPassword(
                    It.IsAny<User>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never
            );

            _jwtService.Verify(
                service => service.GenerateToken(It.IsAny<User>()),
                Times.Never
            );
        }

        [Fact]
        public async Task LoginAsync_WhenUserIsDeleted_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userEmail = "john@example.com";
            var request = new LoginRequest
            {
                Email = userEmail,
                Password = "Password123"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Firstname = "John",
                Lastname = "Doe",
                Email = userEmail,
                Username = "johndoe",
                Passwordhash = "hashed_password_123",
                Isactive = true,
                Isdeleted = true,
                Createdat = DateTime.UtcNow
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));

            // Verify
            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once);
        }

        [Fact]

        public async Task LoginAsync_WhenUserIsInactive_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userEmail = "john@example.com";
            var request = new LoginRequest
            {
                Email = userEmail,
                Password = "Password123"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Firstname = "John",
                Lastname = "Doe",
                Email = userEmail,
                Username = "johndoe",
                Passwordhash = "hashed_password_123",
                Isactive = false,
                Isdeleted = false,
                Createdat = DateTime.UtcNow
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));

            // Verify
            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once);

            _passwordService.Verify(
                p => p.VerifyPassword(It.IsAny<User>(), It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);

            _jwtService.Verify(
                j => j.GenerateToken(It.IsAny<User>()),
                Times.Never);
        }

        [Fact]

        public async Task LoginAsync_WhenPasswordIsInvalid_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userEmail = "john@example.com";
            var request = new LoginRequest
            {
                Email = userEmail,
                Password = "WrongPassword123"
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Firstname = "John",
                Lastname = "Doe",
                Email = userEmail,
                Username = "johndoe",
                Passwordhash = "hashed_password_123",
                Isactive = true,
                Isdeleted = false,
                Createdat = DateTime.UtcNow
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            _passwordService
                .Setup(pw => pw.VerifyPassword(user, request.Password, user.Passwordhash))
                .Returns(false);


            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _authService.LoginAsync(request));

            // Verify
            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once);

            _passwordService.Verify(
                pw => pw.VerifyPassword(user, request.Password, user.Passwordhash),
                Times.Once);

            _jwtService.Verify(
                jwt => jwt.GenerateToken(It.IsAny<User>()),
                Times.Never);
        }


        [Fact]
        public async Task LoginAsync_WhenLoginIsSuccessful_GeneratesToken()
        {
            var userEmail = "john@example.com";
            var password = "Password123";
            var expectedToken = "generated-token-code";

            var request = new LoginRequest
            {
                Email = userEmail,
                Password = password
            };

            var user = new User
            {
                Id = Guid.NewGuid(),
                Firstname = "John",
                Lastname = "Doe",
                Email = userEmail,
                Username = "johndoe",
                Passwordhash = "hashed_password_123",
                Isactive = true,
                Isdeleted = false,
                Createdat = DateTime.UtcNow
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            _jwtService
                .Setup(repo => repo.GenerateToken(user))
                .Returns(expectedToken);

            _passwordService
                .Setup(repo => repo.VerifyPassword(user, request.Password, user.Passwordhash))
                .Returns(true);

            // Act 

            var result = await _authService.LoginAsync(request);



            // Assert
            Assert.Equal(expectedToken, result);

            // Verify
            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once);

            _passwordService.Verify(
                pw => pw.VerifyPassword(user, request.Password, user.Passwordhash),
                Times.Once);

            _jwtService.Verify(
                jwt => jwt.GenerateToken(user),
                Times.Once);
        }


        [Fact]
        public async Task LoginAsync_WhenLoginIsSuccessful_ReturnsToken()
        {
            //Arrange 
            var userEmail = "john@exapmle.com";
            var userPassword = "Password123";
            var expectedToken = "Generated-jwt-token";

            var request = new LoginRequest
            {
                Email = userEmail,
                Password = userPassword
            };


            var user = new User
            {
                Id = Guid.NewGuid(),
                Firstname = "John",
                Lastname = "Doe",
                Email = userEmail,
                Username = "johndoe",
                Passwordhash = "hashed_password_123",
                Isactive = true,
                Isdeleted = false,
                Createdat = DateTime.UtcNow
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByEmailAsync(userEmail))
                .ReturnsAsync(user);

            _passwordService
                .Setup(repo => repo.VerifyPassword(user, request.Password, user.Passwordhash))
                .Returns(true);

            _jwtService
                .Setup(repo => repo.GenerateToken(user))
                .Returns(expectedToken);

            // Act 
            var result = await _authService.LoginAsync(request);


            // Assert 
            Assert.Equal(expectedToken, result);

            // Verify

            _userRepositoryMock.Verify(
                repo => repo.GetByEmailAsync(userEmail),
                Times.Once);

            _passwordService.Verify(
                pw => pw.VerifyPassword(user, request.Password, user.Passwordhash),
                Times.Once);

            _jwtService.Verify(
                jwt => jwt.GenerateToken(user),
                Times.Once);


        }


        // Get User Permission Async Tests 

        [Fact]
        public async Task GetUserPermissionsAsync_ReturnsUserPermissions()
        {

            //Arrange
            var userId = Guid.NewGuid();

            var expectedPermissions = new List<string>
            {
                "BOOK_READ",
                "BOOK_CREATE",
                "BOOK_DELETE"
            };

            _userRuleRepositoryMock
                .Setup(repo => repo.GetUserPermissionsAsync(userId))
                .ReturnsAsync(expectedPermissions);

            //Act 
            var result = await _authService.GetUserPermissionsAsync(userId);

            // Assert 
            Assert.Equal(expectedPermissions, result);

            //Verify 

            _userRuleRepositoryMock.Verify(
                repo => repo.GetUserPermissionsAsync(userId),
                Times.Once
                );

        
        }
    }
}
