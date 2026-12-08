using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using DogCenterAdvanced.Common;

namespace DogCenterAdvanced.Models.Entities;

public class Owner
{
    public int Id { get; set; }

    [Required]
    [MaxLength(ValidationConstants.ShortTextMaxLength)]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(ValidationConstants.ShortTextMaxLength)]
    public string LastName { get; set; } = null!;

    [Required]
    [MaxLength(ValidationConstants.PhoneNumberMaxLength)]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    [MaxLength(ValidationConstants.StandardTextMaxLength)]
    public string Email { get; set; } = null!;


    public string? IdentityUserId { get; set; }

    public IdentityUser? IdentityUser { get; set; }

    public ICollection<Dog> Dogs { get; set; } = new List<Dog>();

    [MaxLength(ValidationConstants.LongTextMaxLength)]
    public string? Notes { get; set; }

    public bool IsArchived { get; set; } = false;
}