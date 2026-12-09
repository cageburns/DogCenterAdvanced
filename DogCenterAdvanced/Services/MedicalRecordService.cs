using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;

    public MedicalRecordService(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<IEnumerable<MedicalRecordListViewModel>> GetMedicalRecordsByDogIdAsync(int dogId)
    {
        return await _context.MedicalRecords
            .Where(m => m.DogId == dogId)
            .OrderByDescending(m => m.Date)
            .Select(m => new MedicalRecordListViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Date = m.Date,
                IsArchived = m.IsArchived
            })
            .ToListAsync();
    }


    public async Task<MedicalRecordDetailsViewModel> GetMedicalRecordDetailsByIdAsync(int id)
    {
        var record = await _context.MedicalRecords
            .Include(m => m.Dog)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (record == null)
        {
            throw new ArgumentException("Medical record not found.");
        }

        return new MedicalRecordDetailsViewModel
        {
            Id = record.Id,
            DogId = record.DogId,
            DogName = record.Dog.Name,
            RecordType = record.RecordType,
            Name = record.Name,
            Date = record.Date,
            Brand = record.Brand,
            NextDueDate = record.NextDueDate,
            Notes = record.Notes,
            IsArchived = record.IsArchived
        };
    }


    public async Task<MedicalRecordCreateViewModel> GetMedicalRecordCreateViewModelAsync(int dogId)
    {
        var dog = await _context.Dogs.FirstOrDefaultAsync(d => d.Id == dogId && !d.IsArchived && !d.Owner.IsArchived);

        if (dog == null)
        {
            throw new ArgumentException("Dog not found.");
        }

        return new MedicalRecordCreateViewModel
        {
            DogId = dog.Id,
            DogName = dog.Name
        };
    }


    public async Task<int> CreateMedicalRecordAsync(MedicalRecordCreateViewModel model)
    {
        bool dogExists = await _context.Dogs.AnyAsync(d => d.Id == model.DogId && !d.IsArchived && !d.Owner.IsArchived);

        if (!dogExists)
        {
            throw new ArgumentException("Active dog not found.");
        }

        var record = new MedicalRecord
        {
            DogId = model.DogId,
            RecordType = model.RecordType,
            Name = model.Name,
            Date = DateTime.Today,
            Brand = model.Brand,
            NextDueDate = model.NextDueDate,
            Notes = model.Notes
        };

        _context.MedicalRecords.Add(record);

        await _context.SaveChangesAsync();

        return record.Id;
    }


    public async Task<MedicalRecordEditViewModel> GetMedicalRecordForEditAsync(int id)
    {
        var record = await _context.MedicalRecords.FirstOrDefaultAsync(m => m.Id == id);

        if (record == null)
        {
            throw new ArgumentException("Medical record not found.");
        }

        return new MedicalRecordEditViewModel
        {
            Id = record.Id,
            DogId = record.DogId,
            RecordType = record.RecordType,
            Name = record.Name,
            Brand = record.Brand,
            NextDueDate = record.NextDueDate,
            Notes = record.Notes,
            IsArchived = record.IsArchived
        };
    }


    public async Task EditMedicalRecordAsync(MedicalRecordEditViewModel model)
    {
        var record = await _context.MedicalRecords.FirstOrDefaultAsync(m => m.Id == model.Id);

        if (record == null)
        {
            throw new ArgumentException("Medical record not found.");
        }

        if (record.IsArchived && !model.IsArchived)
        {
            bool canRestore = await _context.Dogs.AnyAsync(d => d.Id == record.DogId && !d.IsArchived && !d.Owner.IsArchived);

            if (!canRestore)
            {
                throw new InvalidOperationException("The medical record cannot be restored because the dog it belongs to is archived.");
            }
        }

        record.RecordType = model.RecordType;
        record.Name = model.Name;
        record.Brand = model.Brand;
        record.NextDueDate = model.NextDueDate;
        record.Notes = model.Notes;
        record.IsArchived = model.IsArchived;

        await _context.SaveChangesAsync();
    }

       
    public async Task<int> DeleteMedicalRecordAsync(int id)
    {
        var record = await _context.MedicalRecords.FirstOrDefaultAsync(m => m.Id == id);

        if (record == null)
        {
            throw new ArgumentException("Medical record not found.");
        }

        int dogId = record.DogId;

        _context.MedicalRecords.Remove(record);

        await _context.SaveChangesAsync();

        return dogId;
    }
}