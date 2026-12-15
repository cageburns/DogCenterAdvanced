using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Services
{
    public class ServiceService : IServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceListViewModel>> GetServicesAsync(string? serviceType = null, string? searchQuery = null, string archiveFilter = "Active")
        {
            var query = _context.Services.AsQueryable();

            if (archiveFilter == "Archived")
            {
                query = query.Where(s => s.IsArchived);
            }
            else if (archiveFilter != "All")
            {
                query = query.Where(s => !s.IsArchived);
            }

            if (!string.IsNullOrWhiteSpace(serviceType))
            {
                query = query.Where(s => s.ServiceType == serviceType);
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                string searchTerm = searchQuery.Trim();

                query = query.Where(s => s.ServiceName.Contains(searchTerm) ||
                    (s.Description != null && s.Description.Contains(searchTerm)));
            }

            return await query
                .OrderBy(s => s.ServiceName)
                .Select(s => new ServiceListViewModel
                {
                    Id = s.Id,
                    ServiceName = s.ServiceName,
                    ServiceType = s.ServiceType,
                    IsArchived = s.IsArchived
                })
                .ToListAsync();
        }

        public async Task<ServiceDetailsViewModel> GetServiceDetailsByIdAsync(int id)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                throw new ArgumentException("Service not found.");
            }

            return new ServiceDetailsViewModel
            {
                Id = service.Id,
                ServiceName = service.ServiceName,
                ServiceType = service.ServiceType,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                Capacity = service.Capacity,
                Description = service.Description,
                IsArchived = service.IsArchived
            };
        }

        public async Task<int> CreateServiceAsync(ServiceCreateViewModel model)
        {
            var service = new Service
            {
                ServiceName = model.ServiceName,
                ServiceType = model.ServiceType,
                Price = model.Price,
                DurationMinutes = model.DurationMinutes,
                Capacity = model.Capacity,
                Description = model.Description
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return service.Id;
        }

        public async Task<ServiceEditViewModel> GetServiceForEditAsync(int id)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                throw new ArgumentException("Service not found.");
            }

            return new ServiceEditViewModel
            {
                Id = service.Id,
                ServiceName = service.ServiceName,
                ServiceType = service.ServiceType,
                Price = service.Price,
                DurationMinutes = service.DurationMinutes,
                Capacity = service.Capacity,
                Description = service.Description,
                IsArchived = service.IsArchived
            };
        }

        public async Task EditServiceAsync(ServiceEditViewModel model)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == model.Id);

            if (service == null)
            {
                throw new ArgumentException("Service not found.");
            }

            if (!service.IsArchived && model.IsArchived)
            {
                bool hasUnfinishedSessions = await _context.Schedules.AnyAsync(s => s.ServiceId == model.Id && s.EndsAt > DateTime.Now);

                if (hasUnfinishedSessions)
                {
                    throw new InvalidOperationException(
                        "The service cannot be archived because there are outstanding scheduled sessions.");
                }
            }

            service.ServiceName = model.ServiceName;
            service.ServiceType = model.ServiceType;
            service.Price = model.Price;
            service.DurationMinutes = model.DurationMinutes;
            service.Capacity = model.Capacity;
            service.Description = model.Description;
            service.IsArchived = model.IsArchived;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteServiceAsync(int id)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);

            if (service == null)
            {
                throw new ArgumentException("Service not found.");
            }

            var hasSchedules = await _context.Schedules.AnyAsync(s => s.ServiceId == id);

            if (hasSchedules)
            {
                throw new InvalidOperationException("The service cannot be deleted because it has associated scheduled sessions. Archive the service to preserve historical session data.");
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
        }
    }
}