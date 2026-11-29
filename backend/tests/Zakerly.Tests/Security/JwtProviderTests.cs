using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Zakerly.Domain.Entities;
using Zakerly.Domain.Enums;
using Zakerly.Infrastructure.Security;

namespace Zakerly.Tests.Security;

public class JwtProviderTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly JwtProvider _provider;

    public JwtProviderTests()
    {
        _configurationMock = new Mock<IConfiguration>();

        // Setup configuration values
        _configurationMock.Setup(x => x["JwtSettings:Key"])
            .Returns("super_secret_key_that_is_long_enough_for_valid_key");
        _configurationMock.Setup(x => x["JwtSettings:Issuer"])
            .Returns("test_issuer");
        _configurationMock.Setup(x => x["JwtSettings:Audience"])
            .Returns("test_audience");
        _configurationMock.Setup(x => x["JwtSettings:AccessTokenExpiryInMinutes"])
            .Returns("15");
        _configurationMock.Setup(x => x["JwtSettings:RefreshTokenExpiryInDays"])
            .Returns("7");

        _provider = new JwtProvider(_configurationMock.Object);
    }

    [Fact]
    public void GenerateAccessToken_Should_ReturnValidToken_When_UserIsValid()
    {
        // Arrange
        var user = new User("Test User", "test@example.com", "hashed_password", UserRole.Instructor);
        var userType = typeof(User);
        var idField = userType.GetProperty("Id");
        idField!.SetValue(user, Guid.NewGuid());

        // Act
        var token = _provider.GenerateAccessToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Should().Contain("."); // JWT tokens have dots separating parts
    }

    [Fact]
    public void GenerateRefreshToken_Should_ReturnValidBase64String()
    {
        // Act
        var refreshToken = _provider.GenerateRefreshToken();

        // Assert
        refreshToken.Should().NotBeNullOrEmpty();
        // Should be valid base64
        var bytes = Convert.FromBase64String(refreshToken);
        bytes.Length.Should().Be(64);
    }

    [Fact]
    public void HashRefreshToken_Should_ReturnConsistentHash()
    {
        // Arrange
        var refreshToken = _provider.GenerateRefreshToken();

        // Act
        var hash1 = _provider.HashRefreshToken(refreshToken);
        var hash2 = _provider.HashRefreshToken(refreshToken);

        // Assert
        hash1.Should().NotBeNullOrEmpty();
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void ValidateRefreshToken_Should_ReturnTrue_When_TokenMatchesHash()
    {
        // Arrange
        var refreshToken = _provider.GenerateRefreshToken();
        var hash = _provider.HashRefreshToken(refreshToken);

        // Act
        var result = _provider.ValidateRefreshToken(refreshToken, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateRefreshToken_Should_ReturnFalse_When_TokenDoesNotMatchHash()
    {
        // Arrange
        var refreshToken1 = _provider.GenerateRefreshToken();
        var refreshToken2 = _provider.GenerateRefreshToken();
        var hash = _provider.HashRefreshToken(refreshToken1);

        // Act
        var result = _provider.ValidateRefreshToken(refreshToken2, hash);

        // Assert
        result.Should().BeFalse();
    }
}