using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class ServiceServiceTests
{
    [Fact]
    public async Task CreateServiceAsync_WithValidData_SavesService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var serviceService = new ServiceService(context);

        var model = new ServiceCreateViewModel
        {
            ServiceName = "Advanced Obedience Training",
            ServiceType = "School",
            Price = 250.00m,
            DurationMinutes = 90,
            Capacity = 10,
            Description = "Advanced obedience training for experienced dogs."
        };

        await serviceService.CreateServiceAsync(model);

        var savedService = await context.Services.SingleAsync();

        Assert.Equal("Advanced Obedience Training", savedService.ServiceName);
        Assert.Equal("School", savedService.ServiceType);
        Assert.Equal(250.00m, savedService.Price);
        Assert.Equal(90, savedService.DurationMinutes);
        Assert.Equal(10, savedService.Capacity);
        Assert.Equal("Advanced obedience training for experienced dogs.", savedService.Description);
    }



    [Fact]
    public async Task EditServiceAsync_WithValidData_UpdatesService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Basic Grooming",
            ServiceType = "Salon",
            Price = 40.00m,
            DurationMinutes = 60,
            Capacity = 1,
            Description = "Basic grooming for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var model = new ServiceEditViewModel
        {
            Id = service.Id,
            ServiceName = "Full Grooming",
            ServiceType = "Salon",
            Price = 65.00m,
            DurationMinutes = 90,
            Capacity = 1,
            Description = "Full grooming including bath, brushing and nail trimming."
        };

        await serviceService.EditServiceAsync(model);

        var updatedService = await context.Services.SingleAsync();

        Assert.Equal(service.Id, updatedService.Id);
        Assert.Equal("Full Grooming", updatedService.ServiceName);
        Assert.Equal("Salon", updatedService.ServiceType);
        Assert.Equal(65.00m, updatedService.Price);
        Assert.Equal(90, updatedService.DurationMinutes);
        Assert.Equal(1, updatedService.Capacity);
        Assert.Equal("Full grooming including bath, brushing and nail trimming.", updatedService.Description);
    }



    [Fact]
    public async Task GetServiceDetailsByIdAsync_WithExistingService_ReturnsServiceDetails()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Puppy Socialization",
            ServiceType = "School",
            Price = 120.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group socialization classes for young puppies."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var result = await serviceService.GetServiceDetailsByIdAsync(service.Id);

        Assert.Equal(service.Id, result.Id);
        Assert.Equal("Puppy Socialization", result.ServiceName);
        Assert.Equal("School", result.ServiceType);
        Assert.Equal(120.00m, result.Price);
        Assert.Equal(60, result.DurationMinutes);
        Assert.Equal(10, result.Capacity);
        Assert.Equal("Group socialization classes for young puppies.", result.Description);
    }



    [Fact]
    public async Task DeleteServiceAsync_WithExistingService_RemovesService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Nail Trimming",
            ServiceType = "Salon",
            Price = 25.00m,
            DurationMinutes = 30,
            Capacity = 1,
            Description = "Nail trimming service for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        await serviceService.DeleteServiceAsync(service.Id);

        var deletedService = await context.Services.FindAsync(service.Id);

        Assert.Null(deletedService);
    }
}