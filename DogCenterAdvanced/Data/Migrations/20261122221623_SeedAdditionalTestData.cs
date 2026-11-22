using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DogCenterAdvanced.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdditionalTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Owners",
                columns: new[] { "Id", "Email", "FirstName", "IdentityUserId", "LastName", "Notes", "PhoneNumber" },
                values: new object[,]
                {
                    { 1001, "anna.schneider@example.com", "Anna", null, "Schneider", "Demo customer for testing and demonstration.", "+4915100000001" },
                    { 1002, "markus.weber@example.com", "Markus", null, "Weber", "Demo customer for testing and demonstration.", "+4915100000002" },
                    { 1003, "sophie.hoffmann@example.com", "Sophie", null, "Hoffmann", "Demo customer for testing and demonstration.", "+4915100000003" },
                    { 1004, "daniel.wagner@example.com", "Daniel", null, "Wagner", "Demo customer for testing and demonstration.", "+4915100000004" },
                    { 1005, "laura.becker@example.com", "Laura", null, "Becker", "Demo customer for testing and demonstration.", "+4915100000005" },
                    { 1006, "thomas.schulz@example.com", "Thomas", null, "Schulz", "Demo customer for testing and demonstration.", "+4915100000006" },
                    { 1007, "emma.fischer@example.com", "Emma", null, "Fischer", "Demo customer for testing and demonstration.", "+4915100000007" },
                    { 1008, "felix.meyer@example.com", "Felix", null, "Meyer", "Demo customer for testing and demonstration.", "+4915100000008" },
                    { 1009, "julia.keller@example.com", "Julia", null, "Keller", "Demo customer for testing and demonstration.", "+4915100000009" },
                    { 1010, "oliver.braun@example.com", "Oliver", null, "Braun", "Demo customer for testing and demonstration.", "+4915100000010" },
                    { 1011, "mia.richter@example.com", "Mia", null, "Richter", "Demo customer for testing and demonstration.", "+4915100000011" },
                    { 1012, "leon.wolf@example.com", "Leon", null, "Wolf", "Demo customer for testing and demonstration.", "+4915100000012" },
                    { 1013, "clara.neumann@example.com", "Clara", null, "Neumann", "Demo customer for testing and demonstration.", "+4915100000013" },
                    { 1014, "georgi.dimitrov@example.com", "Georgi", null, "Dimitrov", "Demo customer for testing and demonstration.", "+359880000001" },
                    { 1015, "desislava.ivanova@example.com", "Desislava", null, "Ivanova", "Demo customer for testing and demonstration.", "+359880000002" },
                    { 1016, "ivan.petrov@example.com", "Ivan", null, "Petrov", "Demo customer for testing and demonstration.", "+359880000003" },
                    { 1017, "maria.georgieva@example.com", "Maria", null, "Georgieva", "Demo customer for testing and demonstration.", "+359880000004" },
                    { 1018, "nikolay.stoyanov@example.com", "Nikolay", null, "Stoyanov", "Demo customer for testing and demonstration.", "+359880000005" },
                    { 1019, "elena.nikolova@example.com", "Elena", null, "Nikolova", "Demo customer for testing and demonstration.", "+359880000006" },
                    { 1020, "dimitar.kolev@example.com", "Dimitar", null, "Kolev", "Demo customer for testing and demonstration.", "+359880000007" },
                    { 1021, "petya.todorova@example.com", "Petya", null, "Todorova", "Demo customer for testing and demonstration.", "+359880000008" },
                    { 1022, "hristo.hristov@example.com", "Hristo", null, "Hristov", "Demo customer for testing and demonstration.", "+359880000009" },
                    { 1023, "gergana.pavlova@example.com", "Gergana", null, "Pavlova", "Demo customer for testing and demonstration.", "+359880000010" },
                    { 1024, "borislav.vasilev@example.com", "Borislav", null, "Vasilev", "Demo customer for testing and demonstration.", "+359880000011" },
                    { 1025, "tsvetelina.angelova@example.com", "Tsvetelina", null, "Angelova", "Demo customer for testing and demonstration.", "+359880000012" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Description", "Price", "ServiceName", "ServiceType" },
                values: new object[,]
                {
                    { 1001, "Group training covering basic commands and good manners.", 250m, "Basic Obedience Training", "School" },
                    { 1002, "Advanced obedience, recall and off-leash training.", 350m, "Advanced Training", "School" },
                    { 1003, "Professional bathing, drying and coat brushing.", 45m, "Bath and Brush", "Salon" },
                    { 1004, "Complete grooming including bathing, brushing and nail care.", 80m, "Full Grooming", "Salon" },
                    { 1005, "Comfortable overnight accommodation with supervised care.", 45m, "Overnight Boarding", "Hotel" },
                    { 1006, "Weekend accommodation with supervised activities and daily exercise.", 85m, "Weekend Boarding", "Hotel" },
                    { 1007, "Individual consultation about canine nutrition and feeding.", 50m, "Dog Nutrition Consultation", "Misc" },
                    { 1008, "Practical first aid training for dog owners.", 65m, "Canine First Aid Workshop", "Misc" }
                });

            migrationBuilder.InsertData(
                table: "Dogs",
                columns: new[] { "Id", "Birthday", "Breed", "IsVip", "MicrochipId", "Name", "Notes", "OwnerId", "RegistrationDate" },
                values: new object[,]
                {
                    { 1001, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", true, "276098100300000", "Rex", "Demo dog registered at DogCenter.", 1001, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1002, new DateTime(2022, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300001", "Luna", "Demo dog registered at DogCenter.", 1002, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1003, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300002", "Bella", "Demo dog registered at DogCenter.", 1003, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1004, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300003", "Rocky", "Demo dog registered at DogCenter.", 1004, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1005, new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300004", "Charlie", "Demo dog registered at DogCenter.", 1005, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1006, new DateTime(2022, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300005", "Milo", "Demo dog registered at DogCenter.", 1006, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1007, new DateTime(2023, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", true, "276098100300006", "Nala", "Demo dog registered at DogCenter.", 1007, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1008, new DateTime(2024, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300007", "Bruno", "Demo dog registered at DogCenter.", 1008, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1009, new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300008", "Kira", "Demo dog registered at DogCenter.", 1009, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1010, new DateTime(2022, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300009", "Buddy", "Demo dog registered at DogCenter.", 1010, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1011, new DateTime(2023, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300010", "Zeus", "Demo dog registered at DogCenter.", 1011, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1012, new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300011", "Ruby", "Demo dog registered at DogCenter.", 1012, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1013, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", true, "276098100300012", "Oscar", "Demo dog registered at DogCenter.", 1013, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1014, new DateTime(2022, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300013", "Maya", "Demo dog registered at DogCenter.", 1014, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1015, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "German Shepherd", false, "276098100300014", "Leo", "Demo dog registered at DogCenter.", 1015, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1016, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Labrador Retriever", false, "276098100300015", "Max", "Demo dog registered at DogCenter.", 1016, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1017, new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Golden Retriever", false, "276098100300016", "Daisy", "Demo dog registered at DogCenter.", 1017, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1018, new DateTime(2022, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Border Collie", false, "276098100300017", "Cooper", "Demo dog registered at DogCenter.", 1018, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1019, new DateTime(2023, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beagle", true, "276098100300018", "Shadow", "Demo dog registered at DogCenter.", 1019, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1020, new DateTime(2024, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rottweiler", false, "276098100300019", "Teddy", "Demo dog registered at DogCenter.", 1020, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1021, new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Labrador Retriever", false, "276098100300020", "Nova", "Demo dog registered at DogCenter.", 1021, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1022, new DateTime(2022, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Golden Retriever", false, "276098100300021", "Simba", "Demo dog registered at DogCenter.", 1022, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1023, new DateTime(2023, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Border Collie", false, "276098100300022", "Bailey", "Demo dog registered at DogCenter.", 1023, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1024, new DateTime(2024, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beagle", false, "276098100300023", "Coco", "Demo dog registered at DogCenter.", 1024, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1025, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rottweiler", true, "276098100300024", "Finn", "Demo dog registered at DogCenter.", 1025, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1026, new DateTime(2022, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Labrador Retriever", false, "276098100300025", "Loki", "Demo dog registered at DogCenter.", 1001, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1027, new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Golden Retriever", false, "276098100300026", "Molly", "Demo dog registered at DogCenter.", 1002, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1028, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Border Collie", false, "276098100300027", "Archie", "Demo dog registered at DogCenter.", 1003, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1029, new DateTime(2021, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beagle", false, "276098100300028", "Zara", "Demo dog registered at DogCenter.", 1004, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1030, new DateTime(2022, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rottweiler", false, "276098100300029", "Toby", "Demo dog registered at DogCenter.", 1005, new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "MedicalRecords",
                columns: new[] { "Id", "Brand", "Date", "DogId", "Name", "NextDueDate", "Notes", "RecordType" },
                values: new object[,]
                {
                    { 1001, "Rabisin", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1001, "Rabies Vaccination", new DateTime(2029, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1002, null, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1002, "Annual Health Examination", new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1003, "Rabisin", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1003, "Rabies Vaccination", new DateTime(2029, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1004, null, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1004, "Annual Health Examination", new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1005, "Rabisin", new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1005, "Rabies Vaccination", new DateTime(2029, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1006, null, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1006, "Annual Health Examination", new DateTime(2027, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1007, "Rabisin", new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1007, "Rabies Vaccination", new DateTime(2029, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1008, null, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1008, "Annual Health Examination", new DateTime(2027, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1009, "Rabisin", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1009, "Rabies Vaccination", new DateTime(2029, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1010, null, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1010, "Annual Health Examination", new DateTime(2027, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1011, "Rabisin", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1011, "Rabies Vaccination", new DateTime(2029, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1012, null, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1012, "Annual Health Examination", new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1013, "Rabisin", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1013, "Rabies Vaccination", new DateTime(2029, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1014, null, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1014, "Annual Health Examination", new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1015, "Rabisin", new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1015, "Rabies Vaccination", new DateTime(2029, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1016, null, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1016, "Annual Health Examination", new DateTime(2027, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1017, "Rabisin", new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1017, "Rabies Vaccination", new DateTime(2029, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1018, null, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1018, "Annual Health Examination", new DateTime(2027, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1019, "Rabisin", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1019, "Rabies Vaccination", new DateTime(2029, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1020, null, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1020, "Annual Health Examination", new DateTime(2027, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1021, "Rabisin", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1021, "Rabies Vaccination", new DateTime(2029, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1022, null, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1022, "Annual Health Examination", new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1023, "Rabisin", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1023, "Rabies Vaccination", new DateTime(2029, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1024, null, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1024, "Annual Health Examination", new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1025, "Rabisin", new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1025, "Rabies Vaccination", new DateTime(2029, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1026, null, new DateTime(2026, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1026, "Annual Health Examination", new DateTime(2027, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1027, "Rabisin", new DateTime(2026, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1027, "Rabies Vaccination", new DateTime(2029, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1028, null, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1028, "Annual Health Examination", new DateTime(2027, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" },
                    { 1029, "Rabisin", new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1029, "Rabies Vaccination", new DateTime(2029, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Routine vaccination completed without complications.", "Vaccination" },
                    { 1030, null, new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1030, "Annual Health Examination", new DateTime(2027, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "General health examination completed. No significant abnormalities.", "Check-up" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "MedicalRecords",
                keyColumn: "Id",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1025);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1026);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1027);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1028);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1029);

            migrationBuilder.DeleteData(
                table: "Dogs",
                keyColumn: "Id",
                keyValue: 1030);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1018);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1019);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1020);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1021);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1022);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1023);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1024);

            migrationBuilder.DeleteData(
                table: "Owners",
                keyColumn: "Id",
                keyValue: 1025);
        }
    }
}
