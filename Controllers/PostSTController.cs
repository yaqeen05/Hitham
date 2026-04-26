using Hitham.Data;
using Hitham.Models;
using Hitham.Models.PostModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hitham.Controllers
{
    [Authorize(Roles = "Student,Teacher")]
    public class PostSTController : Controller
    {
        private readonly ApplicationDBContext context;
        private readonly UserManager<UserModel> userManager;
        private readonly IWebHostEnvironment env;

        private readonly ILogger<PostSTController> _logger;

        public PostSTController(ApplicationDBContext context, UserManager<UserModel> userManager, IWebHostEnvironment env, ILogger<PostSTController> logger)
        {
            this.context = context;
            this.userManager = userManager;
            this.env = env;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetPostById(int id)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                _logger.LogWarning("Anonymous user tried to access GetPostById with id={PostId}", id);
                return Unauthorized();
            }

            var post = context.tblPostModels
                .Include(c => c.Course)
                .Include(c => c.Comments)!
                .ThenInclude(c => c.User)!
                .Include(r => r.ReplayModels)!
                .ThenInclude(r => r.User)
                .Include(f => f.FilesModel)
                .FirstOrDefault(p => p.Id == id);

            if (post == null)
            {
                _logger.LogWarning("Post with id={PostId} not found.", id);
                return NotFound();
            }

            var HW = context.tblHomworks.Include(f => f.FileHWs).FirstOrDefault(item => item.StudentID == user.Id && item.postId == post.Id);
            if (post.LastDuration.HasValue && post?.LastDuration.Value < DateTime.Now && HW is not null && HW.FileHWs is not null && HW.Satus == false && HW.FileHWs.Count() > 0)
            {
                foreach (var file in HW.FileHWs)
                {
                    string filePaths = Path.Combine(env.WebRootPath, file.FilePath!.TrimStart('/'));
                    if (System.IO.File.Exists(filePaths))
                    {
                        System.IO.File.Delete(filePaths);
                    }
                }
                context.RemoveRange(HW.FileHWs);
                context.SaveChanges();
            }
            _logger.LogInformation("User {UserId} retrieved post {PostId} details.", user.Id, id);

            var comments = post.Comments!.Select(c => new
            {
                id = c.Id,
                description = c.Description,
                userId = c.userId,
                userName = c.User.Fullname,
                userImage = c.User.Imageurl,
                cDate = c.CDate
            });

            var replays = post.ReplayModels!.Select(r => new
            {
                id = r.Id,
                commentId = r.CommentId,
                description = r.Description,
                userId = r.userId,
                userName = r.User!.Fullname,
                userImage = r.User.Imageurl,
                cDate = r.CDate
            });

            return Json(new
            {
                postid = post.Id,
                title = post.Tilte,
                content = post.Description,
                videoId = post.youtubeLink,
                files = post.FilesModel,
                comment = comments,
                Replay = replays,
                currenuserid = user.Id,
                posttype = post.IsHomeWork,
                lastduration = post.LastDuration,
                coursecode = post.Course!.CourseCode,
                finshhome = HW,
                courseid = post.CourseId,
            });
        }

        public IActionResult DownloadFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                _logger.LogWarning("DownloadFile called with empty or null filePath.");
                return BadRequest();
            }

            filePath = filePath.TrimStart('/');

            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), env.WebRootPath, filePath);

            if (!System.IO.File.Exists(fullPath))
            {
                _logger.LogWarning("File not found for DownloadFile: {FilePath}", fullPath);
                return NotFound();
            }

            var contentType = "application/octet-stream";
            var fileName = Path.GetFileName(fullPath);

            _logger.LogInformation("File {FileName} downloaded.", fileName);

            return File(System.IO.File.ReadAllBytes(fullPath), contentType, fileName);
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(string Description, int postId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                _logger.LogWarning("Anonymous user tried to create comment on post {PostId}", postId);
                return Unauthorized();
            }

            try
            {
                var results = context.tblPostModels.FirstOrDefault(p => p.Id == postId);
                if (results == null)
                {
                    _logger.LogWarning("Post {PostId} not found when creating comment.", postId);
                    throw new Exception("Post not found");
                }

                var comment = new CommentModel()
                {
                    CDate = DateTime.Now,
                    Description = Description,
                    PostId = postId,
                    userId = user.Id,
                };

                await context.tblCommentModels.AddAsync(comment);
                await context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} created a comment {CommentId} on post {PostId}.", user.Id, comment.Id, postId);

                return Json(new { Message = true, imageurl = user.Imageurl, commentid = comment.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred when user {UserId} tried to create comment on post {PostId}.", user.Id, postId);
                return Json(new { Message = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateReplay(string Description, int commentId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                _logger.LogWarning("Anonymous user tried to create replay on comment {CommentId}.", commentId);
                return Unauthorized();
            }

            try
            {
                var results = context.tblCommentModels.FirstOrDefault(p => p.Id == commentId);
                if (results == null)
                {
                    _logger.LogWarning("Comment {CommentId} not found when creating replay.", commentId);
                    throw new Exception("Comment not found");
                }

                var replay = new ReplayModel()
                {
                    CDate = DateTime.Now,
                    Description = Description,
                    CommentId = commentId,
                    postId = results.PostId,
                    userId = user.Id,
                };

                await context.tblReplayModel.AddAsync(replay);
                await context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} created replay on comment {CommentId}.", user.Id, commentId);

                return Json(new
                {
                    Message = true,
                    imageurl = user.Imageurl,
                    fullname = user.Fullname
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred when user {UserId} tried to create replay on comment {CommentId}.", user.Id, commentId);
                return Json(new { Message = false });
            }
        }

    }
}
