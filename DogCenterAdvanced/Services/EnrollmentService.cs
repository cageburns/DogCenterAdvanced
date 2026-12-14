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
                throw new ArgumentException("The selected session could not be found. Refresh the session list and try again.");
            }

            var dogsQuery = _context.Dogs.Where(d => !d.IsArchived && !d.Owner.IsArchived);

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
                throw new ArgumentException("Session not found.");
            }

            if (!isAdmin && schedule.StartsAt <= DateTime.Now)
            {
                throw new InvalidOperationException("Enrollment is not allowed after the session has started.");
            }

            bool dogExists = await _context.Dogs.AnyAsync(d => d.Id == model.DogId && !d.IsArchived && !d.Owner.IsArchived && (isAdmin || d.Owner.IdentityUserId == identityUserId));

            if (!dogExists)
            {
                throw new ArgumentException("Dog not found.");
            }

            bool alreadyEnrolled = await _context.DogSchedules.AnyAsync(ds => ds.DogId == model.DogId && ds.ScheduleId == model.ScheduleId);

            if (alreadyEnrolled)
            {
                throw new InvalidOperationException("This dog is already enrolled in this session.");
            }

            if (isAdmin)
            {
                int approvedCount = await _context.DogSchedules.CountAsync(ds => ds.ScheduleId == model.ScheduleId && ds.Status == EnrollmentStatus.Approved);

                if (approvedCount >= schedule.Capacity)
                {
                    throw new InvalidOperationException("This session is already full.");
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
                throw new ArgumentException("Session not found.");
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
                throw new ArgumentException("Session not found.");
            }

            var submittedDogIds = model.Enrollments.Select(e => e.DogId).ToList();

            if (submittedDogIds.Count != schedule.DogSchedules.Count ||
                submittedDogIds.Distinct().Count() != submittedDogIds.Count ||
                schedule.DogSchedules.Any(ds => !submittedDogIds.Contains(ds.DogId)))
            {
                throw new ArgumentException("The enrollment list has changed. Please refresh the page.");
            }

            if (model.Enrollments.Any(e => !Enum.IsDefined(e.Status)))
            {
                throw new ArgumentException("An invalid enrollment status was submitted.");
            }

            if (model.Enrollments.Any(e => e.HasAttended && e.Status != EnrollmentStatus.Approved))
            {
                throw new InvalidOperationException("Only approved dogs can be marked as having attended.");
            }

            int approvedCount = model.Enrollments.Count(e => e.Status == EnrollmentStatus.Approved);

            if (approvedCount > schedule.Capacity)
            {
                throw new InvalidOperationException("The number of approved enrollments exceeds the session capacity.");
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
            var enrollments = _context.DogSchedules.Where(ds => ds.ScheduleId == scheduleId);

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


        public async Task<List<DogDetailsEnrollmentViewModel>> GetDogEnrollmentsAsync(int dogId, string enrollmentFilter = "Current")
        {
            var enrollments = _context.DogSchedules
                .Include(ds => ds.Schedule)
                .ThenInclude(s => s.Service)
                .Where(ds => ds.DogId == dogId);

            if (enrollmentFilter == "Past")
            {
                enrollments = enrollments.Where(ds => ds.Schedule.EndsAt <= DateTime.Now);
            }
            else if (enrollmentFilter != "All")
            {
                enrollments = enrollments.Where(ds => ds.Schedule.EndsAt > DateTime.Now);
            }

            enrollments = enrollmentFilter == "Past"
                ? enrollments.OrderByDescending(ds => ds.Schedule.StartsAt)
                : enrollments.OrderBy(ds => ds.Schedule.StartsAt);

            return await enrollments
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

            if (enrollment == null || (!isAdmin && enrollment.Dog.Owner.IdentityUserId != identityUserId))
            {
                throw new ArgumentException("Enrollment not found.");
            }

            if (enrollment.Schedule.StartsAt <= DateTime.Now)
            {
                throw new InvalidOperationException("Enrollments cannot be cancelled after the session has started.");
            }

            if (enrollment.HasAttended)
            {
                throw new InvalidOperationException("This dog has already attended the session. Enrollment cannot be cancelled.");
            }

            _context.DogSchedules.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}