using BookVault.Application.Services;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Exceptions;
using Moq;
using Xunit;
using System.Security.Cryptography.X509Certificates;
using BookVault.Domain.Entities;
using BookVault.Application.DTOs.Rules;

namespace BookVault.Application.Test
{
    public class RuleServiceTest
    {

        private readonly Mock<IUserRuleRepository> _userRuleRepositoryMock;
        private readonly Mock<IRuleRepository> _ruleRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;

        private readonly RuleService _ruleService;

        public RuleServiceTest()
        {
            _ruleRepositoryMock = new Mock<IRuleRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _userRuleRepositoryMock = new Mock<IUserRuleRepository>();

            _ruleService = new RuleService(
                _userRuleRepositoryMock.Object,
                _ruleRepositoryMock.Object,
                _userRepositoryMock.Object
            );
        }

        [Fact]
        public async Task HasPermissionAsync_WhenPermissionExists_ReturnsTrue()
        {

            //Arrange
            var userId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";

            _userRuleRepositoryMock
                .Setup(repo => repo.HasPermissionAsync(userId, ruleCode))
                .ReturnsAsync(true);

            //Act&Assert

            var result = await _ruleService.HasPermissionAsync(userId, ruleCode);

            Assert.True(result);
        }

        [Fact]
        public async Task HasPermissionAsync_WhenUserDoesNotHavePermission_ReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";

            _userRuleRepositoryMock
                .Setup(repo => repo.HasPermissionAsync(userId, ruleCode))
                .ReturnsAsync(false);

            // Act
            var result = await _ruleService.HasPermissionAsync(userId, ruleCode);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CreateAsync_WhenRuleCodeAlreadyExists_ThrowsConflictException()
        {
            // Arrange 



            var createRuleDto = new CreateRuleRequest
            {
                Code = "TEST_CODE",
                RuleName = "Test Rule",
                Description = "Test description"
            };


            var existingRule = new Rule
            {
                Id = Guid.NewGuid(),
                Code = "TEST_CODE"
            };

            _ruleRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(createRuleDto.Code))
                .ReturnsAsync(existingRule);

            // Act&Assert
            await Assert.ThrowsAsync<ConflictException>(
                 () => _ruleService.CreateAsync(
                     createRuleDto.Code,
                     createRuleDto.RuleName,
                     createRuleDto.Description));


            //Verify

            _ruleRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Rule>()),
                Times.Never);

            _ruleRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Never);

        }

        [Fact]

        public async Task AssignPermissionAsync_WhenUserNotFound_ThrowsNotFoundException()
        {

            //Arrange 
            var userId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";

            _userRepositoryMock
                .Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync((User)null);

            // Act&Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _ruleService.AssignPermissionAsync(userId, ruleCode)
                );

            //Verify 
            _ruleRepositoryMock.Verify(
                repo => repo.GetByCodeAsync(It.IsAny<string>()),
                Times.Never);

            _userRuleRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<UserRule>()),
                Times.Never);

            _userRuleRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Never);

        }

        [Fact]

        public async Task AssignPermissionAsync_WhenRuleNotFound_ThrowsNotFoundException()
        {

            //Arrange 
            var userId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";

            var existingUser = new User
            {
                Id = userId
            };

            _userRepositoryMock
               .Setup(repo => repo.GetByIdAsync(userId))
               .ReturnsAsync(existingUser);

            _ruleRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(ruleCode))
                .ReturnsAsync((Rule)null);

            // Act&Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _ruleService.AssignPermissionAsync(userId, ruleCode)
                );

            //Verify 


            _userRuleRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<UserRule>()),
                Times.Never);

            _userRuleRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Never);

        }

        [Fact]
        public async Task AssignPermissionAsync_WhenRuleInactive_ThrowsConflictException()
        {
            //Arrange 
            var userId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";
            var isActive = false;

            var existingUser = new User
            {
                Id = userId
            };

            var existingRule = new Rule
            {
                Id = Guid.NewGuid(),
                Code = ruleCode,
                Isactive = isActive
            };

            _userRepositoryMock
               .Setup(repo => repo.GetByIdAsync(userId))
               .ReturnsAsync(existingUser);

            _ruleRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(ruleCode))
                .ReturnsAsync(existingRule);

            //Act&Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => _ruleService.AssignPermissionAsync(userId, ruleCode)
            );

            //Verify 


            _userRuleRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<UserRule>()),
                Times.Never);

            _userRuleRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Never);
        }


        [Fact]
        public async Task ssignPermissionAsync_WhenUserRuleExists()
        {
            var userId = Guid.NewGuid();
            var ruleId = Guid.NewGuid();
            var ruleCode = "BOOK_READ";
            var assignedBy = Guid.NewGuid();
            var expiresAt = DateTimeOffset.UtcNow.AddDays(30);


            var existingUser = new User
            {
                Id = userId
            };


            var existingRule = new Rule
            {
                Id = ruleId,
                Code = ruleCode,
                Isactive = true
            };

            var existingUserRule = new UserRule
            {
                Userid = userId,
                Ruleid = ruleId,
                Isallowed = false
            };

            _userRepositoryMock
                .Setup(repo => repo.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);

            _ruleRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(ruleCode))
                .ReturnsAsync(existingRule);

            _userRuleRepositoryMock
                .Setup(repo => repo.GetByUserAndRuleAsync(userId, ruleId))
                .ReturnsAsync(existingUserRule);


            // Act 
            await _ruleService.AssignPermissionAsync(
                userId,
                ruleCode,
                assignedBy,
                expiresAt
                );


            //Assert
            Assert.True(existingUserRule.Isallowed);
            Assert.Equal(assignedBy, existingUserRule.Assignedby);
            Assert.Equal(expiresAt, existingUserRule.Expiresat);


            //Verify
            _userRuleRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<UserRule>()),
                Times.Never

                );

            _userRuleRepositoryMock.Verify(
                repo => repo.SaveChangesAsync(),
                Times.Once
                );

        }
    }
}
