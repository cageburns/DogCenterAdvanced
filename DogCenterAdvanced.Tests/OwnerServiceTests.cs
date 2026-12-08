using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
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

        int ownerId = await ownerService.CreateOwnerAsync(model);

        var savedOwner = await context.Owners.SingleAsync();

        Assert.Equal(savedOwner.Id, ownerId);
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


    [Fact]
    public async Task GetAllOwnersAsync_WithSearchQuery_ReturnsMatchingOwners()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var owners = new List<Owner>
        {
            new Owner
            {
                FirstName = "Anna",
                LastName = "Müller",
                PhoneNumber = "123456789",
                Email = "anna@example.com"
            },
            new Owner
            {
                FirstName = "Thomas",
                LastName = "Schmidt",
                PhoneNumber = "987654321",
                Email = "thomas@example.com"
            },
            new Owner
            {
                FirstName = "Julia",
                LastName = "Weber",
                PhoneNumber = "555666777",
                Email = "julia@example.com"
            }
        };

        context.Owners.AddRange(owners);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var result = await ownerService.GetAllOwnersAsync("Anna", 1, 10);

        var matchingOwner = Assert.Single(result);

        Assert.Equal("Anna", matchingOwner.FirstName);
        Assert.Equal("Müller", matchingOwner.LastName);
        Assert.Equal("anna@example.com", matchingOwner.Email);
    }


    [Fact]
    public async Task GetMyAccountAsync_WithExistingOwner_ReturnsOwnerAndDogs()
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
                IdentityUserId = "test-user-123"
            };

            context.Owners.Add(owner);
            await context.SaveChangesAsync();

            var dogs = new List<Dog>
        {
            new Dog
            {
                Name = "Rocky",
                Breed = "Labrador",
                Birthday = new DateTime(2022, 4, 10),
                MicrochipId = "123456789012345",
                OwnerId = owner.Id,
                RegistrationDate = DateTime.Today
            },
            new Dog
            {
                Name = "Bella",
                Breed = "German Shepherd",
                Birthday = new DateTime(2023, 6, 15),
                MicrochipId = "987654321012345",
                OwnerId = owner.Id,
                RegistrationDate = DateTime.Today
            }
        };

        context.Dogs.AddRange(dogs);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var result = await ownerService.GetMyAccountAsync("test-user-123");

        Assert.NotNull(result);
        Assert.Equal("Laura", result.FirstName);
        Assert.Equal("Schneider", result.LastName);
        Assert.Equal("123456789", result.PhoneNumber);
        Assert.Equal("laura@example.com", result.Email);

        var returnedDogs = result.Dogs.ToList();

        Assert.Equal(2, returnedDogs.Count);
        Assert.Equal("Bella", returnedDogs[0].Name);
        Assert.Equal("Rocky", returnedDogs[1].Name);
    }

    
    [Fact]
    public async Task CreateOwnerAsync_WithValidUserAccount_LinksOwnerToUser()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var identityUser = new IdentityUser
        {
            Id = "user-123",
            Email = "sophie@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!,
            null!, null!, null!, null!);

        userManager
            .Setup(m => m.FindByIdAsync("user-123"))
            .ReturnsAsync(identityUser);

        userManager
            .Setup(m => m.IsInRoleAsync(identityUser, "User"))
            .ReturnsAsync(true);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerCreateViewModel
        {
            FirstName = "Sophie",
            LastName = "Becker",
            PhoneNumber = "123456789",
            Email = "sophie@example.com",
            IdentityUserId = "user-123"
        };

        await ownerService.CreateOwnerAsync(model);

        var savedOwner = await context.Owners.SingleAsync();

        Assert.Equal("Sophie", savedOwner.FirstName);
        Assert.Equal("Becker", savedOwner.LastName);
        Assert.Equal("user-123", savedOwner.IdentityUserId);
    }



    [Fact]
    public async Task EditMyAccountAsync_WithValidData_UpdatesOwner()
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

        context.Owners.Add(owner);
        await context.SaveChangesAsync();

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object, null!, null!, null!, null!,
            null!, null!, null!, null!);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new MyAccountEditViewModel
        {
            PhoneNumber = "987654321",
            Email = "laura.new@example.com"
        };

        await ownerService.EditMyAccountAsync("user-123", model);

        var updatedOwner = await context.Owners.SingleAsync();

        Assert.Equal("987654321", updatedOwner.PhoneNumber);
        Assert.Equal("laura.new@example.com", updatedOwner.Email);
        Assert.Equal("Laura", updatedOwner.FirstName);
        Assert.Equal("Schneider", updatedOwner.LastName);
    }


    
    [Fact]
    public async Task CreateOwnerAsync_WithAlreadyLinkedUser_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        context.Owners.Add(new Owner
        {
            FirstName = "Laura",
            LastName = "Schneider",
            PhoneNumber = "123456789",
            Email = "laura@example.com",
            IdentityUserId = "user-123"
        });

        await context.SaveChangesAsync();

        var identityUser = new IdentityUser
        {
            Id = "user-123",
            Email = "laura@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!
        );

        userManager
            .Setup(m => m.FindByIdAsync("user-123"))
            .ReturnsAsync(identityUser);

        userManager
            .Setup(m => m.IsInRoleAsync(identityUser, "User"))
            .ReturnsAsync(true);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerCreateViewModel
        {
            FirstName = "Anna",
            LastName = "Weber",
            PhoneNumber = "987654321",
            Email = "anna@example.com",
            IdentityUserId = "user-123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => ownerService.CreateOwnerAsync(model));

        Assert.Single(context.Owners);
    }



    [Fact]
    public async Task CreateOwnerAsync_WithUserWithoutUserRole_ThrowsInvalidOperationException()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);

        var identityUser = new IdentityUser
        {
            Id = "admin-123",
            Email = "admin@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!
        );

        userManager
            .Setup(m => m.FindByIdAsync("admin-123"))
            .ReturnsAsync(identityUser);

        userManager
            .Setup(m => m.IsInRoleAsync(identityUser, "User"))
            .ReturnsAsync(false);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerCreateViewModel
        {
            FirstName = "Anna",
            LastName = "Weber",
            PhoneNumber = "123456789",
            Email = "anna@example.com",
            IdentityUserId = "admin-123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => ownerService.CreateOwnerAsync(model));

        Assert.Empty(context.Owners);
    }



    [Fact]
    public async Task EditOwnerAsync_WithAlreadyLinkedUser_ThrowsInvalidOperationException()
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
            IdentityUserId = "user-123"
        };

        var secondOwner = new Owner
        {
            FirstName = "Anna",
            LastName = "Weber",
            PhoneNumber = "987654321",
            Email = "anna@example.com"
        };

        context.Owners.AddRange(firstOwner, secondOwner);
        await context.SaveChangesAsync();

        var identityUser = new IdentityUser
        {
            Id = "user-123",
            Email = "laura@example.com"
        };

        var userStore = new Mock<IUserStore<IdentityUser>>();

        var userManager = new Mock<UserManager<IdentityUser>>(
            userStore.Object,
            null!, null!, null!, null!,
            null!, null!, null!, null!);

        userManager
            .Setup(m => m.FindByIdAsync("user-123"))
            .ReturnsAsync(identityUser);

        userManager
            .Setup(m => m.IsInRoleAsync(identityUser, "User"))
            .ReturnsAsync(true);

        var ownerService = new OwnerService(context, userManager.Object);

        var model = new OwnerEditViewModel
        {
            Id = secondOwner.Id,
            FirstName = "Anna",
            LastName = "Weber",
            PhoneNumber = "987654321",
            Email = "anna@example.com",
            IdentityUserId = "user-123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => ownerService.EditOwnerAsync(model));

        var unchangedOwner = await context.Owners.SingleAsync(o => o.Id == secondOwner.Id);

        Assert.Null(unchangedOwner.IdentityUserId);
    }
}