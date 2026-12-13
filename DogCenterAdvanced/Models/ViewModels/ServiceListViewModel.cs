namespace DogCenterAdvanced.Models.ViewModels
{
    public class ServiceListViewModel
    {
        public int Id { get; set; }

        public string ServiceName { get; set; } = null!;

        public string ServiceType { get; set; } = null!;

        public bool IsArchived { get; set; }

    }
}