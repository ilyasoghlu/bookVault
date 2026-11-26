using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BookVault.Application.Models.Auth;
using BookVault.Application.Services.Auth;
using BookVault.Domain.Entities;

namespace BookVault.Application.Test
{
    public class JwtServiceTest
    {
        private readonly JwtSettings _jwtSettings;
        private readonly JwtService _jwtService;

        public JwtServiceTest()
        {
            _jwtSettings = new JwtSettings
            {
                SecretKey = "SuperSecretKeyForUnitTestingPurposesOnly12345!",
                Issuer = "BookVaultIssuer",
                Audience = "BookVaultAudience",
                ExpirationMinutes = 60
            };

            _jwtService = new JwtService(_jwtSettings);
        }

        [Fact]
        public void GenerateToken_WhenUserIsValid_ReturnsNonEmptyJwtToken()
        {

            //Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                Username = "johndoe"
            };

            //Act 

            var token = _jwtService.GenerateToken(user);
            var handler = new JwtSecurityTokenHandler();

            //Assert

            Assert.NotEmpty(token);
            Assert.True(handler.CanReadToken(token));

        }

        [Fact]
        public void GenerateToken_WhenUserIsValid_ContainsExpectedClaims()
        {
            //Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                Username = "johndoe"
            };

            //Act 
            var token = _jwtService.GenerateToken(user);
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            //Assert

            Assert.Equal(
                user.Id.ToString(),
                jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value
                );

            Assert.Equal(
                user.Email,
                 jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)?.Value);

            Assert.Equal(
                user.Username,
                jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value);

            Assert.Equal(
                user.Id.ToString(),
                jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);


        }

        [Fact]
        public void GenerateToken_WhenUserIsValid_SetsExpectedIssuerAudienceAndExpiration()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                Username = "johndoe"
            };

            var jwtSettings = new JwtSettings
            {
                Issuer = "https://auth.bookvault.local",
                Audience = "https://api.bookvault.local",
                SecretKey = "super-secret-key-for-bookvault-tests-123456!",
                ExpirationMinutes = 60
            };

            var sut = new JwtService(jwtSettings);
            var beforeGeneration = DateTime.UtcNow;

            // Act
            var tokenString = sut.GenerateToken(user);

            var afterGeneration = DateTime.UtcNow;

            // Assert
            Assert.False(string.IsNullOrWhiteSpace(tokenString));

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(tokenString);

            Assert.Equal(jwtSettings.Issuer, jwtToken.Issuer);
            Assert.Contains(jwtSettings.Audience, jwtToken.Audiences);

            var expectedMinExpiration = beforeGeneration.AddMinutes(jwtSettings.ExpirationMinutes);
            var expectedMaxExpiration = afterGeneration.AddMinutes(jwtSettings.ExpirationMinutes);

            // JwtSecurityToken.ValidTo saniyə dəqiqliyi ilə saxlanılır
            Assert.InRange(
                jwtToken.ValidTo,
                expectedMinExpiration.AddSeconds(-1),
                expectedMaxExpiration.AddSeconds(1));
        }

        [Fact]
        public void GenerateToken_WhenSecretKeyIsTooShort_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                Username = "johndoe"
            };

            var jwtSettings = new JwtSettings
            {
                Issuer = "https://auth.bookvault.local",
                Audience = "https://api.bookvault.local",
                SecretKey = "super-secret",
                ExpirationMinutes = 60
            };

            var sut = new JwtService(jwtSettings);

            // Act & Assert

            Assert.Throws<ArgumentOutOfRangeException>(
                () => sut.GenerateToken(user)
                );
        }
    }
}
