using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Models.ViewModels;
using DogCenterAdvanced.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<EnrollmentCreateViewModel> GetEnrollmentCreateViewModelAsync(int scheduleId, string identityUserId, bool isAdmin)
        {
            bool scheduleExists = await _context.Schedules.AnyAsync(s => s.Id == scheduleId);

            if (!scheduleExists)
            {
                throw new ArgumentException("not found");
            }

            var dogsQuery = _context.Dogs.AsQueryable();

            if (!isAdmin)
            {
                dogsQuery = dogsQuery.Where(d => d.Owner.IdentityUserId == identityUserId);
            }

            var dogs = await dogsQuery
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = isAdmin
                        ? d.Name + " (" + d.Breed + ") - " + d.Owner.FirstName + " " + d.Owner.LastName
                        : d.Name + " (" + d.Breed + ")"
                                    })
                .ToListAsync();

            return new EnrollmentCreateViewModel
            {
                ScheduleId = scheduleId,
                AvailableDogs = dogs
            };
        }


        public async Task CreateEnrollmentAsync(EnrollmentCreateViewModel model, string identityUserId, bool isAdmin)
        {
            var schedule = await _context.Schedules.FirstOrDefaultAsync(s => s.Id == model.ScheduleId);

            if (schedule == null)
            {
                throw new ArgumentException("Schedule not found");
            }

            if (!isAdmin && schedule.StartsAt <= DateTime.Now)
            {
                throw new InvalidOperationException("past session");
            }

            bool dogExists = await _context.Dogs.AnyAsync(d => d.Id == model.DogId && (isAdmin || d.Owner.IdentityUserId == identityUserId));

            if (!dogExists)
            {
                throw new ArgumentException("Dog not found");
            }

            bool alreadyEnrolled = await _context.DogSchedules.AnyAsync(ds => ds.DogId == model.DogId && ds.ScheduleId == model.ScheduleId);

            if (alreadyEnrolled)
            {
                throw new InvalidOperationException("already enrolled");
            }

            if (isAdmin)
            {
                int approvedCount = await _context.DogSchedules.CountAsync(ds => ds.ScheduleId == model.ScheduleId && ds.Status == EnrollmentStatus.Approved);

                if (approvedCount >= schedule.Capacity)
                {
                    throw new InvalidOperationException("already at maximum capacity");
                }
            }

            var enrollment = new DogSchedule
            {
                DogId = model.DogId,
                ScheduleId = model.ScheduleId,
                Status = isAdmin ? EnrollmentStatus.Approved : EnrollmentStatus.Pending
            };

            _context.DogSchedules.Add(enrollment);
            await _context.SaveChangesAsync();
        }


        public async Task<EnrollmentManagementViewModel> GetEnrollmentManagementViewModelAsync(int scheduleId)
        {
            var schedule = await _context.Schedules
                .Where(s => s.Id == scheduleId)
                .Select(s => new
                {
                    s.StartsAt,
                    ServiceName = s.Service.ServiceName
                })
                .FirstOrDefaultAsync();

            if (schedule == null)
            {
                throw new ArgumentException("Schedule not found");
            }

            var enrollments = await _context.DogSchedules
                .Where(ds => ds.ScheduleId == scheduleId)
                .OrderBy(ds => ds.Dog.Name)
                .Select(ds => new EnrollmentListItemViewModel
                {
                    DogId = ds.DogId,
                    DogName = ds.Dog.Name,
                    OwnerName = ds.Dog.Owner.FirstName + " " + ds.Dog.Owner.LastName,
                    Status = ds.Status,
                    HasAttended = ds.HasAttended
                })
                .ToListAsync();

            return new EnrollmentManagementViewModel
            {
                ScheduleId = scheduleId,
                ServiceName = schedule.ServiceName,
                StartsAt = schedule.StartsAt,
                Enrollments = enrollments
            };
        }


        public async Task UpdateEnrollmentsAsync(EnrollmentManagementViewModel model)
        {
            var schedule = await _context.Schedules
                .Include(s => s.DogSchedules)
                .FirstOrDefaultAsync(s => s.Id == model.ScheduleId);

            if (schedule == null)
            {
                throw new ArgumentException("Schedule not found");
            }

            var submittedDogIds = model.Enrollments.Select(e => e.DogId).ToList();

            if (submittedDogIds.Count != schedule.DogSchedules.Count ||
                submittedDogIds.Distinct().Count() != submittedDogIds.Count ||
                schedule.DogSchedules.Any(ds => !submittedDogIds.Contains(ds.DogId)))
            {
                throw new ArgumentException("invalid or outdated");
            }

            if (model.Enrollments.Any(e => !Enum.IsDefined(e.Status)))
            {
                throw new ArgumentException("Invalid status");
            }

            if (model.Enrollments.Any(e => e.HasAttended && e.Status != EnrollmentStatus.Approved))
            {
                throw new InvalidOperationException("Was not approved");
            }
                        
            int approvedCount = model.Enrollments.Count(e => e.Status == EnrollmentStatus.Approved);

            if (approvedCount > schedule.Capacity)
            {
                throw new InvalidOperationException("Session capacity exceeded.");
            }

            foreach (var enrollment in schedule.DogSchedules)
            {
                var updated = model.Enrollments.Single(e => e.DogId == enrollment.DogId);

                enrollment.Status = updated.Status;
                enrollment.HasAttended = updated.HasAttended;
            }

            await _context.SaveChangesAsync();
        }


        public async Task<List<EnrolledDogsViewModel>> GetScheduleEnrollmentsAsync(int scheduleId, bool isAdmin)
        {
            var enrollments = _context.DogSchedules .Where(ds => ds.ScheduleId == scheduleId);

            if (!isAdmin)
            {
                enrollments = enrollments.Where(ds => ds.Status == EnrollmentStatus.Approved);
            }

            return await enrollments
                .OrderBy(ds => ds.Dog.Name)
                .Select(ds => new EnrolledDogsViewModel
                {
                    DogId = ds.DogId,
                    DogName = ds.Dog.Name,
                    OwnerName = ds.Dog.Owner.FirstName,
                    Status = ds.Status,
                    HasAttended = ds.HasAttended
                })
                .ToListAsync();
        }


        public async Task<List<DogDetailsEnrollmentViewModel>> GetDogEnrollmentsAsync(int dogId)
        {
            return await _context.DogSchedules
                .Include(ds => ds.Schedule)
                .ThenInclude(s => s.Service)
                .Where(ds => ds.DogId == dogId)
                .OrderByDescending(ds => ds.Schedule.StartsAt)
                .Select(ds => new DogDetailsEnrollmentViewModel
                {
                    ScheduleId = ds.ScheduleId,
                    ServiceName = ds.Schedule.Service.ServiceName,
                    StartsAt = ds.Schedule.StartsAt,
                    Status = ds.Status,
                    HasAttended = ds.HasAttended
                })
                .ToListAsync();
        }


        public async Task CancelEnrollmentAsync(int dogId, int scheduleId, string identityUserId, bool isAdmin)
        {
            var enrollment = await _context.DogSchedules
                .Include(ds => ds.Dog)
                .ThenInclude(d => d.Owner)
                .Include(ds => ds.Schedule)
                .FirstOrDefaultAsync(ds => ds.DogId == dogId && ds.ScheduleId == scheduleId);

            if (enrollment == null)
            {
                throw new ArgumentException("Not found");
            }

            if (!isAdmin && enrollment.Dog.Owner.IdentityUserId != identityUserId)
            {
                throw new ArgumentException("Not found.");
            }

            if (enrollment.Schedule.StartsAt <= DateTime.Now)
            {
                throw new InvalidOperationException("Class has started");
            }

            if (enrollment.HasAttended)
            {
                throw new InvalidOperationException("Already attended");
            }

            _context.DogSchedules.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}
