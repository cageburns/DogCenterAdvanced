using DogCenterAdvanced.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class UserManagementControllerTests
{
    [Fact]
    public async Task AssignRole_WithValidUserAndRole_AssignsRole()
    {
        var user = new IdentityUser
        {
            Id = "user-123",
            Email = "doctor@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!
        );

        userManager
            .Setup(m => m.FindByIdAsync("user-123"))
            .ReturnsAsync(user);

        userManager
            .Setup(m => m.IsInRoleAsync(user, "Doctor"))
            .ReturnsAsync(false);

        userManager
            .Setup(m => m.AddToRoleAsync(user, "Doctor"))
            .ReturnsAsync(IdentityResult.Success);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();

        var roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object,
            null!, null!, null!, null!);

        roleManager
            .Setup(m => m.RoleExistsAsync("Doctor"))
            .ReturnsAsync(true);

        var controller = new UserManagementController(userManager.Object, roleManager.Object);

        var result = await controller.AssignRole("user-123", "Doctor");

        userManager.Verify(m => m.AddToRoleAsync(user, "Doctor"),Times.Once);

        var redirect = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal("Index", redirect.ActionName);
    }



    [Fact]
    public async Task RemoveRole_WithExistingRole_RemovesRole()
    {
        var user = new IdentityUser
        {
            Id = "user-123",
            Email = "doctor@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        userManager
            .Setup(m => m.FindByIdAsync("user-123"))
            .ReturnsAsync(user);

        userManager
            .Setup(m => m.IsInRoleAsync(user, "Doctor"))
            .ReturnsAsync(true);

        userManager
            .Setup(m => m.RemoveFromRoleAsync(user, "Doctor"))
            .ReturnsAsync(IdentityResult.Success);

        var roleStore = new Mock<IRoleStore<IdentityRole>>();

        var roleManager = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object,
            null!, null!, null!, null!);

        var controller = new UserManagementController(userManager.Object, roleManager.Object);

        var result = await controller.RemoveRole("user-123", "Doctor");

        userManager.Verify(m => m.RemoveFromRoleAsync(user, "Doctor"), Times.Once);

        var redirect = Assert.IsType<RedirectToActionResult>(result);

        Assert.Equal("Index", redirect.ActionName);
    }

}
