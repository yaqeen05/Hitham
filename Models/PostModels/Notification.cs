using System.ComponentModel.DataAnnotations;

namespace Hitham.Models.PostModels
{
    public class Notification
    {
        public int Id { get; set; }
        public long from { get; set; }
        public long to { get; set; }
        [MaxLength(200)]
        public string? Message { get; set; }
        public string imageurl { get; set; }
        public byte? status { get; set; } = 0;

    }
}
