using System.ComponentModel.DataAnnotations;

namespace DigitalContentStore.Models
{
    public class ContentCreator
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Specialty / Bio")]
        public string? Bio { get; set; }

        [Display(Name = "Profile Image")]
        public string? ImagePath { get; set; }

        [Display(Name = "User Id")]
        public string? UserId { get; set; }

        [Display(Name = "Date Registered")]
        public DateTime DateRegistered { get; set; } = DateTime.Now;

        public ICollection<Content> Contents { get; set; } = new List<Content>();

        public string FullName => $"{FirstName} {LastName}";
    }
}
