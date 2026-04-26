using Hitham.Areas.Student.Models;
using Hitham.Data;
using Hitham.DTO;
using Hitham.Models.PostModels;
using Microsoft.EntityFrameworkCore;

namespace Hitham.Services
{
	public class NotificationService
	{
		private readonly ApplicationDBContext context;

		public ILogger<NotificationService> logger { get; }

		public NotificationService(ApplicationDBContext context , ILogger<NotificationService> logger)
		{
			this.context = context;
			this.logger = logger;
		}



		public async Task AddNotificationAsync(NotificationDTO dto)
		{
			try
			{
				var notification = new NotificationsModel
				{
					SenderId = dto.SenderId,
					ReceiverId = dto.ReceiverId,
					CourseId = dto.CourseId,
					Type = dto.Type,
					MessageContent = dto.MessageContent,
					IsRead = false,
					CDate = DateTime.Now
				};

				context.tblNotifications.Add(notification);
				await context.SaveChangesAsync();
				//logger.LogInformation("Notification added: ReceiverId={ReceiverId}, Type={Type}", dto.ReceiverId, dto.Type);
			}
			catch (Exception ex) {

				logger.LogError(ex, "Error while adding notification to ReceiverId ={ReceiverId}", dto.ReceiverId);
				throw;
			}

		}

		public async Task MarkAsReadAsync(long notificationId)
		{
			var notif = await context.tblNotifications.FindAsync(notificationId);
			if (notif != null && notif.IsRead == false)
			{
				notif.IsRead = true;
				await context.SaveChangesAsync();
				//logger.LogInformation("Marking notification {NotificationId} as read ", notificationId);

			}
		}

		public async Task MarkAsUnReadAsync(long notificationId)
		{
			var notif = await context.tblNotifications.FindAsync(notificationId);
			if (notif != null && notif.IsRead == true)
			{
				notif.IsRead = false;
				await context.SaveChangesAsync();
				//logger.LogInformation("Marking notification {notificationId} as UnRead ", notificationId);

			}
		}


		public async Task MarkAllAsReadAsync(long userId)
		{
			var notifications = await context.tblNotifications
				.Where(n => n.ReceiverId == userId && n.IsRead == false)
				.ToListAsync();

			foreach (var notif in notifications)
				notif.IsRead = true;

			await context.SaveChangesAsync();
			//logger.LogInformation("Marking notification All read");
		}

		public async Task DeleteNotificationAsync(long id)
		{
			try
			{
				var notif = await context.tblNotifications.FindAsync(id);
				if (notif != null)
				{
					context.tblNotifications.Remove(notif);
					await context.SaveChangesAsync();

					//logger.LogInformation("Deleted notification with ID : {notificationId}", id);
				}
			
			}catch(Exception er)
			{
				logger.LogWarning("Attempted to delete non-existing notification with ID:{notificationId}", id);
			}
		}

		public async Task<int> GetUnreadCountAsync(long userId)
		{
			return await context.tblNotifications
				.CountAsync(n => n.ReceiverId == userId && n.IsRead == false);
		}

	}
}
