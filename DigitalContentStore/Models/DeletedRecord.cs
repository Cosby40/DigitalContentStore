using System.ComponentModel.DataAnnotations;

namespace DigitalContentStore.Models
{
    public class DeletedRecord
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Record Type")]
        public string RecordType { get; set; } = string.Empty; // Learner, ContentCreator

        [Required]
        [Display(Name = "Record Details")]
        public string RecordDetails { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Deleted By")]
        public string DeletedBy { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Deleted By Role")]
        public string DeletedByRole { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Date Deleted")]
        public DateTime DateDeleted { get; set; } = DateTime.Now;

        [Display(Name = "Original Record Id")]
        public int OriginalRecordId { get; set; }
    }
}
