using System.ComponentModel.DataAnnotations;

namespace TabCanvas.Model
{
    public class NudgeLog
    {
        public int Id { get; set; }

        public int ParticipantAllocationId { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [StringLength(200)]
        public string Note { get; set; } = "Payment reminder sent";
    }
}
