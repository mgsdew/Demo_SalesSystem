using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PaymentAPI.Models.DTOs;
using PaymentAPI.Models.Entities;
using PaymentAPI.Repositories.Interfaces;
using PaymentAPI.Services;
using PaymentAPI.Services.Interfaces;
using SalesSystem.Contracts.Messages;
using System.Net.Http;
using Xunit;

namespace PaymentAPI.Tests.Services;

public class CardPaymentServiceTests
{
    private readonly Mock<ICardPaymentRepository> _mockRepository;
    private readonly Mock<ILogger<CardPaymentService>> _mockLogger;
    private readonly Mock<IMessagePublisher> _mockMessagePublisher;
    private readonly Mock<IUserAuthenticationService> _mockUserAuthService;
    private readonly Mock<IUserCacheService> _mockUserCacheService;
    private readonly CardPaymentService _service;

    public CardPaymentServiceTests()
    {
        _mockRepository = new Mock<ICardPaymentRepository>();
        _mockLogger = new Mock<ILogger<CardPaymentService>>();
        _mockMessagePublisher = new Mock<IMessagePublisher>();
        _mockUserAuthService = new Mock<IUserAuthenticationService>();
        _mockUserCacheService = new Mock<IUserCacheService>();
        
        _service = new CardPaymentService(
            _mockRepository.Object,
            _mockLogger.Object,
            _mockMessagePublisher.Object,
            _mockUserAuthService.Object,
            _mockUserCacheService.Object);
    }

    #region CreditCardValidator Tests

    [Theory]
    [InlineData("4532015112830366", true)]  // Valid Visa
    [InlineData("5425233430109903", true)]  // Valid MasterCard
    [InlineData("374245455400126", true)]   // Valid American Express
    [InlineData("6011111111111117", true)]  // Valid Discover
    [InlineData("4532015112830367", false)] // Invalid Visa (wrong checksum)
    [InlineData("1234567890123456", false)] // Invalid card number
    [InlineData("0000000000000000", true)]  // Edge case: all zeros (passes Luhn)
    public void CreditCardValidator_Should_ReturnCorrectValidationResult(string cardNumber, bool expectedResult)
    {
        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreditCardValidator_Should_ReturnFalse_WhenCardNumberIsNullOrEmpty(string cardNumber)
    {
        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("123")]           // Too short
    [InlineData("12345678901234567890")] // Too long
    public void CreditCardValidator_Should_ReturnFalse_WhenCardNumberLengthIsInvalid(string cardNumber)
    {
        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("4532-0151-1283-0366")] // Valid Visa with dashes
    [InlineData("4532 0151 1283 0366")] // Valid Visa with spaces
    public void CreditCardValidator_Should_HandleCardNumberWithSpacesAndDashes(string cardNumber)
    {
        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CreditCardValidator_Should_ReturnFalse_WhenCardNumberContainsLetters()
    {
        // Arrange
        var cardNumber = "453201511283036A";

        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().BeFalse();
    }

    #endregion

    #region DetermineCardType Tests

    [Theory]
    [InlineData("4532015112830366", CardType.Visa)]
    [InlineData("4111111111111111", CardType.Visa)]
    [InlineData("5425233430109903", CardType.MasterCard)]
    [InlineData("5555555555554444", CardType.MasterCard)]
    [InlineData("2221000000000009", CardType.MasterCard)] // New MasterCard range
    [InlineData("374245455400126", CardType.AmericanExpress)]
    [InlineData("371449635398431", CardType.AmericanExpress)]
    [InlineData("6011111111111117", CardType.Discover)]
    [InlineData("6500000000000002", CardType.Discover)]
    [InlineData("9999999999999999", CardType.Unknown)]
    public void DetermineCardType_Should_ReturnCorrectCardType(string cardNumber, CardType expectedCardType)
    {
        // Act
        var result = _service.DetermineCardType(cardNumber);

        // Assert
        result.Should().Be(expectedCardType);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void DetermineCardType_Should_ReturnUnknown_WhenCardNumberIsNullOrEmpty(string cardNumber)
    {
        // Act
        var result = _service.DetermineCardType(cardNumber);

        // Assert
        result.Should().Be(CardType.Unknown);
    }

    #endregion

    #region ValidateCardAsync Tests

    [Fact]
    public async Task ValidateCardAsync_Should_ReturnValidResponse_WhenCardIsValid()
    {
        // Arrange
        var request = new CardPaymentRequestDto
        {
            CardNumber = "4532015112830366"
        };

        // Mock authentication service to return successful response
        _mockUserCacheService.Setup(x => x.GetCachedUserAuthAsync(It.IsAny<string>()))
            .ReturnsAsync((UserAuthenticationResponse)null);
        
        _mockUserAuthService.Setup(x => x.ValidateUserAuthenticationAsync(
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<TimeSpan>()))
            .ReturnsAsync(new UserAuthenticationResponse
            {
                IsAuthenticated = true,
                IsActive = true,
                UserId = "1",
                FullName = "Test User",
                Email = "test@test.com",
                Message = "Authenticated"
            });

        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PaymentAPI.Models.Entities.CardPayment cp, CancellationToken ct) => cp);

        // Act
        var result = await _service.ValidateCardAsync(request, "test-user");

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.CardType.Should().Be(CardType.Visa);
        result.MaskedCardNumber.Should().Be("************0366");
        result.Message.Should().Be("Card number is valid");
        result.ValidatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ValidateCardAsync_Should_ReturnInvalidResponse_WhenCardIsInvalid()
    {
        // Arrange
        var request = new CardPaymentRequestDto
        {
            CardNumber = "4532015112830367" // Invalid checksum
        };

        // Mock authentication service
        _mockUserCacheService.Setup(x => x.GetCachedUserAuthAsync(It.IsAny<string>()))
            .ReturnsAsync((UserAuthenticationResponse)null);
        
        _mockUserAuthService.Setup(x => x.ValidateUserAuthenticationAsync(
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<TimeSpan>()))
            .ReturnsAsync(new UserAuthenticationResponse
            {
                IsAuthenticated = true,
                IsActive = true,
                UserId = "1",
                FullName = "Test User",
                Message = "Authenticated"
            });

        // Act
        var result = await _service.ValidateCardAsync(request, "test-user");

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Message.Should().Be("Card number is invalid");

        // Verify that SaveAsync was never called for invalid cards
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCardAsync_Should_ThrowArgumentNullException_WhenRequestIsNull()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.ValidateCardAsync(null, "test-user"));
    }

    [Fact]
    public async Task ValidateCardAsync_Should_SaveValidationResultToRepository()
    {
        // Arrange
        var request = new CardPaymentRequestDto
        {
            CardNumber = "5425233430109903"
        };
        // Mock authentication service
        _mockUserCacheService.Setup(x => x.GetCachedUserAuthAsync(It.IsAny<string>()))
            .ReturnsAsync((UserAuthenticationResponse)null);
        
        _mockUserAuthService.Setup(x => x.ValidateUserAuthenticationAsync(
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<TimeSpan>()))
            .ReturnsAsync(new UserAuthenticationResponse
            {
                IsAuthenticated = true,
                IsActive = true,
                UserId = "1",
                FullName = "Test User",
                Message = "Authenticated"
            });
        PaymentAPI.Models.Entities.CardPayment savedCardPayment = null;

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type
        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()))
            .Callback<PaymentAPI.Models.Entities.CardPayment, CancellationToken>((cp, ct) => savedCardPayment = cp)
            .ReturnsAsync((PaymentAPI.Models.Entities.CardPayment cp, CancellationToken ct) => cp);
#pragma warning restore CS8625

