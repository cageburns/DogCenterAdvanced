using DogCenterAdvanced.Models.Entities;
using DogCenterAdvanced.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DogCenterAdvanced.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Owner> Owners { get; set; } = null!;
        public DbSet<Dog> Dogs { get; set; } = null!;
        public DbSet<MedicalRecord> MedicalRecords { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Schedule> Schedules => Set<Schedule>();
        public DbSet<DogSchedule> DogSchedules => Set<DogSchedule>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Dog>()
                .HasOne(d => d.Owner)
                .WithMany(o => o.Dogs)
                .HasForeignKey(d => d.OwnerId);

            modelBuilder.Entity<Dog>()
                .ToTable(t => t.HasCheckConstraint("CK_Dogs_Birthday", "CONVERT(date, [Birthday]) > '0001-01-01' AND " + "CONVERT(date, [Birthday]) <= CONVERT(date, GETDATE())"));

            modelBuilder.Entity<Owner>()
                .HasOne(o => o.IdentityUser)
                .WithOne()
                .HasForeignKey<Owner>(o => o.IdentityUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MedicalRecord>()
                .HasOne(m => m.Dog)
                .WithMany(d => d.MedicalRecords)
                .HasForeignKey(m => m.DogId);

            modelBuilder.Entity<Service>()
                .Property(s => s.Price)
                .HasPrecision(7, 2);

            modelBuilder.Entity<Service>()
                .ToTable(t => t.HasCheckConstraint("CK_Services_Price_Minimum", "[Price] >= 0.01"));

            modelBuilder.Entity<DogSchedule>()
                .HasKey(ds => new { ds.DogId, ds.ScheduleId });

            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Service)
                .WithMany(s => s.Schedules)
                .HasForeignKey(s => s.ServiceId);

            modelBuilder.Entity<DogSchedule>()
                .HasOne(ds => ds.Dog)
                .WithMany(d => d.DogSchedules)
                .HasForeignKey(ds => ds.DogId);

            modelBuilder.Entity<DogSchedule>()
                .HasOne(ds => ds.Schedule)
                .WithMany(s => s.DogSchedules)
                .HasForeignKey(ds => ds.ScheduleId);

            //TEMP TEST ACCOUNTS
            modelBuilder.Entity<IdentityUser>().HasData(
                new IdentityUser
                {
                    Id = "a28ac982-4c10-4d94-a680-3b530e05cbe7",
                    UserName = "admin@dogcenter.test",
                    NormalizedUserName = "ADMIN@DOGCENTER.TEST",
                    Email = "admin@dogcenter.test",
                    NormalizedEmail = "ADMIN@DOGCENTER.TEST",
                    EmailConfirmed = true,
                    SecurityStamp = "f79b3781-afda-4443-930a-b724c206497f",
                    ConcurrencyStamp = "c5b173fb-f2e0-40c9-92e8-d39eb6b915f9",
                    PasswordHash = "AQAAAAIAAYagAAAAECyGWDJFvXM0JrwQpZSBlQolHB7h88IFXfob0J0PF9T93YvN7paIt8GTp8u3rsoxKw=="
                },
                new IdentityUser
                {
                    Id = "d757e28d-94d5-461a-97d9-df7f1158abdf",
                    UserName = "doctor@dogcenter.test",
                    NormalizedUserName = "DOCTOR@DOGCENTER.TEST",
                    Email = "doctor@dogcenter.test",
                    NormalizedEmail = "DOCTOR@DOGCENTER.TEST",
                    EmailConfirmed = true,
                    SecurityStamp = "321020b7-203c-411e-b456-337149e8c1f6",
                    ConcurrencyStamp = "334814d0-83e4-4d28-a93d-07dc7bfa5092",
                    PasswordHash = "AQAAAAIAAYagAAAAEB4dHY+28z4qlLPMVhC1+Myj0Y81fzbi+UzBSaDvMLBv586tuLE7YhRvpiQ+QHdRVA=="
                },
                new IdentityUser
                {
                    Id = "b4043e96-89b4-4b8a-b272-7ed67c62bbde",
                    UserName = "user@dogcenter.test",
                    NormalizedUserName = "USER@DOGCENTER.TEST",
                    Email = "user@dogcenter.test",
                    NormalizedEmail = "USER@DOGCENTER.TEST",
                    EmailConfirmed = true,
                    SecurityStamp = "959bfc68-5609-4d88-b682-8e64c68aa9fd",
                    ConcurrencyStamp = "856e6f05-5d23-468e-9fd2-cd6fb8b04e15",
                    PasswordHash = "AQAAAAIAAYagAAAAENKXVQtedvWmXP/hhqmccVopN/S2RONp+Y1reXS2YctPQaE9E1k7GrzW53mUVyiS+Q=="
                }
            );

            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    ServiceName = "Puppy Group Training",
                    ServiceType = "School",
                    Price = 550,
                    Description = "10 group lessons for puppies up to 8 months. Fixed schedule, covering basic obedience, socialization, and building a strong relationship with your puppy."
                },
                new Service
                {
                    Id = 2,
                    ServiceName = "Nail Trimming",
                    ServiceType = "Salon",
                    Price = 30,
                    Description = "Professional nail trimming to keep your dog's paws healthy and comfortable."
                },
                new Service
                {
                    Id = 3,
                    ServiceName = "Daycare",
                    ServiceType = "Hotel",
                    Price = 15,
                    Description = "Supervised daytime care in a safe and welcoming environment. Available daily from 08:00 to 19:00. Price per day."
                },
                new Service
                {
                    Id = 4,
                    ServiceName = "VIP Subscription",
                    ServiceType = "Misc",
                    Price = 600,
                    Description = "Monthly subscription including unlimited daycare and overnight stays, plus a 5% discount on all other services. The subscription covers one specific dog, which is selected during enrollment."
                }
            );

            modelBuilder.Entity<Owner>().HasData(
                new Owner
                {
                    Id = 1,
                    FirstName = "Elena",
                    LastName = "Fischer",
                    PhoneNumber = "+4935900000000",
                    Email = "elena.fischer@example.com",
                    Notes = "Responsible owner. Actively involved in training and socialization. No outstanding payments.",
                    IdentityUserId = "b4043e96-89b4-4b8a-b272-7ed67c62bbde"
                }
            );

            modelBuilder.Entity<Dog>().HasData(
                new Dog
                {
                    Id = 1,
                    Name = "Onyx",
                    Breed = "German Shepherd",
                    Birthday = new DateTime(2023, 3, 14),
                    MicrochipId = "276098100123456",
                    OwnerId = 1,
                    RegistrationDate = new DateTime(2025, 6, 10),
                    IsVip = true,
                    Notes = "Friendly, energetic, and enthusiastic about training. Loves treats. Crazy about fetch."
                }
            );

            modelBuilder.Entity<MedicalRecord>().HasData(
                new MedicalRecord
                {
                    Id = 1,
                    DogId = 1,
                    RecordType = "Vaccination",
                    Name = "Rabies Vaccination",
                    Date = new DateTime(2025, 5, 12),
                    Brand = "Rabisin",
                    NextDueDate = new DateTime(2028, 5, 12),
                    Notes = "Routine vaccination completed without complications. Recommended supplements for joint health."
                }
            );



            string[] firstNames =
            {
                "Anna", "Markus", "Sophie", "Daniel", "Laura",
                "Thomas", "Emma", "Felix", "Julia", "Oliver",
                "Mia", "Leon", "Clara",
                "Georgi", "Desislava", "Ivan", "Maria", "Nikolay",
                "Elena", "Dimitar", "Petya", "Hristo", "Gergana",
                "Borislav", "Tsvetelina"
            };

            string[] lastNames =
            {
                "Schneider", "Weber", "Hoffmann", "Wagner", "Becker",
                "Schulz", "Fischer", "Meyer", "Keller", "Braun",
                "Richter", "Wolf", "Neumann",
                "Dimitrov", "Ivanova", "Petrov", "Georgieva", "Stoyanov",
                "Nikolova", "Kolev", "Todorova", "Hristov", "Pavlova",
                "Vasilev", "Angelova"
            };

            for (int i = 0; i < firstNames.Length; i++)
            {
                string phoneNumber;

                if (i < 13)
                {
                    phoneNumber = "+4915100000" + (i + 1).ToString("000");
                }
                else
                {
                    phoneNumber = "+3598800000" + (i - 12).ToString("00");
                }

                modelBuilder.Entity<Owner>().HasData(new Owner
                {
                    Id = 1001 + i,
                    FirstName = firstNames[i],
                    LastName = lastNames[i],
                    Email = $"{firstNames[i].ToLowerInvariant()}.{lastNames[i].ToLowerInvariant()}@example.com",
                    PhoneNumber = phoneNumber,
                    Notes = "Demo customer for testing and demonstration."
                });
            }


           
            string[] dogNames =
            {
                "Rex", "Luna", "Bella", "Rocky", "Charlie",
                "Milo", "Nala", "Bruno", "Kira", "Buddy",
                "Zeus", "Ruby", "Oscar", "Maya", "Leo",
                "Max", "Daisy", "Cooper", "Shadow", "Teddy",
                "Nova", "Simba", "Bailey", "Coco", "Finn",
                "Loki", "Molly", "Archie", "Zara", "Toby"
            };

            string[] otherBreeds =
            {
                "Labrador Retriever",
                "Golden Retriever",
                "Border Collie",
                "Beagle",
                "Rottweiler"
            };

            for (int i = 0; i < dogNames.Length; i++)
            {
                modelBuilder.Entity<Dog>().HasData(new Dog
                {
                    Id = 1001 + i,
                    Name = dogNames[i],
                    Breed = i < 15
                        ? "German Shepherd"
                        : otherBreeds[(i - 15) % otherBreeds.Length],
                    Birthday = new DateTime(2021 + (i % 4), 1 + (i % 12), 10),
                    RegistrationDate = new DateTime(2026, 11, 10),
                    MicrochipId = "276098100" + (300000 + i).ToString(),
                    OwnerId = 1001 + (i % firstNames.Length),
                    IsVip = i % 6 == 0,
                    Notes = "Demo dog registered at DogCenter."
                });
            }


            for (int i = 0; i < dogNames.Length; i++)
            {
                bool isVaccination = i % 2 == 0;

                modelBuilder.Entity<MedicalRecord>().HasData(
                    new MedicalRecord
                    {
                        Id = 1001 + i,
                        DogId = 1001 + i,
                        RecordType = isVaccination
                            ? "Vaccination"
                            : "Check-up",
                        Name = isVaccination
                            ? "Rabies Vaccination"
                            : "Annual Health Examination",
                        Date = new DateTime(2026, 1 + (i % 10), 10),
                        Brand = isVaccination ? "Rabisin" : null,
                        NextDueDate = isVaccination
                            ? new DateTime(2029, 1 + (i % 10), 10)
                            : new DateTime(2027, 1 + (i % 10), 10),
                        Notes = isVaccination
                            ? "Routine vaccination completed without complications."
                            : "General health examination completed. No significant abnormalities."
                    }
                );
            }

                       
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1001,
                    ServiceName = "Basic Obedience Training",
                    ServiceType = "School",
                    Price = 250m,
                    Description = "Group training covering basic commands and good manners.",
                    DurationMinutes = 60,
                    Capacity = 10
                },
                new Service
                {
                    Id = 1002,
                    ServiceName = "Advanced Training",
                    ServiceType = "School",
                    Price = 350m,
                    Description = "Advanced obedience, recall and off-leash training.",
                    DurationMinutes = 90,
                    Capacity = 8
                },
                new Service
                {
                    Id = 1003,
                    ServiceName = "Bath and Brush",
                    ServiceType = "Salon",
                    Price = 45m,
                    Description = "Professional bathing, drying and coat brushing.",
                    DurationMinutes = 120,
                    Capacity = 1
                },
                new Service
                {
                    Id = 1004,
                    ServiceName = "Full Grooming",
                    ServiceType = "Salon",
                    Price = 80m,
                    Description = "Complete grooming including bathing, brushing and nail care.",
                    DurationMinutes = 180,
                    Capacity = 1
                },
                new Service
                {
                    Id = 1005,
                    ServiceName = "Overnight Boarding",
                    ServiceType = "Hotel",
                    Price = 45m,
                    Description = "Comfortable overnight accommodation with supervised care.",
                    DurationMinutes = 720,
                    Capacity = 10
                },
                new Service
                {
                    Id = 1006,
                    ServiceName = "Daycare",
                    ServiceType = "Hotel",
                    Price = 35m,
                    Description = "A day of supervised care, playtime, exercise, and socialization in a safe and welcoming environment.",
                    DurationMinutes = 720,
                    Capacity = 10
                },
                new Service
                {
                    Id = 1007,
                    ServiceName = "Dog Nutrition Consultation",
                    ServiceType = "Misc",
                    Price = 50m,
                    Description = "Individual consultation about canine nutrition and feeding.",
                    DurationMinutes = 60,
                    Capacity = 1
                },
                new Service
                {
                    Id = 1008,
                    ServiceName = "Canine First Aid Workshop",
                    ServiceType = "Misc",
                    Price = 65m,
                    Description = "Practical first aid training for dog owners. Registration: Please select one of your registered dogs when enrolling. This is required for administrative purposes only. Dogs do not need to attend.",
                    DurationMinutes = 480,
                    Capacity = 12
                }
            );


            modelBuilder.Entity<Schedule>().HasData(
                new Schedule
                {
                    Id = 1001,
                    ServiceId = 1001,
                    StartsAt = new DateTime(2026, 12, 5, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 5, 11, 0, 0),
                    Capacity = 10,
                    Location = "Training Field"
                },
                new Schedule
                {
                    Id = 1002,
                    ServiceId = 1003,
                    StartsAt = new DateTime(2026, 12, 10, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 10, 12, 0, 0),
                    Capacity = 1,
                    Location = "Grooming Salon"
                },
                new Schedule
                {
                    Id = 1003,
                    ServiceId = 1002,
                    StartsAt = new DateTime(2026, 12, 12, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 12, 11, 30, 0),
                    Capacity = 8,
                    Location = "Training Field"
                },
                new Schedule
                {
                    Id = 1004,
                    ServiceId = 1002,
                    StartsAt = new DateTime(2026, 12, 18, 17, 30, 0),
                    EndsAt = new DateTime(2026, 12, 18, 19, 0, 0),
                    Capacity = 8,
                    Location = "Training Field"
                },
                new Schedule
                {
                    Id = 1005,
                    ServiceId = 1003,
                    StartsAt = new DateTime(2026, 12, 19, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 19, 12, 0, 0),
                    Capacity = 1,
                    Location = "Grooming Salon"
                },
                new Schedule
                {
                    Id = 1006,
                    ServiceId = 1006,
                    StartsAt = new DateTime(2026, 12, 20, 8, 0, 0),
                    EndsAt = new DateTime(2026, 12, 20, 20, 0, 0),
                    Capacity = 10,
                    Location = "Daycare Area"
                },
                new Schedule
                {
                    Id = 1007,
                    ServiceId = 1005,
                    StartsAt = new DateTime(2026, 12, 21, 19, 0, 0),
                    EndsAt = new DateTime(2026, 12, 22, 7, 0, 0),
                    Capacity = 10,
                    Location = "Dog Hotel"
                },
                new Schedule
                {
                    Id = 1008,
                    ServiceId = 1007,
                    StartsAt = new DateTime(2026, 12, 22, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 22, 11, 0, 0),
                    Capacity = 1,
                    Location = "Consultation Room"
                },
                new Schedule
                {
                    Id = 1009,
                    ServiceId = 1004,
                    StartsAt = new DateTime(2026, 12, 23, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 23, 13, 0, 0),
                    Capacity = 1,
                    Location = "Grooming Salon"
                },
                new Schedule
                {
                    Id = 1010,
                    ServiceId = 1001,
                    StartsAt = new DateTime(2026, 12, 24, 10, 0, 0),
                    EndsAt = new DateTime(2026, 12, 24, 11, 0, 0),
                    Capacity = 10,
                    Location = "Training Field"
                },
                new Schedule
                {
                    Id = 1011,
                    ServiceId = 1006,
                    StartsAt = new DateTime(2026, 12, 25, 8, 0, 0),
                    EndsAt = new DateTime(2026, 12, 25, 20, 0, 0),
                    Capacity = 10,
                    Location = "Daycare Area"
                },
                new Schedule
                {
                    Id = 1012,
                    ServiceId = 1008,
                    StartsAt = new DateTime(2026, 12, 29, 9, 0, 0),
                    EndsAt = new DateTime(2026, 12, 29, 17, 0, 0),
                    Capacity = 12,
                    Location = "Seminar Room"
                },
                new Schedule
                {
                    Id = 1013,
                    ServiceId = 1004,
                    StartsAt = new DateTime(2027, 1, 9, 10, 0, 0),
                    EndsAt = new DateTime(2027, 1, 9, 13, 0, 0),
                    Capacity = 1,
                    Location = "Grooming Salon"
                }
            );


            modelBuilder.Entity<DogSchedule>().HasData(
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1001,
                    Status = EnrollmentStatus.Approved,
                    HasAttended = true
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1002,
                    Status = EnrollmentStatus.Approved,
                    HasAttended = false
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1003,
                    Status = EnrollmentStatus.Rejected
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1004,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1006,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1008,
                    Status = EnrollmentStatus.Pending
                },
                new DogSchedule
                {
                    DogId = 1,
                    ScheduleId = 1009,
                    Status = EnrollmentStatus.Rejected
                }
            );


            modelBuilder.Entity<DogSchedule>().HasData(
                new DogSchedule
                {
                    DogId = 1001,
                    ScheduleId = 1004,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1002,
                    ScheduleId = 1004,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1003,
                    ScheduleId = 1005,
                    Status = EnrollmentStatus.Pending
                },
                new DogSchedule
                {
                    DogId = 1004,
                    ScheduleId = 1006,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1005,
                    ScheduleId = 1006,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1006,
                    ScheduleId = 1009,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1007,
                    ScheduleId = 1010,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1008,
                    ScheduleId = 1010,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1009,
                    ScheduleId = 1011,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1010,
                    ScheduleId = 1011,
                    Status = EnrollmentStatus.Approved
                },
                new DogSchedule
                {
                    DogId = 1011,
                    ScheduleId = 1013,
                    Status = EnrollmentStatus.Approved
                }
            );
        }
    }
}
