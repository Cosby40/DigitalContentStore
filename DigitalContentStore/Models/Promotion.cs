using System.ComponentModel.DataAnnotations;

namespace DigitalContentStore.Models
{
    public class Promotion
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Promotion Image")]
        public string? ImagePath { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Discount Percentage")]
        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }

        [Display(Name = "Event Type")]
        public string? EventType { get; set; }

        [Display(Name = "Content")]
        public int? ContentId { get; set; }
        public Content? Content { get; set; }

        [Display(Name = "Content Creator")]
        public int? ContentCreatorId { get; set; }
        public ContentCreator? ContentCreator { get; set; }

        public bool IsActive => DateTime.Now >= StartDate && DateTime.Now <= EndDate;
    }
}
