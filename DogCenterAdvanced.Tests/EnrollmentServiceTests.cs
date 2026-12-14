using DogCenterAdvanced.Areas.Admin.ViewModels;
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
    public async Task CreateEnrollmentAsync_WithOwnDog_SavesPendingEnrollment()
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
            Email = "laura@example.com",
            IdentityUserId = "user-123"
        };

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = owner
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

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id
        };

        await enrollmentService.CreateEnrollmentAsync(
            model, "user-123", false);

        var savedEnrollment = await context.DogSchedules.SingleAsync();

        Assert.Equal(dog.Id, savedEnrollment.DogId);
        Assert.Equal(schedule.Id, savedEnrollment.ScheduleId);
        Assert.Equal(EnrollmentStatus.Pending, savedEnrollment.Status);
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




    [Fact]
    public async Task CreateEnrollmentAsync_WithExistingEnrollment_ThrowsInvalidOperationException()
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
            Email = "laura@example.com",
            IdentityUserId = "user-123"
        };

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = owner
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
            Status = EnrollmentStatus.Pending
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.CreateEnrollmentAsync(
                model, "user-123", false));

        Assert.Equal(1, await context.DogSchedules.CountAsync());
    }


    [Fact]
    public async Task CreateEnrollmentAsync_WithDogOwnedByDifferentUser_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => enrollmentService.CreateEnrollmentAsync(model, "user-2", false));

        Assert.Empty(context.DogSchedules);
    }


    [Fact]
    public async Task CreateEnrollmentAsync_WithPastSession_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(-1);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.CreateEnrollmentAsync(model, "user-1", false));

        Assert.Empty(context.DogSchedules);
    }


    [Fact]
    public async Task CreateEnrollmentAsync_WhenSessionIsFull_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var secondOwner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "987654321",
            Email = "thomas@example.com",
            IdentityUserId = "user-2"
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = secondOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 1,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 1,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Approved
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentCreateViewModel
        {
            DogId = secondDog.Id,
            ScheduleId = schedule.Id
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.CreateEnrollmentAsync(model, "admin-user", true));

        Assert.Equal(1, await context.DogSchedules.CountAsync());
    }


    [Fact]
    public async Task UpdateEnrollmentsAsync_WhenCapacityExceeded_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var secondOwner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "987654321",
            Email = "thomas@example.com",
            IdentityUserId = "user-2"
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = secondOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 1,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 1,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = firstDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Pending
            },
            new DogSchedule
            {
                DogId = secondDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Pending
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentManagementViewModel
        {
            ScheduleId = schedule.Id,
            Enrollments = new List<EnrollmentListItemViewModel>
            {
                new EnrollmentListItemViewModel
                {
                    DogId = firstDog.Id,
                    Status = EnrollmentStatus.Approved
                },
                new EnrollmentListItemViewModel
                {
                    DogId = secondDog.Id,
                    Status = EnrollmentStatus.Approved
                }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.UpdateEnrollmentsAsync(model));

        var savedEnrollments = await context.DogSchedules.ToListAsync();

        Assert.All(savedEnrollments,
            enrollment => Assert.Equal(EnrollmentStatus.Pending, enrollment.Status));
    }


    [Fact]
    public async Task UpdateEnrollmentsAsync_WithPendingAttendance_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var model = new EnrollmentManagementViewModel
        {
            ScheduleId = schedule.Id,
            Enrollments = new List<EnrollmentListItemViewModel>
            {
                new EnrollmentListItemViewModel
                {
                    DogId = firstDog.Id,
                    Status = EnrollmentStatus.Pending,
                    HasAttended = true
                }
            }
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.UpdateEnrollmentsAsync(model));

        var savedEnrollment = await context.DogSchedules.SingleAsync();

        Assert.False(savedEnrollment.HasAttended);
    }


    [Fact]
    public async Task GetScheduleEnrollmentsAsync_WithNonAdminUser_ReturnsOnlyApprovedDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var secondOwner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "987654321",
            Email = "thomas@example.com",
            IdentityUserId = "user-2"
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = secondOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = firstDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Pending
            },
            new DogSchedule
            {
                DogId = secondDog.Id,
                ScheduleId = schedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetScheduleEnrollmentsAsync(
            schedule.Id, false);

        var enrolledDog = Assert.Single(result);

        Assert.Equal(secondDog.Id, enrolledDog.DogId);
    }


    [Fact]
    public async Task CancelEnrollmentAsync_WithDogOwnedByDifferentUser_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        await Assert.ThrowsAsync<ArgumentException>(
            () => enrollmentService.CancelEnrollmentAsync(
                firstDog.Id, schedule.Id, "user-2", false));

        Assert.Equal(1, await context.DogSchedules.CountAsync());
    }


    [Fact]
    public async Task CancelEnrollmentAsync_WithPastSession_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(-1);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => enrollmentService.CancelEnrollmentAsync(
                firstDog.Id, schedule.Id, "user-1", false));

        Assert.Equal(1, await context.DogSchedules.CountAsync());
    }


    [Fact]
    public async Task CancelEnrollmentAsync_WithOwnDog_RemovesEnrollment()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.Add(firstDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        context.DogSchedules.Add(new DogSchedule
        {
            DogId = firstDog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        await enrollmentService.CancelEnrollmentAsync(
            firstDog.Id, schedule.Id, "user-1", false);

        Assert.Empty(context.DogSchedules);
    }


    [Fact]
    public async Task GetDogEnrollmentsAsync_WithExistingEnrollments_ReturnsDogEnrollmentHistory()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstOwner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-1"
        };

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = firstOwner
        };

        var secondOwner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "987654321",
            Email = "thomas@example.com",
            IdentityUserId = "user-2"
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = secondOwner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 100.00m,
            DurationMinutes = 60,
            Capacity = 2,
            Description = "Group obedience training for dogs."
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = service,
            StartsAt = startTime,
            EndsAt = startTime.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var laterStart = schedule.StartsAt.AddDays(7);

        var laterSchedule = new Schedule
        {
            ServiceId = schedule.ServiceId,
            StartsAt = laterStart,
            EndsAt = laterStart.AddMinutes(60),
            Capacity = 2,
            Location = "Training Field B"
        };

        context.Schedules.Add(laterSchedule);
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
                DogId = firstDog.Id,
                ScheduleId = laterSchedule.Id,
                Status = EnrollmentStatus.Pending
            },
            new DogSchedule
            {
                DogId = secondDog.Id,
                ScheduleId = laterSchedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetDogEnrollmentsAsync(firstDog.Id, "All");

        Assert.Equal(2, result.Count);
        Assert.Equal(schedule.Id, result[0].ScheduleId);
        Assert.Equal(laterSchedule.Id, result[1].ScheduleId);
    }



    [Fact]
    public async Task GetEnrollmentCreateViewModelAsync_WithCustomer_ReturnsOnlyOwnDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var ownDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com",
                IdentityUserId = "user-1"
            }
        };

        var otherDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Thomas",
                LastName = "Weber",
                PhoneNumber = "987654321",
                Email = "thomas@example.com",
                IdentityUserId = "user-2"
            }
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = new Service
            {
                ServiceName = "Obedience Training",
                ServiceType = "School",
                Price = 100m,
                Description = "Group training."
            },
            StartsAt = startTime,
            EndsAt = startTime.AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(ownDog, otherDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetEnrollmentCreateViewModelAsync(
            schedule.Id, "user-1", false);

        var availableDog = Assert.Single(result.AvailableDogs);

        Assert.Equal(ownDog.Id.ToString(), availableDog.Value);
    }



    [Fact]
    public async Task CancelEnrollmentAsync_WithRecordedAttendance_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com",
                IdentityUserId = "user-1"
            }
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = new Service
            {
                ServiceName = "Obedience Training",
                ServiceType = "School",
                Price = 100m,
                Description = "Group training."
            },
            StartsAt = startTime,
            EndsAt = startTime.AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.DogSchedules.Add(new DogSchedule
        {
            Dog = dog,
            Schedule = schedule,
            Status = EnrollmentStatus.Approved,
            HasAttended = true
        });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        await Assert.ThrowsAsync<InvalidOperationException>(() => enrollmentService.CancelEnrollmentAsync(dog.Id, schedule.Id, "user-1", false));

        Assert.Single(context.DogSchedules);
    }



    [Fact]
    public async Task GetEnrollmentManagementViewModelAsync_WithExistingEnrollments_ReturnsEnrollmentInformation()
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
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = owner
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = owner
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = new Service
            {
                ServiceName = "Obedience Training",
                ServiceType = "School",
                Price = 100m,
                Description = "Group training."
            },
            StartsAt = startTime,
            EndsAt = startTime.AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                Dog = firstDog,
                Schedule = schedule,
                Status = EnrollmentStatus.Pending,
                HasAttended = false
            },
            new DogSchedule
            {
                Dog = secondDog,
                Schedule = schedule,
                Status = EnrollmentStatus.Approved,
                HasAttended = true
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetEnrollmentManagementViewModelAsync(schedule.Id);

        Assert.Equal("Obedience Training", result.ServiceName);
        Assert.Equal(2, result.Enrollments.Count);

        Assert.Equal("Bella", result.Enrollments[0].DogName);
        Assert.Equal(EnrollmentStatus.Approved, result.Enrollments[0].Status);
        Assert.True(result.Enrollments[0].HasAttended);

        Assert.Equal("Rocky", result.Enrollments[1].DogName);
        Assert.Equal("Laura Schneider", result.Enrollments[1].OwnerName);
        Assert.Equal(EnrollmentStatus.Pending, result.Enrollments[1].Status);
        Assert.False(result.Enrollments[1].HasAttended);
    }



    [Fact]
    public async Task GetEnrollmentCreateViewModelAsync_WithAdmin_ReturnsAllDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var firstDog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com",
                IdentityUserId = "user-1"
            }
        };

        var secondDog = new Dog
        {
            Name = "Bella",
            Breed = "Labrador",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "276098100987654",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Thomas",
                LastName = "Weber",
                PhoneNumber = "987654321",
                Email = "thomas@example.com",
                IdentityUserId = "user-2"
            }
        };

        var startTime = DateTime.Now.AddDays(30);

        var schedule = new Schedule
        {
            Service = new Service
            {
                ServiceName = "Obedience Training",
                ServiceType = "School",
                Price = 100m,
                Description = "Group training."
            },
            StartsAt = startTime,
            EndsAt = startTime.AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Dogs.AddRange(firstDog, secondDog);
        context.Schedules.Add(schedule);
        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetEnrollmentCreateViewModelAsync(
            schedule.Id, "admin-user", true);

        Assert.Equal(2, result.AvailableDogs.Count());

        Assert.Contains(result.AvailableDogs,
            dog => dog.Value == firstDog.Id.ToString());

        Assert.Contains(result.AvailableDogs,
            dog => dog.Value == secondDog.Id.ToString());
    }


    [Fact]
    public async Task GetDogEnrollmentsAsync_WithDefaultFilter_ReturnsOnlyCurrentEnrollments()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com"
            }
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

        context.Dogs.Add(dog);
        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = pastSchedule.Id,
                Status = EnrollmentStatus.Approved
            },
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = currentSchedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetDogEnrollmentsAsync(dog.Id);

        var matchingEnrollment = Assert.Single(result);

        Assert.Equal(currentSchedule.Id, matchingEnrollment.ScheduleId);
    }


    [Fact]
    public async Task GetDogEnrollmentsAsync_WithPastFilter_ReturnsOnlyPastEnrollments()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com"
            }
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

        context.Dogs.Add(dog);
        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = pastSchedule.Id,
                Status = EnrollmentStatus.Approved
            },
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = currentSchedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetDogEnrollmentsAsync(dog.Id, "Past");

        var matchingEnrollment = Assert.Single(result);

        Assert.Equal(pastSchedule.Id, matchingEnrollment.ScheduleId);
    }


    [Fact]
    public async Task GetDogEnrollmentsAsync_WithAllFilter_ReturnsAllEnrollments()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var dog = new Dog
        {
            Name = "Rocky",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = DateTime.Today,
            Owner = new Owner
            {
                FirstName = "Laura",
                LastName = "Schneider",
                PhoneNumber = "123456789",
                Email = "laura@example.com"
            }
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

        context.Dogs.Add(dog);
        context.Schedules.AddRange(pastSchedule, currentSchedule);
        await context.SaveChangesAsync();

        context.DogSchedules.AddRange(
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = pastSchedule.Id,
                Status = EnrollmentStatus.Approved
            },
            new DogSchedule
            {
                DogId = dog.Id,
                ScheduleId = currentSchedule.Id,
                Status = EnrollmentStatus.Approved
            });

        await context.SaveChangesAsync();

        var enrollmentService = new EnrollmentService(context);

        var result = await enrollmentService.GetDogEnrollmentsAsync(dog.Id, "All");

        Assert.Equal(2, result.Count);
        Assert.Equal(pastSchedule.Id, result[0].ScheduleId);
        Assert.Equal(currentSchedule.Id, result[1].ScheduleId);
    }
}
