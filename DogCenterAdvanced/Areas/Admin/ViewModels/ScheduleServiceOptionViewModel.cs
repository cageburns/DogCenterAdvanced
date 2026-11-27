namespace DogCenterAdvanced.Areas.Admin.ViewModels
{
    public class ScheduleServiceOptionViewModel
    {
        public int Id { get; set; }

        public string ServiceName { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Capacity { get; set; }
    }
}