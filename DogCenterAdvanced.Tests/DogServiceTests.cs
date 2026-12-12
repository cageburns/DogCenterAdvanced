using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class DogServiceTests
{
    [Fact]
    public async Task CreateDogAsync_WithValidData_SavesDog()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "+4917654321098",
            Email = "thomas.mueller@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogCreateViewModel
        {
            Name = "Bruno",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 6, 15),
            MicrochipId = "276098100123456",
            OwnerId = owner.Id,
            IsVip = false,
            Notes = "Friendly and energetic"
        };

        int dogId = await dogService.CreateDogAsync(model);

        var savedDog = await context.Dogs.SingleAsync();

        Assert.Equal(savedDog.Id, dogId);
        Assert.Equal("Bruno", savedDog.Name);
        Assert.Equal("German Shepherd", savedDog.Breed);
        Assert.Equal(owner.Id, savedDog.OwnerId);
        Assert.Equal(model.Birthday, savedDog.Birthday);
        Assert.Equal(model.MicrochipId, savedDog.MicrochipId);
        Assert.Equal(DateTime.Today, savedDog.RegistrationDate);
    }




    [Fact]
    public async Task EditDogAsync_WithValidData_UpdatesDog()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "+4917654321098",
            Email = "laura.schneider@example.com"
        };

        var dog = new Dog
        {
            Name = "Rex",
            Breed = "German Shepherd",
            Birthday = new DateTime(2021, 4, 12),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 2, 10),
            Owner = owner
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = "Rex",
            Breed = "Belgian Malinois",
            Birthday = new DateTime(2021, 4, 12),
            MicrochipId = "276098100123456",
            OwnerId = owner.Id,
            IsVip = true,
            Notes = "Advanced obedience training"
        };

        await dogService.EditDogAsync(model);

        var updatedDog = await context.Dogs.SingleAsync();

        Assert.Equal(dog.Id, updatedDog.Id);
        Assert.Equal("Belgian Malinois", updatedDog.Breed);
        Assert.True(updatedDog.IsVip);
        Assert.Equal("Advanced obedience training", updatedDog.Notes);
        Assert.Equal(owner.Id, updatedDog.OwnerId);
    }




    [Fact]
    public async Task GetDogDetailsByIdAsync_WithExistingDog_ReturnsDogDetails()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Daniel",
            LastName = "Fischer",
            PhoneNumber = "+4917654321098",
            Email = "daniel.fischer@example.com"
        };

        var dog = new Dog
        {
            Name = "Shadow",
            Breed = "Doberman",
            Birthday = new DateTime(2022, 9, 18),
            MicrochipId = "276098100987654",
            RegistrationDate = new DateTime(2025, 5, 12),
            IsVip = true,
            Notes = "Friendly but protective",
            Owner = owner
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var result = await dogService.GetDogDetailsByIdAsync(dog.Id);

        Assert.Equal("Shadow", result.Name);
        Assert.Equal("Doberman", result.Breed);
        Assert.Equal(dog.Birthday, result.Birthday);
        Assert.Equal(dog.MicrochipId, result.MicrochipId);
        Assert.Equal("Daniel Fischer", result.OwnerName);
        Assert.Equal(owner.Id, result.OwnerId);
        Assert.True(result.IsVip);
        Assert.Equal("Friendly but protective", result.Notes);
    }



    [Fact]
    public async Task DeleteDogAsync_WithExistingDog_RemovesDog()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Michael",
            LastName = "Braun",
            PhoneNumber = "+4917654321098",
            Email = "michael.braun@example.com"
        };

        var dog = new Dog
        {
            Name = "Buddy",
            Breed = "Golden Retriever",
            Birthday = new DateTime(2021, 7, 15),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 3, 10),
            Owner = owner
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        await dogService.DeleteDogAsync(dog.Id);

        var deletedDog = await context.Dogs.FindAsync(dog.Id);

        Assert.Null(deletedDog);
    }



    [Fact]
    public async Task IsDogOwnedByUserAsync_WithDifferentUser_ReturnsFalse()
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

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var result = await dogService.IsDogOwnedByUserAsync(
            dog.Id, "user-456");

        Assert.False(result);
    }




    [Fact]
    public async Task GetAllDogsAsync_WithSearchQuery_ReturnsMatchingDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Thomas",
            LastName = "Müller",
            PhoneNumber = "123456789",
            Email = "thomas@example.com"
        };

        var dogs = new List<Dog>
        {
            new Dog
            {
                Name = "Luna",
                Breed = "Border Collie",
                Birthday = new DateTime(2022, 4, 20),
                MicrochipId = "276098100123456",
                RegistrationDate = DateTime.Today,
                Owner = owner
            },
            new Dog
            {
                Name = "Rocky",
                Breed = "German Shepherd",
                Birthday = new DateTime(2021, 8, 12),
                MicrochipId = "276098100987654",
                RegistrationDate = DateTime.Today,
                Owner = owner
            }
        };

        context.Dogs.AddRange(dogs);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var result = await dogService.GetAllDogsAsync("Luna", 1, 10);

        var matchingDog = Assert.Single(result);

        Assert.Equal("Luna", matchingDog.Name);
        Assert.Equal("Border Collie", matchingDog.Breed);
        Assert.Equal("Thomas Müller", matchingDog.OwnerName);
    }


    [Fact]
    public async Task EditDogAsync_WithArchiveStatusTrue_ArchivesDogAndMedicalRecords()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "+4917654321098",
            Email = "laura.schneider@example.com"
        };

        var dog = new Dog
        {
            Name = "Rex",
            Breed = "German Shepherd",
            Birthday = new DateTime(2021, 4, 12),
            MicrochipId = "276098100123456",
            Owner = owner,
            IsArchived = false
        };

        var record = new MedicalRecord
        {
            Dog = dog,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 5, 10),
            IsArchived = false
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = true
        };

        await dogService.EditDogAsync(model);

        var updatedDog = await context.Dogs.SingleAsync();
        var updatedRecord = await context.MedicalRecords.SingleAsync();

        Assert.True(updatedDog.IsArchived);
        Assert.True(updatedRecord.IsArchived);
    }


    [Fact]
    public async Task EditDogAsync_WithArchiveStatusFalse_RestoresDogAndMedicalRecords()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "+4917654321098",
            Email = "laura.schneider@example.com"
        };

        var dog = new Dog
        {
            Name = "Rex",
            Breed = "German Shepherd",
            Birthday = new DateTime(2021, 4, 12),
            MicrochipId = "276098100123456",
            Owner = owner,
            IsArchived = true
        };

        var record = new MedicalRecord
        {
            Dog = dog,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 5, 10),
            IsArchived = true
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = false
        };

        await dogService.EditDogAsync(model);

        var updatedDog = await context.Dogs.SingleAsync();
        var updatedRecord = await context.MedicalRecords.SingleAsync();

        Assert.False(updatedDog.IsArchived);
        Assert.False(updatedRecord.IsArchived);
    }


    [Fact]
    public async Task EditDogAsync_WithUpcomingApprovedEnrollment_PreventsArchiving()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Dimitar",
            LastName = "Petrov",
            PhoneNumber = "+359888123456",
            Email = "dimitar.petrov@example.com"
        };

        var dog = new Dog
        {
            Name = "Balkan",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 12),
            MicrochipId = "100098100123456",
            Owner = owner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = DateTime.Now.AddDays(7);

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

        var enrollment = new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Approved
        };

        context.DogSchedules.Add(enrollment);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = true
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => dogService.EditDogAsync(model));

        var savedDog = await context.Dogs.SingleAsync();

        Assert.False(savedDog.IsArchived);
    }


    [Fact]
    public async Task EditDogAsync_WithUpcomingPendingEnrollment_PreventsArchiving()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Elena",
            LastName = "Dimitrova",
            PhoneNumber = "+359888123456",
            Email = "elena.dimitrova@example.com"
        };

        var dog = new Dog
        {
            Name = "Balkan",
            Breed = "German Shepherd",
            Birthday = new DateTime(2022, 4, 12),
            MicrochipId = "100098100123456",
            Owner = owner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = DateTime.Now.AddDays(7);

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

        var enrollment = new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = schedule.Id,
            Status = EnrollmentStatus.Pending
        };

        context.DogSchedules.Add(enrollment);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = true
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => dogService.EditDogAsync(model));

        var savedDog = await context.Dogs.SingleAsync();

        Assert.False(savedDog.IsArchived);
    }


    [Fact]
    public async Task EditDogAsync_WithArchivedOwner_PreventsRestoration()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Georgi",
            LastName = "Ivanov",
            PhoneNumber = "+359887654321",
            Email = "georgi.ivanov@example.com",
            IsArchived = true
        };

        var dog = new Dog
        {
            Name = "Raya",
            Breed = "Labrador",
            Birthday = new DateTime(2022, 6, 15),
            MicrochipId = "100098100123456",
            Owner = owner,
            IsArchived = true
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = false
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => dogService.EditDogAsync(model));

        var savedDog = await context.Dogs.SingleAsync();

        Assert.True(savedDog.IsArchived);
    }


    [Fact]
    public async Task CreateDogAsync_WithArchivedOwner_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Maria",
            LastName = "Stoyanova",
            PhoneNumber = "+359889123456",
            Email = "maria.stoyanova@example.com",
            IsArchived = true
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogCreateViewModel
        {
            Name = "Maya",
            Breed = "Golden Retriever",
            Birthday = new DateTime(2023, 5, 15),
            MicrochipId = "100098100123456",
            OwnerId = owner.Id
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => dogService.CreateDogAsync(model));

        Assert.Empty(await context.Dogs.ToListAsync());
    }


    [Fact]
    public async Task CreateEnrollmentAsync_WithArchivedDog_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Nikolay",
            LastName = "Todorov",
            PhoneNumber = "+359888123456",
            Email = "nikolay.todorov@example.com"
        };

        var dog = new Dog
        {
            Name = "Max",
            Breed = "German Shepherd",
            MicrochipId = "100098100123456",
            Owner = owner,
            IsArchived = true
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var startTime = DateTime.Now.AddDays(7);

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

        await Assert.ThrowsAsync<ArgumentException>(() => enrollmentService.CreateEnrollmentAsync(model, "admin-user", true));

        Assert.Empty(await context.DogSchedules.ToListAsync());
    }


    [Fact]
    public async Task EditDogAsync_WithPastAndRejectedEnrollments_AllowsArchiving()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Viktoria",
            LastName = "Koleva",
            PhoneNumber = "+359888123456",
            Email = "viktoria.koleva@example.com"
        };

        var dog = new Dog
        {
            Name = "Boris",
            Breed = "German Shepherd",
            MicrochipId = "100098100123456",
            Owner = owner
        };

        var service = new Service
        {
            ServiceName = "Obedience Training",
            ServiceType = "School",
            Price = 50.00m,
            DurationMinutes = 60,
            Capacity = 10,
            Description = "Group obedience training for dogs."
        };

        context.Dogs.Add(dog);
        context.Services.Add(service);
        await context.SaveChangesAsync();

        var pastSchedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = DateTime.Now.AddDays(-7),
            EndsAt = DateTime.Now.AddDays(-7).AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        var upcomingSchedule = new Schedule
        {
            ServiceId = service.Id,
            StartsAt = DateTime.Now.AddDays(7),
            EndsAt = DateTime.Now.AddDays(7).AddHours(1),
            Capacity = 10,
            Location = "Training Field A"
        };

        context.Schedules.AddRange(pastSchedule, upcomingSchedule);
        await context.SaveChangesAsync();

        var pastEnrollment = new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = pastSchedule.Id,
            Status = EnrollmentStatus.Approved,
            HasAttended = true
        };

        var rejectedEnrollment = new DogSchedule
        {
            DogId = dog.Id,
            ScheduleId = upcomingSchedule.Id,
            Status = EnrollmentStatus.Rejected
        };

        context.DogSchedules.AddRange(pastEnrollment, rejectedEnrollment);
        await context.SaveChangesAsync();

        var dogService = new DogService(context);

        var model = new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            OwnerId = owner.Id,
            IsArchived = true
        };

        await dogService.EditDogAsync(model);

        var savedDog = await context.Dogs.SingleAsync();

        Assert.True(savedDog.IsArchived);
        Assert.Equal(2, await context.DogSchedules.CountAsync());
    }


    [Fact]
    public async Task EditOwnerAsync_WithArchiveStatusFalse_RestoresOwnerDogsAndMedicalRecords()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Michael",
            LastName = "Weber",
            PhoneNumber = "+4917654321098",
            Email = "michael.weber@example.com",
            IsArchived = true
        };

        var firstDog = new Dog
        {
            Name = "Thor",
            Breed = "German Shepherd",
            MicrochipId = "276098100123456",
            Owner = owner,
            IsArchived = true
        };

        var secondDog = new Dog
        {
            Name = "Freya",
            Breed = "Doberman",
            MicrochipId = "276098100654321",
            Owner = owner,
            IsArchived = true
        };

        var firstRecord = new MedicalRecord
        {
            Dog = firstDog,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 4, 12),
            IsArchived = true
        };

        var secondRecord = new MedicalRecord
        {
            Dog = secondDog,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 7, 18),
            IsArchived = true
        };

        context.MedicalRecords.AddRange(firstRecord, secondRecord);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(userStore.Object, null!, null!, null!, null!,null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerEditViewModel
        {
            Id = owner.Id,
            FirstName = owner.FirstName,
            LastName = owner.LastName,
            PhoneNumber = owner.PhoneNumber,
            Email = owner.Email,
            IsArchived = false
        };

        await ownerService.EditOwnerAsync(model);

        var updatedOwner = await context.Owners.SingleAsync();
        var updatedDogs = await context.Dogs.ToListAsync();
        var updatedRecords = await context.MedicalRecords.ToListAsync();

        Assert.False(updatedOwner.IsArchived);

        Assert.Equal(2, updatedDogs.Count);
        Assert.All(updatedDogs, dog => Assert.False(dog.IsArchived));

        Assert.Equal(2, updatedRecords.Count);
        Assert.All(updatedRecords, record => Assert.False(record.IsArchived));
    }
}