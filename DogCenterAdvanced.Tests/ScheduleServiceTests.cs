using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class ScheduleServiceTests
{
    [Fact]
    public async Task CreateScheduleAsync_WithValidData_SavesSchedule()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Puppy Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Training classes for puppies."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var startTime = new DateTime(2027, 1, 15, 10, 0, 0);

        var model = new ScheduleCreateViewModel
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            DurationMinutes = 60,
            Capacity = 10,
            Location = "Training Field A",
            Notes = "Bring treats and a leash."
        };

        int scheduleId = await scheduleService.CreateScheduleAsync(model);

        var savedSchedule = await context.Schedules.SingleAsync();

        Assert.Equal(savedSchedule.Id, scheduleId);
        Assert.Equal(service.Id, savedSchedule.ServiceId);
        Assert.Equal(startTime, savedSchedule.StartsAt);
        Assert.Equal(startTime.AddMinutes(60), savedSchedule.EndsAt);
        Assert.Equal(10, savedSchedule.Capacity);
        Assert.Equal("Training Field A", savedSchedule.Location);
        Assert.Equal("Bring treats and a leash.", savedSchedule.Notes);
    }


    [Fact]
    public async Task EditScheduleAsync_WithValidData_UpdatesSchedule()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 150.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var schedule = new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = new DateTime(2027, 2, 10, 10, 0, 0),
            EndsAt = new DateTime(2027, 2, 10, 11, 0, 0),
            Capacity = 10,
            Location = "Training Field A",
            Notes = "Morning class."
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var newStartTime = new DateTime(2027, 2, 10, 14, 0, 0);

        var model = new ScheduleEditViewModel
        {
            Id = schedule.Id,
            ServiceId = service.Id,
            StartsAt = newStartTime,
            DurationMinutes = 90,
            Capacity = 8,
            Location = "Training Field B",
            Notes = "Afternoon class."
        };

        await scheduleService.EditScheduleAsync(model);

        var updatedSchedule = await context.Schedules.SingleAsync();

        Assert.Equal(schedule.Id, updatedSchedule.Id);
        Assert.Equal(service.Id, updatedSchedule.ServiceId);
        Assert.Equal(newStartTime, updatedSchedule.StartsAt);
        Assert.Equal(newStartTime.AddMinutes(90), updatedSchedule.EndsAt);
        Assert.Equal(8, updatedSchedule.Capacity);
        Assert.Equal("Training Field B", updatedSchedule.Location);
        Assert.Equal("Afternoon class.", updatedSchedule.Notes);
    }



    [Fact]
    public async Task GetScheduleDetailsByIdAsync_WithExistingSchedule_ReturnsScheduleDetails()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Agility Training",
            ServiceType = "School",
            Price = 120.00m,
            DurationMinutes = 90,
            Capacity = 8,
            Description = "Agility training for active dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = new DateTime(2027, 3, 15, 10, 0, 0);

        var schedule = new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(90),
            Capacity = 8,
            Location = "Agility Field",
            Notes = "Bring water for your dog."
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var result = await scheduleService.GetScheduleDetailsByIdAsync(schedule.Id);

        Assert.Equal(schedule.Id, result.Id);
        Assert.Equal(service.Id, result.ServiceId);
        Assert.Equal("Agility Training", result.ServiceName);
        Assert.Equal(startTime, result.StartsAt);
        Assert.Equal(startTime.AddMinutes(90), result.EndsAt);
        Assert.Equal(8, result.Capacity);
        Assert.Equal("Agility Field", result.Location);
        Assert.Equal("Bring water for your dog.", result.Notes);
    }



    [Fact]
    public async Task DeleteScheduleAsync_WithExistingSchedule_RemovesSchedule()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Behavior Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 6,
            Description = "Behavior training for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = new DateTime(2027, 4, 10, 10, 0, 0);

        var schedule = new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 6,
            Location = "Training Field C",
            Notes = "Small group session."
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        await scheduleService.DeleteScheduleAsync(schedule.Id);

        var deletedSchedule = await context.Schedules.FindAsync(schedule.Id);

        Assert.Null(deletedSchedule);
    }



    [Fact]
    public async Task GetSchedulesAsync_WithExistingSchedules_ReturnsSchedulesInChronologicalOrder()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var schedules = new List<DogCenterAdvanced.Models.Entities.Schedule>
    {
        new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = new DateTime(2027, 3, 15, 10, 0, 0),
            EndsAt = new DateTime(2027, 3, 15, 11, 0, 0),
            Capacity = 10,
            Location = "Training Field A"
        },
        new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = new DateTime(2027, 1, 15, 10, 0, 0),
            EndsAt = new DateTime(2027, 1, 15, 11, 0, 0),
            Capacity = 10,
            Location = "Training Field B"
        },
        new DogCenterAdvanced.Models.Entities.Schedule
        {
            ServiceId = service.Id,
            StartsAt = new DateTime(2027, 2, 15, 10, 0, 0),
            EndsAt = new DateTime(2027, 2, 15, 11, 0, 0),
            Capacity = 10,
            Location = "Training Field C"
        }
    };

        context.Schedules.AddRange(schedules);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var result = (await scheduleService.GetSchedulesAsync("All")).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal(new DateTime(2027, 1, 15, 10, 0, 0), result[0].StartsAt);
        Assert.Equal(new DateTime(2027, 2, 15, 10, 0, 0), result[1].StartsAt);
        Assert.Equal(new DateTime(2027, 3, 15, 10, 0, 0), result[2].StartsAt);
    }



    [Fact]
    public async Task CreateScheduleAsync_WithUnconfiguredService_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var service = new DogCenterAdvanced.Models.Entities.Service
        {
            ServiceName = "Dog Grooming",
            ServiceType = "Salon",
            Price = 40.00m,
            DurationMinutes = null,
            Capacity = 1,
            Description = "Basic grooming for dogs."
        };

        context.Services.Add(service);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var model = new ScheduleCreateViewModel
        {
            ServiceId = service.Id,
            StartsAt = new DateTime(2027, 3, 15, 10, 0, 0),
            DurationMinutes = 60,
            Capacity = 1,
            Location = "Grooming Salon"
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => scheduleService.CreateScheduleAsync(model));

        Assert.Empty(context.Schedules);
    }


    [Fact]
    public async Task EditScheduleAsync_WithCapacityBelowApprovedEnrollmentCount_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = DateTime.Today.AddYears(-4),
            MicrochipId = "123456789012345",
            RegistrationDate = DateTime.Today,
            Owner = owner
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = DateTime.Today.AddYears(-3),
            MicrochipId = "123456789012346",
            RegistrationDate = DateTime.Today,
            Owner = owner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100m,
            DurationMinutes = 60,
            Capacity = 5,
            Description = "Basic obedience training for dogs."
        };

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(10),
            EndsAt = DateTime.Now.AddDays(10).AddHours(1),
            Capacity = 5,
            Location = "Training Field"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = firstDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Approved
            },
            new DogSchedule
            {
                DogId = secondDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var model = new ScheduleEditViewModel
        {
            Id = schedule.Id,
            ServiceId = service.Id,
            StartsAt = schedule.StartsAt,
            DurationMinutes = 60,
            Capacity = 1,
            Location = schedule.Location
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => scheduleService.EditScheduleAsync(model));

        var savedSchedule = await context.Schedules.SingleAsync();

        Assert.Equal(5, savedSchedule.Capacity);

        var enrollments = await context.DogSchedules.ToListAsync();

        Assert.Equal(2, enrollments.Count);
        Assert.All(enrollments, e => Assert.Equal(EnrollmentStatus.Approved, e.Status));
    }


    [Fact]
    public async Task GetSchedulesAsync_WithDefaultFilter_ReturnsOnlyCurrentSessions()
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
            Description = "Group obedience training for dogs."
        };

        var pastSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(-7),
            EndsAt = DateTime.Now.AddDays(-7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        var currentSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(7),
            EndsAt = DateTime.Now.AddDays(7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var result = await scheduleService.GetSchedulesAsync();

        var matchingSchedule = Assert.Single(result);

        Assert.Equal(currentSchedule.Id, matchingSchedule.Id);
    }


    [Fact]
    public async Task GetSchedulesAsync_WithPastFilter_ReturnsOnlyPastSessions()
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
            Description = "Group obedience training for dogs."
        };

        var pastSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(-7),
            EndsAt = DateTime.Now.AddDays(-7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        var currentSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(7),
            EndsAt = DateTime.Now.AddDays(7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var result = await scheduleService.GetSchedulesAsync("Past");

        var matchingSchedule = Assert.Single(result);

        Assert.Equal(pastSchedule.Id, matchingSchedule.Id);
    }


    [Fact]
    public async Task GetSchedulesAsync_WithAllFilter_ReturnsAllSessions()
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
            Description = "Group obedience training for dogs."
        };

        var pastSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(-7),
            EndsAt = DateTime.Now.AddDays(-7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        var currentSchedule = new Schedule
        {
            Service = service,
            StartsAt = DateTime.Now.AddDays(7),
            EndsAt = DateTime.Now.AddDays(7).AddHours(1),
            Capacity = 10,
            Location = "Training Field"
        };

        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        var scheduleService = new ScheduleService(context);

        var result = (await scheduleService.GetSchedulesAsync("All")).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(pastSchedule.Id, result[0].Id);
        Assert.Equal(currentSchedule.Id, result[1].Id);
    }
}