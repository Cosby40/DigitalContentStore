using System.ComponentModel.DataAnnotations;

namespace DigitalContentStore.Models
{
    public class Content
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "R {0:N2}")]
        public decimal Price { get; set; }

        [Display(Name = "Content Type")]
        public string ContentType { get; set; } = string.Empty; // Course, Podcast, Tutorial, etc.

        [Display(Name = "Preview Image")]
        public string? ImagePath { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Content Creator")]
        public int ContentCreatorId { get; set; }

        public ContentCreator? ContentCreator { get; set; }

        public bool IsFeatured { get; set; } = false;
    }
}
