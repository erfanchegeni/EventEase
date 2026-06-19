// Models/RegistrationModel.cs
using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public class RegistrationModel
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format.")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Please select an event.")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid event.")]
    public int SelectedEventId { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.Now;
}