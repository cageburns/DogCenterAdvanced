using System.Security.Claims;
using DogCenterAdvanced.Controllers;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class DogsControllerTests
{
    [Fact]
    public async Task Details_WithDogOwnedByDifferentUser_ReturnsNotFound()
    {
        var dogService = new Mock<IDogService>();
        var medicalRecordService = new Mock<IMedicalRecordService>();
        var enrollmentService = new Mock<IEnrollmentService>();

        dogService
            .Setup(s => s.IsDogOwnedByUserAsync(42, "user-123"))
            .ReturnsAsync(false);

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        userManager
            .Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("user-123");

        var controller = new DogsController(
            dogService.Object,
            medicalRecordService.Object,
            enrollmentService.Object,
            userManager.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "User") }, "TestAuthentication"))
            }
        };

        var result = await controller.Details(42);

        Assert.IsType<NotFoundResult>(result);

        dogService.Verify( s => s.GetDogDetailsByIdAsync(It.IsAny<int>()), Times.Never);
    }
}
