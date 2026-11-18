using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabCanvas.Model
{
    public class LineItem
    {
        [Key]
        public int LineItemID { get; set; }

        [Required(ErrorMessage ="Item name is required")]
        [StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 10000.00, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        [Required]
        public int BillId { get; set; }

        [ForeignKey("BillId")]
        public Bill? Bill { get; set; }
    }
}
