namespace Hitham.DTO
{
    public class BulkRequestDataRequest
    {
        public List<BulkRequestDTO> selectedData { get; set; }
        public byte statusID { get; set; }
    }
    public class BulkRequestDTO
    {
        public long StudentId { get; set; }
        public long JRID { get; set; }
        public long CourseId { get; set; }
    }
}
