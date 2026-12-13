using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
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

        int serviceId = await serviceService.CreateServiceAsync(model);

        var savedService = await context.Services.SingleAsync();

        Assert.Equal(savedService.Id, serviceId);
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



    [Fact]
    public async Task GetServicesAsync_WithSearchQuery_ReturnsMatchingServices()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var services = new List<DogCenterAdvanced.Models.Entities.Service>
        {
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Basic Grooming",
                ServiceType = "Salon",
                Price = 40.00m,
                DurationMinutes = 60,
                Capacity = 1,
                Description = "Bathing and brushing"
            },
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Puppy Training",
                ServiceType = "School",
                Price = 120.00m,
                DurationMinutes = 60,
                Capacity = 10,
                Description = "Training for young puppies"
            },
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Nail Trimming",
                ServiceType = "Salon",
                Price = 25.00m,
                DurationMinutes = 30,
                Capacity = 1,
                Description = "Nail care for dogs"
            }
        };

        context.Services.AddRange(services);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var result = await serviceService.GetServicesAsync(
            searchQuery: "Grooming");

        var matchingService = Assert.Single(result);

        Assert.Equal("Basic Grooming", matchingService.ServiceName);
        Assert.Equal("Salon", matchingService.ServiceType);
    }



    [Fact]
    public async Task GetServicesAsync_WithServiceType_ReturnsMatchingServices()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var services = new List<DogCenterAdvanced.Models.Entities.Service>
        {
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Puppy Training",
                ServiceType = "School",
                Price = 120.00m,
                DurationMinutes = 60,
                Capacity = 10,
                Description = "Basic training for puppies"
            },
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Advanced Obedience",
                ServiceType = "School",
                Price = 250.00m,
                DurationMinutes = 90,
                Capacity = 8,
                Description = "Advanced training for experienced dogs"
            },
            new DogCenterAdvanced.Models.Entities.Service
            {
                ServiceName = "Basic Grooming",
                ServiceType = "Salon",
                Price = 40.00m,
                DurationMinutes = 60,
                Capacity = 1,
                Description = "Bathing and brushing"
            }
        };

        context.Services.AddRange(services);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var result = (await serviceService.GetServicesAsync(
            serviceType: "School")).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Advanced Obedience", result[0].ServiceName);
        Assert.Equal("Puppy Training", result[1].ServiceName);
        Assert.All(result, service => Assert.Equal("School", service.ServiceType));
    }


    [Fact]
    public async Task EditServiceAsync_WithArchiveStatusTrue_ArchivesService()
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
            Description = "Basic grooming for dogs.",
            IsArchived = false
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var model = new ServiceEditViewModel
        {
            Id = service.Id,
            ServiceName = service.ServiceName,
            ServiceType = service.ServiceType,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Capacity = service.Capacity,
            Description = service.Description,
            IsArchived = true
        };

        await serviceService.EditServiceAsync(model);

        var updatedService = await context.Services.SingleAsync();

        Assert.True(updatedService.IsArchived);
    }


    [Fact]
    public async Task EditServiceAsync_WithArchiveStatusFalse_RestoresService()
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
            Description = "Basic grooming for dogs.",
            IsArchived = true
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var model = new ServiceEditViewModel
        {
            Id = service.Id,
            ServiceName = service.ServiceName,
            ServiceType = service.ServiceType,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Capacity = service.Capacity,
            Description = service.Description,
            IsArchived = false
        };

        await serviceService.EditServiceAsync(model);

        var updatedService = await context.Services.SingleAsync();

        Assert.False(updatedService.IsArchived);
    }


    [Fact]
    public async Task EditServiceAsync_WithUpcomingSession_PreventsArchiving()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs.",
            IsArchived = false
        };

        var startTime = DateTime.Now.AddDays(7);

        var schedule = new DogCenterAdvanced.Models.Entities.Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var model = new ServiceEditViewModel
        {
            Id = service.Id,
            ServiceName = service.ServiceName,
            ServiceType = service.ServiceType,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Capacity = service.Capacity,
            Description = service.Description,
            IsArchived = true
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => serviceService.EditServiceAsync(model));

        var updatedService = await context.Services.SingleAsync();

        Assert.False(updatedService.IsArchived);
    }


    [Fact]
    public async Task CreateScheduleAsync_WithArchivedService_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs.",
            IsArchived = true
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var model = new ScheduleCreateViewModel
        {
            ServiceId = service.Id,
            StartsAt = DateTime.Now.AddDays(7),
            DurationMinutes = 60,
            Capacity = 10,
            Location = "Training Field"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => scheduleService.CreateScheduleAsync(model));

        Assert.Empty(context.Schedules);
    }


    [Fact]
    public async Task EditScheduleAsync_WithArchivedServiceAndFutureDate_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs.",
            IsArchived = true
        };

        var startTime = DateTime.Now.AddDays(-7);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var model = new ScheduleEditViewModel
        {
            Id = schedule.Id,
            ServiceId = service.Id,
            StartsAt = DateTime.Now.AddDays(7),
            DurationMinutes = 60,
            Capacity = 10,
            Location = "Training Field"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => scheduleService.EditScheduleAsync(model));

        var updatedSchedule = await context.Schedules.SingleAsync();

        Assert.Equal(startTime, updatedSchedule.StartsAt);
    }


    [Fact]
    public async Task EditServiceAsync_WithCompletedSession_ArchivesService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs.",
            IsArchived = false
        };

        var startTime = DateTime.Now.AddDays(-7);

        var schedule = new DogCenterAdvanced.Models.Entities.Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var model = new ServiceEditViewModel
        {
            Id = service.Id,
            ServiceName = service.ServiceName,
            ServiceType = service.ServiceType,
            Price = service.Price,
            DurationMinutes = service.DurationMinutes,
            Capacity = service.Capacity,
            Description = service.Description,
            IsArchived = true
        };

        await serviceService.EditServiceAsync(model);

        var updatedService = await context.Services.SingleAsync();
        var savedSchedule = await context.Schedules.SingleAsync();

        Assert.True(updatedService.IsArchived);
        Assert.Equal(service.Id, savedSchedule.ServiceId);
    }


    [Fact]
    public async Task GetServicesAsync_WithDefaultFilter_ReturnsOnlyActiveServices()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var activeService = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training.",
            IsArchived = false
        };

        var archivedService = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Puppy Training",
            ServiceType = "School",
            Price = 40.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Training for puppies.",
            IsArchived = true
        };

        context.Services.AddRange(activeService, archivedService);
        await context.SaveChangesAsync();

        var serviceService = new ServiceService(context);

        var result = await serviceService.GetServicesAsync();

        var matchingService = Assert.Single(result);

        Assert.Equal(activeService.Id, matchingService.Id);
        Assert.False(matchingService.IsArchived);
    }
}