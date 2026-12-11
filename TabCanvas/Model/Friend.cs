using System.ComponentModel.DataAnnotations;

namespace TabCanvas.Model
{
    public class Friend
    {
        public int Id { get; set; }

        [Required]
        public string OwnerUserId { get; set; } = string.Empty;

        [Required]
        public string FriendUserId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;
    }
}