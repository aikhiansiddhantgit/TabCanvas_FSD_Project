using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TabCanvas.Data;

namespace TabCanvas.Model
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        [Required(ErrorMessage ="Bill title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TaxPercentage { get; set; } = 9.00m;

        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal ServiceChargePercentage { get; set; } = 10.00m;


        [Required]
        public string Status { get; set; } = "Open";

        public string CreatorUserID { get; set; } = string.Empty;

        [ForeignKey("CreatorUserID")]
        public ApplicationUser CreatorUser{ get; set; }

        public ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();

    }
}
