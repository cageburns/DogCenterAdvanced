namespace DogCenterAdvanced.Models.ViewModels;
public class MedicalRecordListViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    public bool IsArchived { get; set; }
}
