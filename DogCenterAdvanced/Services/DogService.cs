using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Services;

public class DogService : IDogService
{
    private readonly ApplicationDbContext _context;

    public DogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DogListViewModel>> GetAllDogsAsync(string? searchQuery, int pageNumber, int pageSize,string archiveFilter = "Active")
    {
        var query = _context.Dogs.AsNoTracking().AsQueryable();

        if (archiveFilter == "Archived")
        {
            query = query.Where(d => d.IsArchived);
        }
        else if (archiveFilter != "All")
        {
            query = query.Where(d => !d.IsArchived);
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.Trim();

            query = query.Where(d =>
                d.Name.Contains(searchQuery) ||
                d.Breed.Contains(searchQuery) ||
                (d.MicrochipId != null && d.MicrochipId.Contains(searchQuery)));
        }

        return await query
            .OrderBy(d => d.Name)
            .ThenBy(d => d.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new DogListViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Breed = d.Breed,
                Birthday = d.Birthday,
                OwnerName = d.Owner.FirstName + " " + d.Owner.LastName,
                IsVip = d.IsVip,
                IsArchived = d.IsArchived
            })
            .ToListAsync();
    }



    public async Task<int> GetDogsCountAsync(string? searchQuery = null, string archiveFilter = "Active")
    {
        var query = _context.Dogs.AsNoTracking().AsQueryable();

        if (archiveFilter == "Archived")
        {
            query = query.Where(d => d.IsArchived);
        }
        else if (archiveFilter != "All")
        {
            query = query.Where(d => !d.IsArchived);
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.Trim();

            query = query.Where(d =>
                d.Name.Contains(searchQuery) ||
                d.Breed.Contains(searchQuery) ||
                (d.MicrochipId != null && d.MicrochipId.Contains(searchQuery)));
        }

        return await query.CountAsync();
    }


    public async Task<DogDetailsViewModel> GetDogDetailsByIdAsync(int id)
    {
        var dog = await _context.Dogs
            .Include(d => d.Owner)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dog == null)
        {
            throw new ArgumentException("Dog not found.");
        }

        return new DogDetailsViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            RegistrationDate = dog.RegistrationDate,
            IsVip = dog.IsVip,
            Notes = dog.Notes,
            OwnerId = dog.OwnerId,
            OwnerName = dog.Owner.FirstName + " " + dog.Owner.LastName,
            IsArchived = dog.IsArchived
        };
    }


    public async Task<bool> IsDogOwnedByUserAsync(int dogId, string identityUserId)
    {
        return await _context.Dogs.AnyAsync(d => d.Id == dogId && d.Owner.IdentityUserId == identityUserId && !d.IsArchived && !d.Owner.IsArchived);
    }

    public async Task<DogCreateViewModel> GetDogCreateViewModelAsync()
    {
        var owners = await _context.Owners
            .Where(o => !o.IsArchived)
            .OrderBy(o => o.FirstName)
            .ThenBy(o => o.LastName)
            .Select(o => new OwnerListViewModel
            {
                Id = o.Id,
                FirstName = o.FirstName,
                LastName = o.LastName,
                PhoneNumber = o.PhoneNumber,
                Email = o.Email
            })
            .ToListAsync();

        return new DogCreateViewModel
        {
            Birthday = DateTime.Today,
            Owners = owners
        };
    }


    public async Task<int> CreateDogAsync(DogCreateViewModel model)
    {
        bool ownerExists = await _context.Owners.AnyAsync(o => o.Id == model.OwnerId && !o.IsArchived);

        if (!ownerExists)
        {
            throw new InvalidOperationException("No active owner found.");
        }

        var dog = new Dog
        {
            Name = model.Name,
            Breed = model.Breed,
            Birthday = model.Birthday,
            MicrochipId = model.MicrochipId,
            OwnerId = model.OwnerId,
            IsVip = model.IsVip,
            Notes = model.Notes,
            RegistrationDate = DateTime.Today,
        };

        _context.Dogs.Add(dog);
        await _context.SaveChangesAsync();

        return dog.Id;
    }


    public async Task<DogEditViewModel> GetDogForEditAsync(int id)
    {
        var dog = await _context.Dogs.FirstOrDefaultAsync(d => d.Id == id);

        if (dog == null)
        {
            throw new ArgumentException("Dog not found.");
        }

        return new DogEditViewModel
        {
            Id = dog.Id,
            Name = dog.Name,
            Breed = dog.Breed,
            Birthday = dog.Birthday,
            MicrochipId = dog.MicrochipId,
            IsVip = dog.IsVip,
            Notes = dog.Notes,
            OwnerId = dog.OwnerId,
            IsArchived = dog.IsArchived,
            Owners = await _context.Owners
                .Where(o => !o.IsArchived || o.Id == dog.OwnerId)
                .OrderBy(o => o.FirstName)
                .ThenBy(o => o.LastName)
                .Select(o => new OwnerListViewModel
                {
                    Id = o.Id,
                    FirstName = o.FirstName,
                    LastName = o.LastName,
                    PhoneNumber = o.PhoneNumber,
                    Email = o.Email
                })
                .ToListAsync()
        };
    }

    public async Task EditDogAsync(DogEditViewModel model)
    {
        var dog = await _context.Dogs.FirstOrDefaultAsync(d => d.Id == model.Id);

        if (dog == null)
        {
            throw new ArgumentException("Dog no longer exists.");
        }

        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.Id == model.OwnerId);

        if (owner == null)
        {
            throw new InvalidOperationException("Owner no longer exist.");
        }

        if (owner.IsArchived && (!model.IsArchived || dog.OwnerId != model.OwnerId))
        {
            throw new InvalidOperationException("The owner of this dog is archived. To activate the dog, please reactivate the owner, or assign a new active owner.");
        }

        if (!dog.IsArchived && model.IsArchived)
        {
            bool hasUpcomingEnrollments = await _context.DogSchedules.AnyAsync(ds => ds.DogId == dog.Id && ds.Schedule.EndsAt > DateTime.Now && (ds.Status == EnrollmentStatus.Pending || ds.Status == EnrollmentStatus.Approved));

            if (hasUpcomingEnrollments)
            {
                throw new InvalidOperationException("The dog cannot be archived because it has outstanding enrollments.");
            }
        }

        dog.Name = model.Name;
        dog.Breed = model.Breed;
        dog.Birthday = model.Birthday;
        dog.MicrochipId = model.MicrochipId;
        dog.OwnerId = model.OwnerId;
        dog.IsVip = model.IsVip;
        dog.Notes = model.Notes;

        if (dog.IsArchived != model.IsArchived)
        {
            var records = await _context.MedicalRecords
                .Where(m => m.DogId == dog.Id)
                .ToListAsync();

            foreach (var record in records)
            {
                record.IsArchived = model.IsArchived;
            }
        }

        dog.IsArchived = model.IsArchived;

        await _context.SaveChangesAsync();
    }


    public async Task DeleteDogAsync(int id)
    {
        var dog = await _context.Dogs
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dog == null)
        {
            throw new ArgumentException("Dog no longer exists.");
        }

        _context.Dogs.Remove(dog);
        await _context.SaveChangesAsync();
    }
}