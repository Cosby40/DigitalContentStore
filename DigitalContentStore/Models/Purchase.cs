using System.ComponentModel.DataAnnotations;

namespace DigitalContentStore.Models
{
    public class Purchase
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Learner")]
        public int LearnerId { get; set; }
        public Learner? Learner { get; set; }

        [Required]
        [Display(Name = "Content")]
        public int ContentId { get; set; }
        public Content? Content { get; set; }

        [Display(Name = "Purchase Date")]
        public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [DataType(DataType.Currency)]
        [DisplayFormat(DataFormatString = "R {0:N2}")]
        [Display(Name = "Amount Paid")]
        public decimal AmountPaid { get; set; }

        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; } = "Completed"; // Simulated
    }
}
