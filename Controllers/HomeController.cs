using Hitham.Data;
using Hitham.Models;
using Hitham.Utility;
using Hitham.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Hitham.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDBContext context;
        private readonly UserManager<UserModel> userManager;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly ILogger<HomeController> _logger;

        public SignInManager<UserModel> signInManager { get; }

        public HomeController(ApplicationDBContext context, UserManager<UserModel> userManager, SignInManager<UserModel> signInManager, IWebHostEnvironment webHostEnvironment, ILogger<HomeController> logger)
        {
            this.context = context;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.webHostEnvironment = webHostEnvironment;
            _logger = logger;

        }

        public async Task<IActionResult> Login()
        {
            var results = await userManager.GetUserAsync(User);

            _logger.LogInformation("User {FullName} logged in.", results?.Fullname);
            TempData["success"] = $"Welcome {results!.Fullname}";

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            if (user != null)
            {
                if (user.UserGroupId == 1)
                {
                    _logger.LogInformation("Redirecting user {UserId} to login page because UserGroupId is 1.", user.Id);
                    return RedirectToAction("Login", "Account");
                }
                _logger.LogInformation("User {UserId} accessed Home/Index page.", user.Id);
            }
            else
            {
                _logger.LogInformation("Anonymous user accessed Home/Index page.");
            }
            return View();
        }

        public async Task<IActionResult> Contact()
        {
            _logger.LogInformation("Contact page accessed.");
            return View();
        }

        public async Task<IActionResult> Trainers()
        {
            _logger.LogInformation("Trainers page accessed.");
            return View();
        }

        public async Task<IActionResult> about()
        {
            _logger.LogInformation("About page accessed.");
            return View();
        }

        public async Task<IActionResult> Events()
        {
            _logger.LogInformation("Events page accessed.");
            return View();
        }

        [Authorize]
        [Authorize(Roles = "Student,Teacher")]
        public IActionResult EditProfile()
        {
            var editProfile = new EditProfileVM();
            returnList(editProfile);
            _logger.LogInformation("User accessed EditProfile GET page.");
            return View(editProfile);
        }

        [Authorize]
        [Authorize(Roles = "Student,Teacher")]
        [HttpPost]
        public async Task<IActionResult> EditProfile(EditProfileVM model)
        {
            _logger.LogInformation("User started EditProfile POST with data: FullName={FullName}, RegionId={RegionId}", model.FullName, model.RegoinId);

            if (model.Dob == null || model.Dob.Value.Year < 1920)
            {
                ModelState.AddModelError("Dob", "Date of birth should be after January 1st, 1920.");
                returnList(model);
                _logger.LogWarning("User submitted invalid DOB: {DOB}", model.Dob);
                return View(model);
            }

            DateTime tenYearsAgo = DateTime.Now.AddYears(-10);
            if (!(model.Dob <= tenYearsAgo))
            {
                ModelState.AddModelError("Dob", "Should be greater than 10 years");
                returnList(model);
                _logger.LogWarning("User submitted DOB less than 10 years ago: {DOB}", model.Dob);
                return View(model);
            }

            if (ModelState.IsValid)
            {
                var user = await userManager.GetUserAsync(User);
                user.RegionId = model.RegoinId;
                user.Fullname = model.FullName;
                user.Dob = model.Dob;
                user.PhoneNumber = model.PhoneNumber;
                if (user.UserGroupId == 2)
                {
                    user.CertficateId = model.CertificateId;
                }
                await userManager.UpdateAsync(user);
                await signInManager.RefreshSignInAsync(user);

                _logger.LogInformation("User {UserId} successfully updated profile.", user.Id);

                return RedirectToAction("EditProfile", "Home");
            }

            returnList(model);
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> ChangePassword(EditProfileVM model)
        {
            var user = await userManager.GetUserAsync(User);
            if (user != null)
            {
                var results = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (results.Succeeded)
                {
                    await signInManager.RefreshSignInAsync(user);
                    _logger.LogInformation("User {UserId} changed password successfully.", user.Id);
                    return RedirectToAction("EditProfile", "Home");
                }
                else
                {
                    _logger.LogWarning("User {UserId} failed to change password. Errors: {Errors}", user.Id, string.Join(", ", results.Errors.Select(e => e.Description)));
                }
            }
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> ChangeImage(EditProfileVM model)
        {
            if (model.ImageUrl != null && model.ImageUrl.Length > 0)
            {
                string subFolderPath = ConstantVals.ImagesContrains.UsersFolderPath;
                
                
                if (model.ImageUrl.Length > ConstantVals.ImagesContrains.ImgSize * 1024 * 1024)
                {
                    ModelState.AddModelError("", $"File size exceeds the {ConstantVals.ImagesContrains.ImgSize}MB limit.");
                    _logger.LogWarning("User attempted to upload an image exceeding size limit.");
                    return View(model);
                }
                if (!ConstantVals.ImagesContrains.allowfileExtension.Contains(Path.GetExtension(model.ImageUrl.FileName).ToLower()))
                {
                    ModelState.AddModelError("", "Invalid file extension.");
                    _logger.LogWarning("User attempted to upload an invalid image file type.");
                    return View(model);
                }

                string FileName = ConstantVals.ImagesContrains.GetUserImageName(User.FindFirstValue(ClaimTypes.NameIdentifier), model.ImageUrl.FileName); //Guid.NewGuid() + Path.GetExtension(model.ImageUrl.FileName);

                //try
                //{
                    
                    string physicalImage = webHostEnvironment.WebRootPath + subFolderPath + FileName;
                    using (var stream = new FileStream(physicalImage, FileMode.Create))
                    {
                        await model.ImageUrl.CopyToAsync(stream);
                    }
                    
                //}catch(Exception er)
                //{
                //    _logger.LogError("Error while upload user profile image"); 
                //}

                var user = await userManager.GetUserAsync(User);
                if (!string.IsNullOrEmpty(user.Imageurl))
                {
                    string filePath = Path.Combine(webHostEnvironment.WebRootPath, subFolderPath+user.Imageurl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                        _logger.LogInformation("Deleted old image file for user {UserId}", user.Id);
                    }
                }
                user.Imageurl = FileName;// "/" + subFolderPath + "/" + FileName;
                await userManager.UpdateAsync(user);

                _logger.LogInformation("User {UserId} changed profile image to {FileName}", user.Id, FileName);

                return RedirectToAction("EditProfile", "Home");
            }

            ModelState.AddModelError("ImageUrl", "Please upload a valid image.");
            _logger.LogWarning("User submitted invalid image upload.");
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "Student,Teacher")]
        public async Task<IActionResult> RemoveImage()
        {
            var user = await userManager.GetUserAsync(User);
            if (!string.IsNullOrEmpty(user!.Imageurl))
            {
                string filePath = Path.Combine(webHostEnvironment.WebRootPath, ConstantVals.ImagesContrains.UsersFolderPath + user.Imageurl.TrimStart('/'));

                //string filePath = Path.Combine(webHostEnvironment.WebRootPath, user.Imageurl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                    _logger.LogInformation("Deleted profile image file for user {UserId}", user.Id);
                }
            }
            user!.Imageurl = "";
            await userManager.UpdateAsync(user);

            _logger.LogInformation("User {UserId} removed profile image.", user.Id);

            return RedirectToAction("EditProfile", "Home");
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> JoinRequerment(long JRID, int statusId, long StudentID, long CourseId)
        {
            try
            {
                var user = await userManager.GetUserAsync(User);
                var results = context.tblCourses.Where(item => item.Id == CourseId && item.TeacherId == user.Id);
                if (results.Any())
                {
                    var parameters = new[]
                    {
                new SqlParameter("@JRID", JRID),
                new SqlParameter("@StatusId", statusId),
                new SqlParameter("@CourseId", CourseId),
                new SqlParameter("@StudentId", StudentID)
            };
                    context.Database.ExecuteSqlRaw("EXEC SetStatusId @JRID, @StatusId, @CourseId, @StudentId", parameters);
                    _logger.LogInformation("Teacher {UserId} updated JoinRequirement JRID={JRID} to StatusId={StatusId} for StudentId={StudentID} on CourseId={CourseId}", user.Id, JRID, statusId, StudentID, CourseId);
                    return Json(new { success = true });
                }
                else
                {
                    _logger.LogWarning("Teacher {UserId} attempted to update JoinRequirement on course {CourseId} which they don't own.", user.Id, CourseId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while teacher {UserId} tried to update JoinRequirement JRID={JRID}", (await userManager.GetUserAsync(User)).Id, JRID);
            }
            return Json(new { success = false });
        }


        public void returnList(EditProfileVM model)
        {
            model.regions = context.tblRegions.ToList();
            model.Certificates = context.tblCertficates.ToList();
        }


    }
}
