using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class MedicalRecordServiceTests
{
    [Fact]
    public async Task CreateMedicalRecordAsync_WithValidData_SavesMedicalRecord()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Sophie",
            LastName = "Becker",
            PhoneNumber = "+4917654321098",
            Email = "sophie.becker@example.com"
        };

        var dog = new Dog
        {
            Name = "Kira",
            Breed = "Husky",
            Birthday = new DateTime(2022, 4, 15),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 5, 10),
            Owner = owner
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordCreateViewModel
        {
            DogId = dog.Id,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Brand = "Rabisin",
            NextDueDate = new DateTime(2028, 6, 15),
            Notes = "Vaccination completed successfully"
        };

        int recordId = await medicalRecordService.CreateMedicalRecordAsync(model);

        var savedRecord = await context.MedicalRecords.SingleAsync();

        Assert.Equal(savedRecord.Id, recordId);
        Assert.Equal(dog.Id, savedRecord.DogId);
        Assert.Equal("Vaccination", savedRecord.RecordType);
        Assert.Equal("Rabies Vaccination", savedRecord.Name);
        Assert.Equal("Rabisin", savedRecord.Brand);
        Assert.Equal(new DateTime(2028, 6, 15), savedRecord.NextDueDate);
        Assert.Equal(DateTime.Today, savedRecord.Date);
    }



    [Fact]
    public async Task EditMedicalRecordAsync_WithValidData_UpdatesMedicalRecord()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com"
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
            Birthday = new DateTime(2021, 6, 12),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 3, 10),
            Owner = owner
        };

        var record = new MedicalRecord
        {
            Dog = dog,
            RecordType = "Treatment",
            Name = "Ear Infection",
            Date = new DateTime(2026, 5, 10),
            Brand = "Original Medication",
            Notes = "Initial treatment"
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = dog.Id,
            RecordType = "Treatment",
            Name = "Ear Infection Follow-up",
            Brand = "Updated Medication",
            Notes = "Treatment completed"
        };

        await medicalRecordService.EditMedicalRecordAsync(model);

        var updatedRecord = await context.MedicalRecords.SingleAsync();

        Assert.Equal(record.Id, updatedRecord.Id);
        Assert.Equal(dog.Id, updatedRecord.DogId);
        Assert.Equal("Ear Infection Follow-up", updatedRecord.Name);
        Assert.Equal("Updated Medication", updatedRecord.Brand);
        Assert.Equal("Treatment completed", updatedRecord.Notes);
        Assert.Equal(new DateTime(2026, 5, 10), updatedRecord.Date);
    }



    [Fact]
    public async Task GetMedicalRecordDetailsByIdAsync_WithExistingRecord_ReturnsMedicalRecordDetails()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Stefan",
            LastName = "Wagner",
            PhoneNumber = "+4917654321098",
            Email = "stefan.wagner@example.com"
        };

        var dog = new Dog
        {
            Name = "Nala",
            Breed = "Labrador",
            Birthday = new DateTime(2022, 7, 18),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 4, 12),
            Owner = owner
        };

        var record = new MedicalRecord
        {
            Dog = dog,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 8, 15),
            Brand = "Rabisin",
            NextDueDate = new DateTime(2029, 8, 15),
            Notes = "No adverse reactions"
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var result = await medicalRecordService.GetMedicalRecordDetailsByIdAsync(record.Id);

        Assert.Equal(record.Id, result.Id);
        Assert.Equal(dog.Id, result.DogId);
        Assert.Equal("Nala", result.DogName);
        Assert.Equal("Vaccination", result.RecordType);
        Assert.Equal("Rabies Vaccination", result.Name);
        Assert.Equal(new DateTime(2026, 8, 15), result.Date);
        Assert.Equal("Rabisin", result.Brand);
        Assert.Equal(new DateTime(2029, 8, 15), result.NextDueDate);
        Assert.Equal("No adverse reactions", result.Notes);
    }



    [Fact]
    public async Task DeleteMedicalRecordAsync_WithExistingRecord_RemovesRecord()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Martin",
            LastName = "Schulz",
            PhoneNumber = "+4917654321098",
            Email = "martin.schulz@example.com"
        };

        var dog = new Dog
        {
            Name = "Oscar",
            Breed = "Beagle",
            Birthday = new DateTime(2022, 3, 10),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 6, 12),
            Owner = owner
        };

        var record = new MedicalRecord
        {
            Dog = dog,
            RecordType = "Treatment",
            Name = "Paw Injury",
            Date = new DateTime(2026, 6, 15),
            Notes = "Minor injury treated successfully"
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var returnedDogId = await medicalRecordService.DeleteMedicalRecordAsync(record.Id);

        var deletedRecord = await context.MedicalRecords.FindAsync(record.Id);

        Assert.Null(deletedRecord);
        Assert.Equal(dog.Id, returnedDogId);
    }



    [Fact]
    public async Task GetMedicalRecordsByDogIdAsync_WithExistingRecords_ReturnsDogMedicalHistory()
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

        var kira = new Dog
        {
            Name = "Kira",
            Breed = "Husky",
            Birthday = new DateTime(2022, 4, 15),
            MicrochipId = "276098100123456",
            RegistrationDate = new DateTime(2025, 5, 10),
            Owner = owner
        };

        var bruno = new Dog
        {
            Name = "Bruno",
            Breed = "Labrador",
            Birthday = new DateTime(2021, 6, 12),
            MicrochipId = "276098100987654",
            RegistrationDate = new DateTime(2025, 4, 10),
            Owner = owner
        };

        var olderRecord = new MedicalRecord
        {
            Dog = kira,
            RecordType = "Treatment",
            Name = "Deworming",
            Date = new DateTime(2026, 2, 10)
        };

        var newerRecord = new MedicalRecord
        {
            Dog = kira,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination",
            Date = new DateTime(2026, 6, 15)
        };

        var otherDogRecord = new MedicalRecord
        {
            Dog = bruno,
            RecordType = "Treatment",
            Name = "Paw Injury",
            Date = new DateTime(2026, 8, 20)
        };

        context.MedicalRecords.AddRange(
            olderRecord, newerRecord, otherDogRecord);

        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var result = (await medicalRecordService
            .GetMedicalRecordsByDogIdAsync(kira.Id)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(newerRecord.Id, result[0].Id);
        Assert.Equal(olderRecord.Id, result[1].Id);
    }


    [Fact]
    public async Task EditMedicalRecordAsync_WithArchiveStatusTrue_ArchivesMedicalRecord()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com"
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
            MicrochipId = "276098100123456",
            Owner = owner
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

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = dog.Id,
            RecordType = record.RecordType,
            Name = record.Name,
            IsArchived = true
        };

        await medicalRecordService.EditMedicalRecordAsync(model);

        var updatedRecord = await context.MedicalRecords.SingleAsync();

        Assert.True(updatedRecord.IsArchived);
        Assert.Equal(record.Id, updatedRecord.Id);
    }



    [Fact]
    public async Task EditMedicalRecordAsync_WithArchiveStatusFalse_RestoresMedicalRecord()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com"
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
            MicrochipId = "276098100123456",
            Owner = owner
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

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = dog.Id,
            RecordType = record.RecordType,
            Name = record.Name,
            IsArchived = false
        };

        await medicalRecordService.EditMedicalRecordAsync(model);

        var updatedRecord = await context.MedicalRecords.SingleAsync();

        Assert.False(updatedRecord.IsArchived);
        Assert.Equal(record.Id, updatedRecord.Id);
    }



    [Fact]
    public async Task EditMedicalRecordAsync_WithArchivedDog_PreventsRestoration()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com"
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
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

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = dog.Id,
            RecordType = record.RecordType,
            Name = record.Name,
            IsArchived = false
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => medicalRecordService.EditMedicalRecordAsync(model));

        var savedRecord = await context.MedicalRecords.SingleAsync();

        Assert.True(savedRecord.IsArchived);
    }


    [Fact]
    public async Task EditMedicalRecordAsync_WithArchivedOwner_PreventsRestoration()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com",
            IsArchived = true
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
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
            IsArchived = true
        };

        context.MedicalRecords.Add(record);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = dog.Id,
            RecordType = record.RecordType,
            Name = record.Name,
            IsArchived = false
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => medicalRecordService.EditMedicalRecordAsync(model));

        var savedRecord = await context.MedicalRecords.SingleAsync();

        Assert.True(savedRecord.IsArchived);
    }


    [Fact]
    public async Task CreateMedicalRecordAsync_WithArchivedDog_ThrowsArgumentException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Julia",
            LastName = "Hoffmann",
            PhoneNumber = "+4917654321098",
            Email = "julia.hoffmann@example.com"
        };

        var dog = new Dog
        {
            Name = "Loki",
            Breed = "Border Collie",
            MicrochipId = "276098100123456",
            Owner = owner,
            IsArchived = true
        };

        context.Dogs.Add(dog);
        await context.SaveChangesAsync();

        var medicalRecordService = new MedicalRecordService(context);

        var model = new MedicalRecordCreateViewModel
        {
            DogId = dog.Id,
            RecordType = "Vaccination",
            Name = "Rabies Vaccination"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => medicalRecordService.CreateMedicalRecordAsync(model));

        Assert.Empty(await context.MedicalRecords.ToListAsync());
    }
}