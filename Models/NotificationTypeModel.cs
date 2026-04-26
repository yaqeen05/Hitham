using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public class NotificationTypeModel
    {

        [Key]
        [HiddenInput]
        [Display(Name = "Id")]
        public byte Id { get; set; }


        [Required(ErrorMessage = "Title is Required")]
        [Display(Name = "Title")]
        [StringLength(20)]
        public string? Title { get; set; }


        [Required(ErrorMessage = "Icon Code is Required")]
        [Display(Name = "Icon Code")]
        [StringLength(200)]
        public string? IconCode { get; set; }

    }


    public enum NotificationType : byte
    {
        joinRequest = 1,
        Accept = 2,
        Exam = 3,
        HomeWork = 4
    }
}