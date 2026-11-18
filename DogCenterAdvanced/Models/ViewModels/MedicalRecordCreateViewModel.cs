using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DogCenterAdvanced.Models.ViewModels;

public class MedicalRecordCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Missing dog")]
    public int DogId { get; set; }

    [ValidateNever]
    public string DogName { get; set; } = string.Empty;

    [Required]
    public string RecordType { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Brand { get; set; }

    [DataType(DataType.Date)]
    public DateTime? NextDueDate { get; set; }

    public string? Notes { get; set; }
}