        // Act
        await _service.ValidateCardAsync(request, "test-user");

        // Assert
        savedCardPayment.Should().NotBeNull();
        savedCardPayment.CardNumber.Should().Be(request.CardNumber);
        savedCardPayment.IsValid.Should().BeTrue();
        savedCardPayment.CardType.Should().Be(CardType.MasterCard);
        savedCardPayment.Id.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task ValidateCardAsync_Should_NotSaveInvalidCardToRepository()
    {
        // Arrange
        var request = new CardPaymentRequestDto
        {
            CardNumber = "4532015112830367" // Invalid card (last digit changed)
        };

        // Mock authentication service
        _mockUserCacheService.Setup(x => x.GetCachedUserAuthAsync(It.IsAny<string>()))
            .ReturnsAsync((UserAuthenticationResponse)null);
        
        _mockUserAuthService.Setup(x => x.ValidateUserAuthenticationAsync(
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<TimeSpan>()))
            .ReturnsAsync(new UserAuthenticationResponse
            {
                IsAuthenticated = true,
                IsActive = true,
                UserId = "1",
                FullName = "Test User",
                Message = "Authenticated"
            });

        // Act
        var result = await _service.ValidateCardAsync(request, "test-user");

        // Assert
        result.IsValid.Should().BeFalse();
        result.Message.Should().Be("Card number is invalid");

        // Verify that SaveAsync was never called
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidateCardAsync_Should_RespectCancellationToken()
    {
        // Arrange
        var request = new CardPaymentRequestDto
        {
            CardNumber = "4532015112830366"
        };

        // Mock authentication service to throw on cancellation
        _mockUserCacheService.Setup(x => x.GetCachedUserAuthAsync(It.IsAny<string>()))
            .ReturnsAsync((UserAuthenticationResponse)null);
        
        _mockUserAuthService.Setup(x => x.ValidateUserAuthenticationAsync(
                It.IsAny<string>(), 
                It.IsAny<string>(), 
                It.IsAny<TimeSpan>()))
            .ThrowsAsync(new TaskCanceledException());

        var cts = new CancellationTokenSource();
        cts.Cancel();

        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<PaymentAPI.Models.Entities.CardPayment>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new TaskCanceledException());

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type
        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => _service.ValidateCardAsync(request, "test-user", cts.Token));
#pragma warning restore CS8600
    }

    #endregion

    #region Luhn Algorithm Edge Cases

    [Theory]
    [InlineData("4532015112830366")] // Valid 16-digit card
    [InlineData("6011111111111117")] // Valid 16-digit card
    [InlineData("378282246310005")] // Valid 15-digit Amex
    public void CreditCardValidator_Should_ValidateDifferentCardLengths(string cardNumber)
    {
        // Act
        var result = _service.CreditCardValidator(cardNumber);

        // Assert
        result.Should().BeTrue();
    }

    #endregion
}
