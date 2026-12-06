using System.Security.Claims;
using DogCenterAdvanced.Controllers;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class EnrollmentsControllerTests
{
    [Fact]
    public async Task Create_WithDuplicateEnrollment_ReturnsViewWithValidationError()
    {
        var enrollmentService = new Mock<IEnrollmentService>();

        var model = new EnrollmentCreateViewModel
        {
            ScheduleId = 1,
            DogId = 2
        };

        enrollmentService
            .Setup(s => s.CreateEnrollmentAsync(model, "user-123", false))
            .ThrowsAsync(new InvalidOperationException("Already enrolled"));

        enrollmentService
            .Setup(s => s.GetEnrollmentCreateViewModelAsync(1, "user-123", false))
            .ReturnsAsync(new EnrollmentCreateViewModel
            {
                ScheduleId = 1,
                AvailableDogs = new List<SelectListItem>
                {
                    new SelectListItem { Value = "2", Text = "Rocky" }
                }
            });

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        userManager
            .Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>()))
            .Returns("user-123");

        var controller = new EnrollmentsController(
            enrollmentService.Object, userManager.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.Role, "User") },
                    "TestAuthentication"))
            }
        };

        var result = await controller.Create(model);

        var view = Assert.IsType<ViewResult>(result);

        Assert.Same(model, view.Model);
        Assert.False(controller.ModelState.IsValid);
        Assert.Single(model.AvailableDogs);
    }
}
