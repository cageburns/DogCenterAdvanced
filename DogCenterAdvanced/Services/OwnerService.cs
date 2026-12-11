using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using DogCenterAdvanced.Areas.Admin.ViewModels;

namespace DogCenterAdvanced.Services;

public class OwnerService : IOwnerService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public OwnerService(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IEnumerable<OwnerListViewModel>> GetAllOwnersAsync(string? searchQuery, int pageNumber, int pageSize)
    {
        var query = _context.Owners.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.Trim();

            query = query.Where(o =>
                o.FirstName.Contains(searchQuery) ||
                o.LastName.Contains(searchQuery) ||
                (o.FirstName + " " + o.LastName).Contains(searchQuery) ||
                o.Email.Contains(searchQuery) ||
                o.PhoneNumber.Contains(searchQuery));
        }

        return await query
            .OrderBy(o => o.FirstName)
            .ThenBy(o => o.LastName)
            .ThenBy(o => o.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OwnerListViewModel
            {
                Id = o.Id,
                FirstName = o.FirstName,
                LastName = o.LastName,
                PhoneNumber = o.PhoneNumber,
                Email = o.Email
            })
            .ToListAsync();
    }


    public async Task<int> GetOwnersCountAsync(string? searchQuery = null)
    {
        var query = _context.Owners.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.Trim();

            query = query.Where(o => o.FirstName.Contains(searchQuery) || o.LastName.Contains(searchQuery) ||
                (o.FirstName + " " + o.LastName).Contains(searchQuery) || o.Email.Contains(searchQuery) || o.PhoneNumber.Contains(searchQuery));
        }

        return await query.CountAsync();
    }



    public async Task<OwnerDetailsViewModel> GetOwnerDetailsByIdAsync(int id)
    {
        var owner = await _context.Owners
             .Include(o => o.Dogs)
             .FirstOrDefaultAsync(o => o.Id == id);

        if (owner == null)
        {
            throw new ArgumentException("Owner not found.");
        }

        return new OwnerDetailsViewModel
        {
            Id = owner.Id,
            FirstName = owner.FirstName,
            LastName = owner.LastName,
            PhoneNumber = owner.PhoneNumber,
            Email = owner.Email,
            Notes = owner.Notes,
            Dogs = owner.Dogs
                .OrderBy(d => d.Name)
                .Select(d => new DogListViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Breed = d.Breed,
                    Birthday = d.Birthday,
                    OwnerName = $"{owner.FirstName} {owner.LastName}",
                    IsVip = d.IsVip,
                    IsArchived = d.IsArchived
                })
                .ToList()
        };
    }


    public async Task<MyAccountViewModel?> GetMyAccountAsync(string identityUserId)
    {
        var owner = await _context.Owners
            .Include(o => o.Dogs)
            .FirstOrDefaultAsync(o => o.IdentityUserId == identityUserId);

        if (owner == null)
        {
            return null;
        }

        return new MyAccountViewModel
        {
            FirstName = owner.FirstName,
            LastName = owner.LastName,
            PhoneNumber = owner.PhoneNumber,
            Email = owner.Email,
            Dogs = owner.Dogs
                .Where(d => !d.IsArchived)
                .OrderBy(d => d.Name)
                .Select(d => new DogListViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Breed = d.Breed,
                    Birthday = d.Birthday,
                    OwnerName = $"{owner.FirstName} {owner.LastName}",
                    IsVip = d.IsVip
                })
                .ToList()
        };
    }


    public async Task<OwnerCreateViewModel> GetOwnerCreateViewModelAsync()
    {
        var users = await _userManager.GetUsersInRoleAsync("User");

        var linkedUserIds = await _context.Owners
            .Where(o => o.IdentityUserId != null)
            .Select(o => o.IdentityUserId)
            .ToListAsync();

        return new OwnerCreateViewModel
        {
            AvailableUsers = users
                .Where(u => !linkedUserIds.Contains(u.Id))
                .OrderBy(u => u.Email)
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                })
                .ToList()
        };
    }


    public async Task<int> CreateOwnerAsync(OwnerCreateViewModel model)
    {
        if (!string.IsNullOrEmpty(model.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(model.IdentityUserId);

            if (user == null || !await _userManager.IsInRoleAsync(user, "User"))
            {
                throw new InvalidOperationException("This is not a valid login account.");
            }

            bool alreadyLinked = await _context.Owners.AnyAsync(o => o.IdentityUserId == model.IdentityUserId);

            if (alreadyLinked)
            {
                throw new InvalidOperationException("This login account is already linked to another owner.");
            }
        }

        var owner = new Owner
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            IdentityUserId = model.IdentityUserId,
            Notes = model.Notes
        };

        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        return owner.Id;
    }


    public async Task<OwnerEditViewModel> GetOwnerForEditAsync(int id)
    {
        var owner = await _context.Owners
            .FirstOrDefaultAsync(o => o.Id == id);

        if (owner == null)
        {
            throw new ArgumentException("Owner not found.");
        }
        var users = await _userManager.GetUsersInRoleAsync("User");

        var linkedUserIds = await _context.Owners
            .Where(o => o.Id != id && o.IdentityUserId != null)
            .Select(o => o.IdentityUserId)
            .ToListAsync();

        return new OwnerEditViewModel
        {
            Id = owner.Id,
            FirstName = owner.FirstName,
            LastName = owner.LastName,
            PhoneNumber = owner.PhoneNumber,
            Email = owner.Email,
            Notes = owner.Notes,
            IdentityUserId = owner.IdentityUserId,
            AvailableUsers = users
                .Where(u => !linkedUserIds.Contains(u.Id))
                .OrderBy(u => u.Email)
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                })
                .ToList(),
        };
    }


    public async Task EditOwnerAsync(OwnerEditViewModel model)
    {
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.Id == model.Id);

        if (owner == null)
        {
            throw new ArgumentException("Owner no longer exists.");
        }

        if (!string.IsNullOrEmpty(model.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(model.IdentityUserId);

            if (user == null || !await _userManager.IsInRoleAsync(user, "User"))
            {
                throw new InvalidOperationException("This is not a valid login account.");
            }

            bool alreadyLinked = await _context.Owners
                .AnyAsync(o => o.Id != model.Id && o.IdentityUserId == model.IdentityUserId);

            if (alreadyLinked)
            {
                throw new InvalidOperationException("This login account is already linked to another owner.");
            }
        }

        owner.FirstName = model.FirstName;
        owner.LastName = model.LastName;
        owner.PhoneNumber = model.PhoneNumber;
        owner.Email = model.Email;
        owner.IdentityUserId = model.IdentityUserId;
        owner.Notes = model.Notes;

        await _context.SaveChangesAsync();
    }


    public async Task EditMyAccountAsync(string identityUserId, MyAccountEditViewModel model)
    {
        var owner = await _context.Owners.FirstOrDefaultAsync(o => o.IdentityUserId == identityUserId);

        if (owner == null)
        {
            throw new ArgumentException("Owner not found.");
        }

        owner.PhoneNumber = model.PhoneNumber;
        owner.Email = model.Email;

        await _context.SaveChangesAsync();
    }
}