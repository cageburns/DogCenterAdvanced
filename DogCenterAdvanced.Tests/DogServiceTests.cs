using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Services;
using Microsoft.EntityFrameworkCore;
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

        await dogService.CreateDogAsync(model);

        var savedDog = await context.Dogs.SingleAsync();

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


}
