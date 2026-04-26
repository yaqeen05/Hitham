using Hitham.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Areas.Student.Models
{
    public class NotificationsModel
    {

        [Key]
        public long NotificationId { get; set; }

        [Required]
        public long SenderId { get; set; }

        [Required]
        public long ReceiverId { get; set; }

        public long? CourseId { get; set; }

        [Required]
        public byte Type { get; set; }             // notification type  (طلب انضمام =1
                                                   // ، 2=قبول،

        // 3 =اختبار..)
        [Required]
        [Display(Name = "Message")]
        [MaxLength(500)]
        public string? MessageContent { get; set; }

        public bool IsRead { get; set; }

        [Display(Name = "Date Created")]
        public DateTime CDate { get; set; } = DateTime.Now;


        [ForeignKey(nameof(Type))]
        public NotificationTypeModel? NotificationTypeModel { get; set; }



    }

}