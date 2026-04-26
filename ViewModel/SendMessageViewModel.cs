using System.ComponentModel.DataAnnotations;

namespace Hitham.ViewModel
{
    public class SendMessageViewModel
    {
        public int CourseId { get; set; }

        [Display(Name = "نوع الرسالة")]
        public string MessageType { get; set; } // SMS, WhatsApp, Telegram

        [Display(Name = "نص الرسالة")]
        [Required]
        public string MessageContent { get; set; }

        [Display(Name = "الطلاب المستهدفون")]
        public List<StudentMessageInfo> Users { get; set; }

        public List<string> SelectedPhones { get; set; } // أرقام الهواتف المُختارة
    }

    public class StudentMessageInfo
    {
        public string Name { get; set; }
        //public string Phone { get; set; }
        public string Email { get; set; }
        public string ImageUrl { get; set; } // URL للصورة
        public string? TelegramChatId { get; set; }

    }

}
