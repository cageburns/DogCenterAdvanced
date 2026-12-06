using System.Security.Claims;
using DogCenterAdvanced.Controllers;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class MedicalRecordsControllerTests
{
    [Fact]
    public async Task Details_WithRecordForDifferentOwner_ReturnsNotFound()
    {
        var medicalRecordService = new Mock<IMedicalRecordService>();
        var dogService = new Mock<IDogService>();

        medicalRecordService
            .Setup(s => s.GetMedicalRecordDetailsByIdAsync(10))
            .ReturnsAsync(new MedicalRecordDetailsViewModel
            {
                Id = 10,
                DogId = 42
            });

        dogService
            .Setup(s => s.IsDogOwnedByUserAsync(42, "user-123"))
            .ReturnsAsync(false);

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!
        );

        userManager
            .Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("user-123");

        var controller = new MedicalRecordsController(
            medicalRecordService.Object,
            dogService.Object,
            userManager.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "User") }, "TestAuthentication"))
            }
        };

        var result = await controller.Details(10);

        Assert.IsType<NotFoundResult>(result);

        dogService.Verify(s => s.IsDogOwnedByUserAsync(42, "user-123"), Times.Once);
    }
}
