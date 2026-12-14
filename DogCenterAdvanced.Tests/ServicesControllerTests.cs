using System.Security.Claims;
using DogCenter.Controllers;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class ServicesControllerTests
{
    [Fact]
    public async Task Details_WithArchivedServiceAndRegularUser_ReturnsNotFound()
    {
        var serviceService = new Mock<IServiceService>();

        serviceService
            .Setup(s => s.GetServiceDetailsByIdAsync(1))
            .ReturnsAsync(new ServiceDetailsViewModel
            {
                Id = 1,
                IsArchived = true
            });

        var controller = new ServicesController(serviceService.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "User") }, "TestAuthentication"))
            }
        };

        var result = await controller.Details(1);

        Assert.IsType<NotFoundResult>(result);
    }


    [Fact]
    public async Task Details_WithArchivedServiceAndAdmin_ReturnsView()
    {
        var serviceService = new Mock<IServiceService>();

        var model = new ServiceDetailsViewModel
        {
            Id = 1,
            IsArchived = true
        };

        serviceService
            .Setup(s => s.GetServiceDetailsByIdAsync(1))
            .ReturnsAsync(model);

        var controller = new ServicesController(serviceService.Object);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "Admin") }, "TestAuthentication"))
            }
        };

        var result = await controller.Details(1);

        var view = Assert.IsType<ViewResult>(result);

        Assert.Same(model, view.Model);
    }
}