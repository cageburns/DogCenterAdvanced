using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace DogCenterAdvanced.Tests;

public class OwnerServiceTests
{
    [Fact]
    public async Task CreateOwnerAsync_WithValidData_SavesOwner()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerCreateViewModel
        {
            FirstName = "Anna",
            LastName = "Smith",
            PhoneNumber = "+49123456789",
            Email = "anna@example.com"
        };

        await ownerService.CreateOwnerAsync(model);

        var savedOwner = await context.Owners.SingleAsync();

        Assert.Equal("Anna", savedOwner.FirstName);
        Assert.Equal("Smith", savedOwner.LastName);
        Assert.Equal("anna@example.com", savedOwner.Email);
        Assert.Equal("+49123456789", savedOwner.PhoneNumber);
    }



    [Fact]
    public async Task EditOwnerAsync_WithValidData_UpdatesOwner()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Anna",
            LastName = "Smith",
            PhoneNumber = "+49123456789",
            Email = "anna@example.com"
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerEditViewModel
        {
            Id = owner.Id,
            FirstName = "Anna",
            LastName = "Johnson",
            PhoneNumber = "+49987654321",
            Email = "anna.johnson@example.com"
        };

        await ownerService.EditOwnerAsync(model);

        var updatedOwner = await context.Owners.SingleAsync();

        Assert.Equal(owner.Id, updatedOwner.Id);
        Assert.Equal("Johnson", updatedOwner.LastName);
        Assert.Equal("+49987654321", updatedOwner.PhoneNumber);
        Assert.Equal("anna.johnson@example.com", updatedOwner.Email);
    }



    [Fact]
    public async Task GetOwnerDetailsByIdAsync_WithExistingOwner_ReturnsOwnerAndDogs()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owner = new Owner
        {
            FirstName = "Markus",
            LastName = "Weber",
            PhoneNumber = "+4917654321098",
            Email = "markus.weber@example.com",
            Dogs = new List<Dog>
        {
            new Dog
            {
                Name = "Rocky",
                Breed = "Rottweiler",
                Birthday = new DateTime(2021, 8, 12),
                MicrochipId = "123456789012345",
                RegistrationDate = new DateTime(2025, 3, 10)
            },
            new Dog
            {
                Name = "Luna",
                Breed = "Border Collie",
                Birthday = new DateTime(2022, 4, 20),
                MicrochipId = "987654321012345",
                RegistrationDate = new DateTime(2025, 4, 15)
            }
        }
        };

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var result = await ownerService.GetOwnerDetailsByIdAsync(owner.Id);

        Assert.Equal("Markus", result.FirstName);
        Assert.Equal("Weber", result.LastName);
        Assert.Equal("markus.weber@example.com", result.Email);
        Assert.Equal(2, result.Dogs.Count());
        Assert.Equal("Luna", result.Dogs.First().Name);
        Assert.Equal("Rocky", result.Dogs.Last().Name);
    }




}