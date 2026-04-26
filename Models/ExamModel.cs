using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Hitham.Models
{
    public partial class ExamModel
    {
        public ExamModel()
        {
            tblExamdetails = new HashSet<ExamdetailModel>();
        }

        public long Id { get; set; }
        public long? SCID { get; set; }
        public DateTime? Startdate { get; set; }
        public float? Totalmark { get; set; }
        public float? StudentMark { get; set; }
        public DateTime? Finishdate { get; set; }

        public int? ExtraTime { get; set; }

		public int? Duration { get; set; }
        public long? CEID { get; set; }
        public DateTime? LastAccess { get; set; }

        [StringLength(20, ErrorMessage = "The length must be between 0 and 20.")]
        public string? Ip { get; set; }

        public virtual StudentCourseModel? StudentCourse { get; set; }
        public virtual ICollection<ExamdetailModel> tblExamdetails { get; set; }
    }
}
