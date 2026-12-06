using DogCenterAdvanced.Common;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class NotFutureDateAttributeTests
{
    [Fact]
    public void GetValidationResult_WithFutureDate_ReturnsValidationError()
    {
        var attribute = new NotFutureDateAttribute();

        var futureDate = DateTime.Today.AddDays(1);

        var validationContext = new ValidationContext(new object());

        var result = attribute.GetValidationResult(futureDate, validationContext);

        Assert.NotNull(result);
    }


    [Fact]
    public void GetValidationResult_WithPastDate_ReturnsSuccess()
    {
        var attribute = new NotFutureDateAttribute();

        var pastDate = DateTime.Today.AddYears(-3);

        var validationContext = new ValidationContext(new object());

        var result = attribute.GetValidationResult(pastDate, validationContext);

        Assert.Null(result);
    }

}