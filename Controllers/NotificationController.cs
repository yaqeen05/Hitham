using System.Data;
using Hitham.Areas.Student.Models;
using Hitham.Data;
using Hitham.DTO;
using Hitham.Models;
using Hitham.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hitham.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly ApplicationDBContext db;
        private readonly UserManager<UserModel> userManager;
        private readonly ILogger<NotificationController> _logger;
		private readonly NotificationService notificationService;

		public NotificationController(ApplicationDBContext db, UserManager<UserModel> userManager, ILogger<NotificationController> logger , NotificationService notificationService)
        {
            this.db = db;
            this.userManager = userManager;
            this._logger = logger;
			this.notificationService = notificationService;
		}


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserNotifications(long userId, int pageNumber = 1, int pageSize = 6, string? searchTerm = null, int? type = null, bool ? isRead = null)
        {
            try
            {
                var user = await db.Users.FindAsync(userId);

                if (user == null)
                {
                    _logger.LogError("the User Not Found {userId}  !!!", userId);
                    return NotFound("User not found");
                }
                var query = db.tblNotifications.Where(n => n.ReceiverId == userId);

                if (type.HasValue)
                    query = query.Where(n => n.Type == type.Value);

                if (isRead.HasValue)
                    query = query.Where(n => n.IsRead == isRead.Value);

                if (!string.IsNullOrEmpty(searchTerm))
                    query = query.Where(n => n.MessageContent.Contains(searchTerm));


                var totalCount = await query.CountAsync();

                var notificationsData = await query
                    .OrderByDescending(n => n.CDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(n => new NotificationDTO
                    {
                        NotificationId = n.NotificationId,
                        MessageContent = n.MessageContent,
                        SenderId = n.SenderId,
                        ReceiverId = n.ReceiverId,
						Type = n.Type,
                        IsRead = n.IsRead,
                        ImageUrl = db.tblUsers.Where(u => u.Id == n.SenderId).Select(u => u.Imageurl).FirstOrDefault(),
                        IconCode = db.tblNotificationTypeModels.Where(nt=> nt.Id == n.Type).Select(nt=> nt.IconCode).FirstOrDefault(),
						Title = db.tblNotificationTypeModels.Where(nt => nt.Id == n.Type).Select(nt => nt.Title).FirstOrDefault(),
						CourseId = n.CourseId,
                        CDate = n.CDate,
                        JRID = (long?)null,
                        SenderName = db.tblUsers.Where(u => u.Id == n.SenderId).Select(u => u.Fullname).FirstOrDefault()
					})
                    .ToListAsync();


                var isTeacher = await userManager.IsInRoleAsync(user, "Teacher");

                var notifications = new List<NotificationDTO>();

                foreach (var notif in notificationsData)
                {
                    long? jrid = null;

                    if (isTeacher && notif.Type == 1)
                    {
                        var joinReq = await db.tblJoinRequests
                            .Where(j => j.StudentId == notif.SenderId && j.CourseId == notif.CourseId)
                            .OrderByDescending(j => j.Cdate)
                            .FirstOrDefaultAsync();

                        if (joinReq != null)
                            jrid = joinReq.JRID;
                    }

                    notifications.Add(new NotificationDTO
                    {
                        NotificationId = notif.NotificationId,
                        MessageContent = notif.MessageContent,
						Type = notif.Type,
                        IsRead = notif.IsRead,
                        ImageUrl = notif.ImageUrl,
                        CourseId = notif.CourseId,
                        IconCode = notif.IconCode , 
                        Title = notif.Title,
                        CDate = notif.CDate,
                        JRID = jrid,
                        SenderId = notif.SenderId,
                        ReceiverId = notif.ReceiverId,
                        SenderName =  notif.SenderName
                    });
                }

				_logger.LogInformation("Fetching notifications for userId: {UserId}, Page: {PageNumber}, Size: {PageSize}", userId, pageNumber, pageSize);
				return Ok(new { notifications, totalCount });

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error occurred while fetching notifications for userId: {UserId}", userId);

                return BadRequest(ex.Message);
            }
        }


		//[HttpGet("user/{userId}")]
		//public async Task<IActionResult> GetUserNotifications(long userId,int pageNumber = 1,int pageSize = 5
		//          ,string? searchTerm = null,int? type = null,int? isRead = null,DateTime? dateFrom = null,DateTime? dateTo = null)
		//{
		//	try
		//	{
		//		var query = db.tblNotifications.Where(n => n.ReceiverId == userId);

		//		if (type.HasValue)
		//			query = query.Where(n => n.Type == type.Value);

		//		if (isRead.HasValue)
		//			query = query.Where(n => n.IsRead == isRead.Value);

		//		if (!string.IsNullOrEmpty(searchTerm))
		//			query = query.Where(n => n.MessageContent.Contains(searchTerm));

		//		if (dateFrom.HasValue)
		//			query = query.Where(n => n.CDate >= dateFrom.Value);

		//		if (dateTo.HasValue)
		//			query = query.Where(n => n.CDate <= dateTo.Value);

		//		var totalCount = await query.CountAsync();

		//		var notifications = await query
		//			.OrderByDescending(n => n.CDate)
		//			.Skip((pageNumber - 1) * pageSize)
		//			.Take(pageSize)
		//			.ToListAsync();			

		//		return Ok(new { notifications, totalCount });
		//	}
		//	catch (Exception ex) 
		//	{ 
		//		return BadRequest(ex.Message);
		//	}

		//}

		[HttpGet("types/used-by-user/{userId}")]
		public async Task<IActionResult> GetUsedNotificationTypesByUser(long userId)
		{
			var usedTypeIds = await db.tblNotifications
				.Where(n => n.ReceiverId == userId)
				.Select(n => n.Type)
				.Distinct()
				.ToListAsync();

			var types = await db.tblNotificationTypeModels
				.Where(t => usedTypeIds.Contains(t.Id))
				.Select(t => new
				{
					t.Id,
					t.Title,
					t.IconCode
				})
				.ToListAsync();

			return Ok(types);
		}

		[HttpPost("mark-all-read/{userId}")]
        public async Task<IActionResult> MarkAllAsRead(long userId)
        {
           await   notificationService.MarkAllAsReadAsync(userId);
            return Ok(new { message = "All notifications marked as read" });
        }


        [HttpGet("Unreadnotiy/{userId}")]
        public async Task<IActionResult> GetUnreadNotifications(long userId)
        {
            try
            {
                var user = await db.Users.FindAsync(userId);
                if (user == null)
                    return NotFound("User not found");

                var isTeacher = await userManager.IsInRoleAsync(user, "Teacher");

                var rawNotifications = await db.tblNotifications
                    .Where(n => n.ReceiverId == userId && n.IsRead == false)
                    .OrderByDescending(n => n.CDate)
                    .ToListAsync();

                var notifications = new List<NotificationDTO>();

                foreach (var notif in rawNotifications)
                {
                    long? jrid = null;

                    if (isTeacher && notif.Type == 1)
                    {
                        var joinReq = await db.tblJoinRequests
                            .Where(j => j.StudentId == notif.SenderId && j.CourseId == notif.CourseId)
                            .OrderByDescending(j => j.Cdate)
                            .FirstOrDefaultAsync();

                        if (joinReq != null)
                            jrid = joinReq.JRID;
                    }

                    notifications.Add(new NotificationDTO
                    {
                        NotificationId = notif.NotificationId,
                        MessageContent = notif.MessageContent,
                        SenderId = notif.SenderId,
                        ReceiverId = notif.ReceiverId,
                        Type = notif.Type,
                        IsRead = notif.IsRead,
						IconCode = db.tblNotificationTypeModels.Where(nt => nt.Id == notif.Type).Select(nt => nt.IconCode).FirstOrDefault(),
						Title = db.tblNotificationTypeModels.Where(nt => nt.Id == notif.Type).Select(nt => nt.Title).FirstOrDefault(),
						ImageUrl = db.tblUsers.Where(u => u.Id == notif.SenderId).Select(u => u.Imageurl).FirstOrDefault(),
                        CourseId = notif.CourseId,
                        CDate = notif.CDate,
                        JRID = jrid ,
						SenderName = db.tblUsers.Where(u => u.Id == notif.SenderId).Select(u => u.Fullname).FirstOrDefault()

					});
                }
                _logger.LogInformation("Fetching all UnRead notifications for userId: {UserId}", userId);

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching UnRead notifications for userId: {UserId}", userId);

                return BadRequest(ex.Message);
            }
        }


		[HttpGet("UnreadCount/{userId}")]
		public async Task<IActionResult> GetUnreadNotificationCount(long userId)
		{
			try
			{
				var userExists = await db.Users.AnyAsync(u => u.Id == userId);
				if (!userExists)
					return NotFound("User not found");

				var count = await db.tblNotifications
					.Where(n => n.ReceiverId == userId && n.IsRead == false)
					.CountAsync();

				return Ok(count); 
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error getting unread notification count for userId: {UserId}", userId);
				return BadRequest("Error occurred while fetching unread count.");
			}
		}






        [HttpPost("mark-read/{id}")]
        public async Task<IActionResult> MarkAsRead(long id)
        {

            await  notificationService.MarkAsReadAsync(id);

            _logger.LogInformation("Marking notification {NotificationId} as read", id);

            return Ok();

        }

        [HttpPost("mark-unread/{id}")]
        public async Task<IActionResult> MarkAsUnRead(long id)
        {

          await   notificationService.MarkAsUnReadAsync(id);
            return Ok();

        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> delete(long id)
        {
      
            await  notificationService.DeleteNotificationAsync(id);
            return Ok();
        }



		[HttpPost("send")]
		public async Task<IActionResult> SendNotification(NotificationDTO notificationDTO)
		{
			var notiyf = new NotificationsModel { ReceiverId = notificationDTO.ReceiverId, SenderId = notificationDTO.SenderId, CourseId = notificationDTO.CourseId, Type = notificationDTO.Type, MessageContent = notificationDTO.MessageContent, IsRead = false, CDate = DateTime.Now };

			db.tblNotifications.Add(notiyf);

			await db.SaveChangesAsync();

			return Ok(new { Message = "Notification sent successfully " });

		}

	}
}