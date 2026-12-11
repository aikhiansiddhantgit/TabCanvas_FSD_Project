using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TabCanvas.Model
{
    public class ParticipantAllocation
    {
        public int Id { get; set; }

        public int BillId { get; set; }

        public int? LineItemId { get; set; }

        public string? FriendUserId { get; set; }
        public string? FriendEmailId { get; set; }

        [Required]
        [StringLength(100)]
        public string ParticipantName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal AllocatedAmount { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? PaidDate { get; set; }

        public List<NudgeLog> NudgeLogs { get; set; } = [];
    }
}