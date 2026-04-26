using System.Security.Claims;
using System.Text.Encodings.Web;
using Hitham.Data;
using Hitham.Models;
using Hitham.Services;
using Hitham.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Serilog.Context;

namespace Hitham.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDBContext context;
        private readonly UserManager<UserModel> userManager;
        private readonly SignInManager<UserModel> signInManager;
        private readonly Hitham.Services.EmailSender _emailSender;
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly ILogger<AccountController> _logger;

        public AccountController(ApplicationDBContext context, UserManager<UserModel> userManager, SignInManager<UserModel> signInManager, EmailSender emailSender, IWebHostEnvironment webHostEnvironment, ILogger<AccountController> logger)
        {
            this.context = context;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this._emailSender = emailSender;
            this.webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        //private async Task<GoogleUserInfo> GetGoogleUserInfo(string token)
        //{
        //    var requestUrl = $"https://www.googleapis.com/oauth2/v3/tokeninfo?id_token={token}";
        //    var httpClient = new HttpClient();
        //    var response = await httpClient.GetStringAsync(requestUrl);

        //    Console.WriteLine(response);

        //    var googleUser = JsonConvert.DeserializeObject<GoogleUserInfo>(response);
        //    return googleUser;
        //}
        //[HttpPost]
        //public async Task<IActionResult> RegisterWithGoogle([FromBody] ExternalLoginModel model, string role = "Student")
        //{
        //    if (model == null || string.IsNullOrEmpty(model.Token))
        //    {
        //        return Json(new { success = false, message = "Invalid token" });
        //    }

        //    var googleUser = await GetGoogleUserInfo(model.Token);
        //    if (googleUser == null)
        //    {
        //        return Json(new { success = false, message = "Google authentication failed" });
        //    }

        //    var user = await userManager.FindByEmailAsync(googleUser.Email);

        //    if (user == null)
        //    {
        //        user = new UserModel
        //        {
        //            UserName = googleUser.Email,
        //            Email = googleUser.Email,
        //            Fullname = googleUser.given_name + ' ' + googleUser.family_name,
        //            Imageurl = googleUser.picture,

        //            kid = googleUser.kid,
        //        };
        //        //Email = model.Email,
        //        //    UserName = model.Email,
        //        //    Fullname = model.FullName,
        //        //    Dob = model.Dob,
        //        //    Gender = model.Gender,
        //        //    UserGroupId = 3,

        //        var result = await userManager.CreateAsync(user);
        //        if (result.Succeeded)
        //        {
        //            if (role.Trim() == "Teacher")
        //            {
        //                await userManager.AddToRoleAsync(user, "Teacher");
        //                //user.UserType = "Teacher";
        //                await userManager.UpdateAsync(user);

        //            }
        //            else
        //            {
        //                await userManager.AddToRoleAsync(user, "Student");
        //            }

        //            await signInManager.SignInAsync(user, false);

        //            return Json(new { success = true, redirectUrl = "/Home/Index" });

        //        }
        //        else
        //        {
        //            foreach (var error in result.Errors)
        //            {
        //                ModelState.AddModelError("Email", error.Description);
        //            }
        //            return Json(new { success = false, message = "Failed to create user" });
        //        }
        //    }


        //    if (String.IsNullOrEmpty(user.kid))
        //    {
        //        TempData["error"] = "Fail Login , Chosce anther Email!";

        //        return Json(new { success = true, redirectUrl = "/Account/Login" });

        //    }
        //    await signInManager.SignInAsync(user, false);

        //    return Json(new { success = true, redirectUrl = "/Home/Index" });
        //}


        public async Task<IActionResult> Login()
        {
            await signInManager.SignOutAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            using (LogContext.PushProperty("Email", model.Email ?? "unknown"))
            {
                _logger.LogInformation("Login attempt started");

                if (ModelState.IsValid)
                {
                    var user = await userManager.FindByEmailAsync(model.Email!);

                    if (user != null)
                    {
                        if (!await userManager.IsEmailConfirmedAsync(user))
                        {
                            _logger.LogWarning("Email not confirmed.");
                            TempData["error"] = "You must confirm your email before logging in.";
                            return View(model);
                        }

                        var result = await signInManager.PasswordSignInAsync(user, model.Password!, model.RemeberMe, false);

                        if (result.Succeeded)
                        {
                            if (user.Islocked)
                            {
                                _logger.LogWarning("Account is locked.");
                                TempData["error"] = "Your account is locked. Please contact the administrator.";
                                return View(model);
                            }

                            _logger.LogInformation("Login successful");

                            if (await userManager.IsInRoleAsync(user, "Admin"))
                            {
                                _logger.LogInformation("User logged in as Admin");
                                return RedirectToAction("Login", "Home", new { area = "Admin" });
                            }

                            await signInManager.SignInAsync(user, false);
                            return RedirectToAction("Login", "Home");
                        }
                    }

                    _logger.LogWarning("Invalid credentials.");
                    ModelState.AddModelError("ErrorFiled", "Invalid email or password");
                    TempData["error"] = "Fail Login";
                }
                else
                {
                    _logger.LogWarning("Invalid ModelState.");
                }

                return View(model);
            }
        }

        public async Task<IActionResult> Register(string? id = "Student")
        {
            _logger.LogInformation("Opening registration page. Type: {UserType}", id);

            await signInManager.SignOutAsync();
            var register = new RegisterViewModel();
            ReturnList(register);

            return View(register);
        }

        public void ReturnList(RegisterViewModel model)
        {
            model.regions = context.tblRegions.ToList();
            model.Certificates = context.tblCertficates.ToList();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model, string? id = "Student")
        {
            using (LogContext.PushProperty("Email", model.Email ?? "unknown"))
            {
                _logger.LogInformation("Registration attempt started");

                if (ModelState.IsValid)
                {
                    if (model.Dob == null || model.Dob.Value.Year < 1920)
                    {
                        _logger.LogWarning("Registration failed: Invalid DOB (before 1920)");
                        ModelState.AddModelError("Dob", "Date of birth should be after January 1st, 1920.");
                        ReturnList(model);
                        return View(model);
                    }

                    DateTime currentDate = DateTime.Now;
                    DateTime tenYearsAgo = currentDate.AddYears(-10);

                    if (!(model.Dob <= tenYearsAgo))
                    {
                        _logger.LogWarning("Registration failed: DOB less than 10 years");
                        ModelState.AddModelError("Dob", "Should be greater than 10 years");
                        ReturnList(model);
                        return View(model);
                    }

                    if (model.Password.Length < 8)
                    {
                        _logger.LogWarning("Registration failed: Weak password");
                        ModelState.AddModelError("Password", "Use 8 or more characters for your password.");
                        ReturnList(model);
                        return View(model);
                    }

                    var check = await userManager.FindByEmailAsync(model.Email);
                    if (check != null)
                    {
                        _logger.LogWarning("Registration failed: Email already exists");
                        ModelState.AddModelError("Email", "Email Is Exist");
                        ReturnList(model);
                        return View(model);
                    }

                    var user = new UserModel
                    {
                        Email = model.Email,
                        UserName = model.Email,
                        Fullname = model.FullName,
                        Dob = model.Dob,
                        Gender = model.Gender,
                        UserGroupId = 3,
                    };

                    var results = await userManager.CreateAsync(user, model.Password);

                    if (!results.Succeeded)
                    {
                        _logger.LogError("Registration failed: Identity errors");
                        foreach (var item in results.Errors)
                        {
                            ModelState.AddModelError("Password", item.Description);
                        }
                        ReturnList(model);
                        return View(model);
                    }

                    if (id.Trim() == "Teacher")
                    {
                        _logger.LogInformation("Registering user as Teacher");
                        user.CertficateId = model.CertificateId;
                        user.UserGroupId = 2;
                        context.Add(new TeacherModel { TeacherId = user.Id, UserModel = user });
                        await userManager.AddClaimAsync(user, new Claim("UserType", "Teacher"));
                        await userManager.AddToRoleAsync(user, "Teacher");
                    }
                    else
                    {
                        _logger.LogInformation("Registering user as Student");
                        user.RegionId = model.RegionId;
                        user.UserGroupId = 3;
                        context.Add(new StudentModel { StudentId = user.Id, UserModel = user });
                        await userManager.AddClaimAsync(user, new Claim("UserType", "Student"));
                        await userManager.AddToRoleAsync(user, "Student");
                    }

                    await userManager.UpdateAsync(user);
                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);

                    var confirmationLink = Url.Action(
                        "ConfirmEmail",
                        "Account",
                        new { userId = user.Id, token = token },
                        protocol: HttpContext.Request.Scheme);

                    _logger.LogInformation("Email confirmation link generated");

                    string subject = "Email Confirmation - Al-Hitham";
                    string body = $@"
    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee; border-radius: 8px;'>
        <h2 style='color: #28a745;'>Welcome, {user.Fullname}!</h2>
        <p style='font-size: 16px;'>Thank you for registering. To activate your account, please confirm your email address by clicking the button below:</p>

        <div style='text-align: center; margin: 30px 0;'>
            <a href='{confirmationLink}' 
               style='display: inline-block; padding: 12px 24px; background-color: #007bff; color: #fff; text-decoration: none; font-weight: bold; border-radius: 5px;'>
                ✅ Confirm Your Email
            </a>
        </div>

        <p style='font-size: 14px; color: #555;'>If you did not request this, please ignore this email.</p>

        <hr style='margin: 30px 0;' />
        <p style='font-size: 13px; color: #999;'>Regards,<br/>AL-Hitham Team</p>
    </div>
";


                    await _emailSender.SendEmailAsync(user.Email, subject, body);
                    context.SaveChanges();

                    _logger.LogInformation("User registered successfully");

                    return RedirectToAction("SendMessageToEmail", "Account");
                }

                _logger.LogWarning("Registration failed: Invalid model state");
                ReturnList(model);
                return View(model);
            }
        }

        public IActionResult SetImageProfile()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SetImageProfile(RegisterViewModel model)
        {
            var user = await userManager.GetUserAsync(User);
            _logger.LogInformation("User {Email} is trying to upload profile image.", user?.Email);

            if (model.ImageUrl != null)
            {
                string subFolderPath = "images";
                int filesize = 5;
                string[] allowfileExtension = [".jpg", ".jpeg", ".png", ".avif", ".webp"];

                if (model.ImageUrl.Length > filesize * 1024 * 1024)
                {
                    _logger.LogWarning("Image upload failed: file too large by user {Email}.", user?.Email);
                    ModelState.AddModelError("", "");
                    return View(model);
                }

                if (!allowfileExtension.Contains(Path.GetExtension(model.ImageUrl.FileName)))
                {
                    _logger.LogWarning("Image upload failed: unsupported file extension by user {Email}.", user?.Email);
                    ModelState.AddModelError("", "");
                    return View(model);
                }

                string fileName = Guid.NewGuid().ToString() + model.ImageUrl.FileName;
                var path = Path.Combine(webHostEnvironment.WebRootPath, subFolderPath, fileName);

                using (var fs1 = new FileStream(path, FileMode.Create))
                {
                    await model.ImageUrl.CopyToAsync(fs1);
                }

                user.Imageurl = "/" + subFolderPath + "/" + fileName;
                await userManager.UpdateAsync(user);

                _logger.LogInformation("User {Email} uploaded a profile image successfully: {Path}", user.Email, user.Imageurl);

                return RedirectToAction("index", "home");
            }

            _logger.LogWarning("Image upload failed: no file was selected by user {Email}.", user?.Email);
            return View(model);
        }

        public IActionResult SendMessageToEmail()
        {
            _logger.LogInformation("User redirected to SendMessageToEmail view.");
            return View();
        }

        public async Task<IActionResult> ConfirmEmail(long userId, string token)
        {
            var user = await userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                _logger.LogError("Email confirmation failed: user ID {UserId} not found.", userId);
                return NotFound();
            }

            var result = await userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                _logger.LogInformation("Email confirmed for user {Email}.", user.Email);
                await signInManager.SignInAsync(user, false);
                return RedirectToAction("SetImageProfile", "Account");
            }

            _logger.LogWarning("Email confirmation failed for user {Email}.", user.Email);
            return RedirectToAction("login", "Account");
        }

        public async Task<IActionResult> Siginout()
        {
            var user = await userManager.GetUserAsync(User);
            _logger.LogInformation("User {Email} signed out.", user?.Email);

            await signInManager.SignOutAsync();
            return RedirectToAction("index", "Home");
        }


        //forgetPassword
        public IActionResult VerifyEmail()
        {
            _logger.LogInformation("User opened VerifyEmail page.");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail(VerifyEmailVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    await SendForgotPasswordEmail(user.Email, user);
                    return RedirectToAction("ForgotPasswordConfirmation", "Account");

                }
                ModelState.AddModelError("Email", "Invalid Email");
            }
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string Token, string Email)
        {
            if (Token == null || Email == null)
            {
                _logger.LogWarning("Invalid password reset attempt: Token or Email is null.");

                ViewBag.ErrorTitle = "Invalid Password Reset Token";
                ViewBag.ErrorMessage = "The Link is Expired or Invalid";
                return View("Error");
            }
            else
            {
                _logger.LogInformation("Password reset link opened for email: {Email}", Email);

                ResetPasswordVM model = new ResetPasswordVM
                {
                    Email = Email,
                    Token = Token
                };
                return View(model);
            }
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    _logger.LogInformation("Password reset process started for {Email}", model.Email);
                    var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPass);

                    if (result.Succeeded)
                    {
                        _logger.LogInformation("Password reset successful for {Email}", model.Email);
                        return RedirectToAction("ResetPasswordConfirmation", "Account");
                    }

                    foreach (var error in result.Errors)
                    {
                        _logger.LogWarning("Password reset error for {Email}: {Error}", model.Email, error.Description);
                        ModelState.AddModelError("Email", error.Description);
                    }

                    return View(model);
                }

                _logger.LogWarning("Password reset attempted for non-existent email: {Email}", model.Email);
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }

            _logger.LogWarning("Password reset model state is invalid for {Email}", model.Email);
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            _logger.LogInformation("Reset password confirmation page opened.");
            return View();
        }

        private async Task SendForgotPasswordEmail(string? email, UserModel user)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var passwordResetLink = Url.Action("ResetPassword", "Account",
                new { Email = email, Token = token }, protocol: HttpContext.Request.Scheme);

            var safeLink = HtmlEncoder.Default.Encode(passwordResetLink);

            _logger.LogInformation("Generated password reset link for {Email}", email);

            string subject = "Reset Your Password";

            string messageBody = $@"
    <div style=""font-family: Arial, Helvetica, sans-serif; font-size: 16px; color: #333; line-height: 1.5; padding: 20px;"">
        <h2 style=""color: #007bff;"">Password Reset Request</h2>

        <p>Hi {user.Fullname},</p>

        <p>We received a request to reset your password. If you made this request, please click the button below:</p>

        <p style=""text-align: center;"">
            <a href=""{safeLink}"" 
               style=""display: inline-block; padding: 10px 20px; background-color: #007bff; color: #fff; 
                      text-decoration: none; border-radius: 5px; font-weight: bold;"">
                Reset Password
            </a>
        </p>

        <p>If the button above doesn’t work, copy and paste this link into your browser:</p>

        <p style=""background-color: #f9f9f9; padding: 10px; border: 1px solid #ddd; border-radius: 5px;"">
            <a href=""{safeLink}"" style=""color: #007bff;"">{safeLink}</a>
        </p>

        <p>If you didn’t request a password reset, you can safely ignore this email.</p>

        <p style=""margin-top: 30px;"">Best regards,<br><strong>Al-Haytham Learning Platform Team</strong></p>
    </div>";

            await _emailSender.SendEmailAsync(email, subject, messageBody);

            _logger.LogInformation("Password reset email sent to {Email}", email);
        }


        public IActionResult ConfirmEmailFailed()
        {
            return View();
        }
    }



    public class ExternalLoginModel
    {
        public string Token { get; set; }
    }

}






