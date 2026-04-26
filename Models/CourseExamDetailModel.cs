using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public partial class CourseExamDetailModel
    {
        public int Id { get; set; }
        public long? CEID { get; set; }

        [StringLength(20, ErrorMessage = "The length must be between 0 and 20.")]
        public string? Type { get; set; }
        public int? Qcount { get; set; }

        //public virtual CourseExamModel? Ce { get; set; }
    }
}
