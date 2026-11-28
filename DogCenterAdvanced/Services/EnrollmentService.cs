using DogCenterAdvanced.Data;
using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using DogCenterAdvanced.Models.ViewModels;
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
    }
}
