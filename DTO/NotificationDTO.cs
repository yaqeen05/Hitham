namespace Hitham.DTO
{
	public class NotificationDTO
	{
	
    public long NotificationId { get; set; }
    public long SenderId { get; set; }
    public long ReceiverId { get; set; }
    public long? CourseId { get; set; }
    public byte Type { get; set; }
    public string MessageContent { get; set; }
    public string? ImageUrl { get; set; }
	public string? IconCode { get; set; }
	public string? Title { get; set; }
	public bool IsRead { get; set; }
    public DateTime CDate { get; set; }
    public long? JRID { get; set; }
    public string SenderName { get; set; }


	}
}