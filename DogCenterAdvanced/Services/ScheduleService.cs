using DogCenterAdvanced.Data;
using DogCenterAdvanced.Areas.Admin.ViewModels;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly ApplicationDbContext _context;

        public ScheduleService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ScheduleListViewModel>> GetSchedulesAsync(string sessionFilter = "Current")
        {
            var query = _context.Schedules
                .Include(s => s.Service)
                .AsQueryable();

            if (sessionFilter == "Past")
            {
                query = query.Where(s => s.EndsAt <= DateTime.Now);
            }
            else if (sessionFilter != "All")
            {
                query = query.Where(s => s.EndsAt > DateTime.Now);
            }
                        
            if (sessionFilter == "Past")
            {
                query = query.OrderByDescending(s => s.StartsAt);
            }
            else
            {
                query = query.OrderBy(s => s.StartsAt);
            }

            return await query
                .Select(s => new ScheduleListViewModel
                {
                    Id = s.Id,
                    ServiceName = s.Service.ServiceName,
                    StartsAt = s.StartsAt,
                    EndsAt = s.EndsAt,
                    Capacity = s.Capacity,
                    Location = s.Location
                })
                .ToListAsync();
        }


        public async Task<ScheduleDetailsViewModel> GetScheduleDetailsByIdAsync(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Service)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                throw new ArgumentException("Session not found.");
            }

            return new ScheduleDetailsViewModel
            {
                Id = schedule.Id,
                ServiceId = schedule.ServiceId,
                ServiceName = schedule.Service.ServiceName,
                StartsAt = schedule.StartsAt,
                EndsAt = schedule.EndsAt,
                Capacity = schedule.Capacity,
                Location = schedule.Location,
                Notes = schedule.Notes
            };
        }


        public async Task<ScheduleCreateViewModel> GetScheduleCreateViewModelAsync()
        {
            var services = await _context.Services
                .Where(s => !s.IsArchived && s.DurationMinutes.HasValue && s.Capacity.HasValue)
                .OrderBy(s => s.ServiceName)
                .Select(s => new ScheduleServiceOptionViewModel
                {
                    Id = s.Id,
                    ServiceName = s.ServiceName,
                    DurationMinutes = s.DurationMinutes ?? 0,
                    Capacity = s.Capacity ?? 0
                })
                .ToListAsync();

            return new ScheduleCreateViewModel
            {
                AvailableServices = services
            };
        }


        public async Task<int> CreateScheduleAsync(ScheduleCreateViewModel model)
        {
            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == model.ServiceId && !s.IsArchived);

            if (service == null || !service.DurationMinutes.HasValue || !service.Capacity.HasValue)
            {
                throw new ArgumentException("The selected service does not exist, is archived, or is missing a duration or capacity.");
            }

            if (!model.StartsAt.HasValue || !model.DurationMinutes.HasValue || !model.Capacity.HasValue)
            {
                throw new ArgumentException("Missing start time, duration, or capacity.");
            }

            var schedule = new Schedule
            {
                ServiceId = model.ServiceId,
                StartsAt = model.StartsAt.Value,
                EndsAt = model.StartsAt.Value.AddMinutes(model.DurationMinutes.Value),
                Capacity = model.Capacity.Value,
                Location = model.Location,
                Notes = model.Notes
            };

            _context.Schedules.Add(schedule);
            await _context.SaveChangesAsync();

            return schedule.Id;
        }


        public async Task<ScheduleEditViewModel> GetScheduleForEditAsync(int id)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                throw new ArgumentException("Session not found.");
            }

            var services = await _context.Services
                .Where(s => (!s.IsArchived && s.DurationMinutes.HasValue && s.Capacity.HasValue) || s.Id == schedule.ServiceId)
                .OrderBy(s => s.ServiceName)
                .Select(s => new ScheduleServiceOptionViewModel
                {
                    Id = s.Id,
                    ServiceName = s.ServiceName,
                    DurationMinutes = s.DurationMinutes ?? 0,
                    Capacity = s.Capacity ?? 0
                })
                .ToListAsync();

            return new ScheduleEditViewModel
            {
                Id = schedule.Id,
                ServiceId = schedule.ServiceId,
                AvailableServices = services,
                StartsAt = schedule.StartsAt,
                DurationMinutes = (int)(schedule.EndsAt - schedule.StartsAt).TotalMinutes,
                Capacity = schedule.Capacity,
                Location = schedule.Location,
                Notes = schedule.Notes
            };
        }


        public async Task EditScheduleAsync(ScheduleEditViewModel model)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == model.Id);

            if (schedule == null)
            {
                throw new ArgumentException("Session not found.");
            }

            var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == model.ServiceId);

            if (service == null)
            {
                throw new ArgumentException("The selected service does not exist.");
            }

            if (!model.StartsAt.HasValue || !model.DurationMinutes.HasValue || !model.Capacity.HasValue)
            {
                throw new ArgumentException("Missing start time, duration, or capacity.");
            }

            if (service.IsArchived && (schedule.ServiceId != model.ServiceId || model.StartsAt.Value.AddMinutes(model.DurationMinutes.Value) > DateTime.Now))
            {
                throw new InvalidOperationException("The service cannot be assigned to a session because it is archived.");
            }

            int approvedCount = await _context.DogSchedules.CountAsync(ds => ds.ScheduleId == model.Id && ds.Status == EnrollmentStatus.Approved);

            if (model.Capacity.Value < approvedCount)
            {
                throw new InvalidOperationException("Session capacity cannot be reduced below the number of approved enrollments.");
            }

            schedule.ServiceId = model.ServiceId;
            schedule.StartsAt = model.StartsAt.Value;
            schedule.EndsAt = model.StartsAt.Value.AddMinutes(model.DurationMinutes.Value);
            schedule.Capacity = model.Capacity.Value;
            schedule.Location = model.Location;
            schedule.Notes = model.Notes;

            await _context.SaveChangesAsync();
        }


        public async Task DeleteScheduleAsync(int id)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
            {
                throw new ArgumentException("Session not found.");
            }

            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    }
}