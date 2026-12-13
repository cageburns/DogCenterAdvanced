namespace DogCenterAdvanced.Models.ViewModels
{
    public class ServiceDetailsViewModel
    {
        public int Id { get; set; }

        public string ServiceName { get; set; } = null!;

        public string ServiceType { get; set; } = null!;

        public decimal Price { get; set; }

        public int? DurationMinutes { get; set; }

        public int? Capacity { get; set; }

        public string Description { get; set; } = null!;

        public bool IsArchived { get; set; }
    }
}