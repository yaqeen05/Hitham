using System.ComponentModel.DataAnnotations.Schema;

namespace Hitham.Models.Teacher
{
    public class StudentMarkVM
    {
        [NotMapped]
        public int Id { get; set; }
        public long? SCID { get; set; }

        public long? CEID { get; set; }

        public string? StudentName { get; set; }
        public string? IP { get; set; } 
        public DateTime? TakeInDate { get; set; }
        public float? stMark { get; set; }
        public float? Total { get; set; }
        public float? FinalMark { get; set; }
    }
}