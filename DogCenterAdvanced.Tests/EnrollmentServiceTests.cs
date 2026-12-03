using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class EnrollmentServiceTests
{
    [Fact]
    public async Task CreateEnrollmentAsync_WithValidData_SavesEnrollment()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Anna",
            LastName = "Müller",
            PhoneNumber = "123456789",
            Email = "anna@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dog = new Dog
        {
            Name = "Luna",
            Breed = "German Shepherd",
            Birthday = new DateTime(2023, 5, 10),
            MicrochipId = "123456789012345",
            OwnerId = owner.Id,
            RegistrationDate = DateTime.Today
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = new DateTime(2027, 5, 10, 10, 0, 0);

        var schedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id
        };

        await enrollmentService.CreateEnrollmentAsync(
            model, "admin-user", true);

        var savedEnrollment = await context.DogSchedules.SingleAsync();

        Assert.Equal(dog.Id, savedEnrollment.DogId);
        Assert.Equal(schedule.Id, savedEnrollment.ScheduleId);
        Assert.Equal(EnrollmentStatus.Approved, savedEnrollment.Status);
        Assert.False(savedEnrollment.HasAttended);
    }



    [Fact]
    public async Task GetScheduleEnrollmentsAsync_WithExistingEnrollments_ReturnsEnrolledDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Sarah",
            LastName = "Weber",
            PhoneNumber = "123456789",
            Email = "sarah@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dog = new Dog
        {
            Name = "Bella",
            Breed = "German Shepherd",
            Birthday = new DateTime(2023, 5, 10),
            MicrochipId = "123456789012345",
            OwnerId = owner.Id,
            RegistrationDate = DateTime.Today
        };

        var service = new Service
        {
            ServiceName = "Puppy Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Training for young dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = new DateTime(2027, 5, 15, 10, 0, 0);

        var schedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Approved,
            HasAttended = false
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetScheduleEnrollmentsAsync(
            schedule.Id, true);

        var enrolledDog = Assert.Single(result);

        Assert.Equal(dog.Id, enrolledDog.DogId);
        Assert.Equal("Bella", enrolledDog.DogName);
        Assert.Equal("Sarah", enrolledDog.OwnerName);
        Assert.Equal(EnrollmentStatus.Approved, enrolledDog.Status);
        Assert.False(enrolledDog.HasAttended);
    }



    [Fact]
    public async Task UpdateEnrollmentsAsync_WithValidData_UpdatesEnrollment()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Markus",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "markus@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dog = new Dog
        {
            Name = "Rex",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 8, 15),
            MicrochipId = "345678901234567",
            OwnerId = owner.Id,
            RegistrationDate = DateTime.Today
        };

        var service = new Service
        {
            ServiceName = "Advanced Training",
            ServiceType = "School",
            Price = 150.00m,
            DurationMinutes = 90,
            Capacity = 10,
            Description = "Advanced obedience training."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = new DateTime(2027, 6, 15, 10, 0, 0);

        var schedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(90),
            Capacity = 10,
            Location = "Training Field B"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending,
            HasAttended = false
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new DogCenterAdvanced.Areas.Admin.ViewModels.EnrollmentManagementViewModel
        {
            ScheduleId = schedule.Id,
            Enrollments = new List<DogCenterAdvanced.Areas.Admin.ViewModels.EnrollmentListItemViewModel>
        {
            new DogCenterAdvanced.Areas.Admin.ViewModels.EnrollmentListItemViewModel
            {
                DogId = dog.Id,
                Status = EnrollmentStatus.Approved,
                HasAttended = true
            }
        }
        };

        await enrollmentService.UpdateEnrollmentsAsync(model);

        var updatedEnrollment = await context.DogSchedules.SingleAsync();

        Assert.Equal(dog.Id, updatedEnrollment.DogId);
        Assert.Equal(schedule.Id, updatedEnrollment.ScheduleId);
        Assert.Equal(EnrollmentStatus.Approved, updatedEnrollment.Status);
        Assert.True(updatedEnrollment.HasAttended);
    }



    [Fact]
    public async Task CancelEnrollmentAsync_WithExistingEnrollment_RemovesEnrollment()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Laura",
            LastName = "Fischer",
            PhoneNumber = "123456789",
            Email = "laura@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dog = new Dog
        {
            Name = "Buddy",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 4, 12),
            MicrochipId = "456789012345678",
            OwnerId = owner.Id,
            RegistrationDate = DateTime.Today
        };

        var service = new Service
        {
            ServiceName = "Group Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Approved,
            HasAttended = false
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        await enrollmentService.CancelEnrollmentAsync(
            dog.Id, schedule.Id, "admin-user", true);

        var deletedEnrollment = await context.DogSchedules
            .FirstOrDefaultAsync(ds =>
                ds.DogId == dog.Id && ds.ScheduleId == schedule.Id);

        Assert.Null(deletedEnrollment);
    }
}