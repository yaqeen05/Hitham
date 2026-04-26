using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hitham.Migrations
{
    /// <inheritdoc />
    public partial class HithamFirst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblCertficate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cirtificate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true, comment: "school=1, unvirsity=2"),
                    Active = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((1))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCertficate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblLanguage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Language = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblLanguage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblNotificationTypeModels",
                columns: table => new
                {
                    Id = table.Column<byte>(type: "tinyint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IconCode = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotificationTypeModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblquestionType",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TypeA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))"),
                    Order = table.Column<byte>(type: "tinyint", nullable: true),
                    Img = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblquestionType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRegion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Region = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    ARegion = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRegion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblSemesters",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Semester = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSemesters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblSpecialties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblSpecialties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUserGroup",
                columns: table => new
                {
                    Id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Group = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblNotifications",
                columns: table => new
                {
                    NotificationId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<long>(type: "bigint", nullable: false),
                    ReceiverId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    MessageContent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNotifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_tblNotifications_tblNotificationTypeModels_Type",
                        column: x => x.Type,
                        principalTable: "tblNotificationTypeModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblRoleClaims_tblRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tblRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fullname = table.Column<string>(type: "nvarchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Dob = table.Column<DateTime>(type: "date", nullable: false),
                    CertficateId = table.Column<int>(type: "int", nullable: true),
                    Imageurl = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    UserGroupId = table.Column<short>(type: "smallint", nullable: false),
                    RegionId = table.Column<int>(type: "int", nullable: true),
                    Islocked = table.Column<bool>(type: "bit", nullable: false),
                    kid = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TelegramChatId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUsers_tblCertficate_CertficateId",
                        column: x => x.CertficateId,
                        principalTable: "tblCertficate",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblUsers_tblRegion_RegionId",
                        column: x => x.RegionId,
                        principalTable: "tblRegion",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblUsers_tblUserGroup_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "tblUserGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblStudent",
                columns: table => new
                {
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    Optionlemail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblStudent", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_tblUsers_tblStudent",
                        column: x => x.StudentId,
                        principalTable: "tblUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblTeacher",
                columns: table => new
                {
                    TeacherId = table.Column<long>(type: "bigint", nullable: false),
                    SpecializationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTeacher", x => x.TeacherId);
                    table.ForeignKey(
                        name: "FK_tblUsers_tblTeacher",
                        column: x => x.TeacherId,
                        principalTable: "tblUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUserClaims_tblUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_tblUserLogins_tblUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblUserRoles",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_tblUserRoles_tblRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "tblRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblUserRoles_tblUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblUserTokens",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_tblUserTokens_tblUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCourses",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SubTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Img = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, defaultValueSql: "(N'noimage.png')"),
                    CertficateId = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    SemesterId = table.Column<short>(type: "smallint", nullable: true),
                    LangId = table.Column<int>(type: "int", nullable: true),
                    Islocked = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "((0))"),
                    CDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Examallowed = table.Column<bool>(type: "bit", nullable: false),
                    TeacherId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCourses_tblCertficate_CertficateId",
                        column: x => x.CertficateId,
                        principalTable: "tblCertficate",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblCourses_tblLanguage_LangId",
                        column: x => x.LangId,
                        principalTable: "tblLanguage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblCourses_tblSemesters_SemesterId",
                        column: x => x.SemesterId,
                        principalTable: "tblSemesters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblCourses_tblTeacher",
                        column: x => x.TeacherId,
                        principalTable: "tblTeacher",
                        principalColumn: "TeacherId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCourseAbout",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CourseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourseAbout", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCourseAbout_tblCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCourseDetailsFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subtitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourseDetailsFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCourseDetailsFile_tblCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCourseExams",
                columns: table => new
                {
                    CEID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FinalRate = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((100))"),
                    Cdate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    Deadline = table.Column<DateTime>(type: "datetime", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    Active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "((1))"),
                    pagenationActive = table.Column<bool>(type: "bit", nullable: false),
                    IsAllowedShowAns = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourseExams", x => x.CEID);
                    table.ForeignKey(
                        name: "FK_tblCourseExams_tblCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "tblJoinRequests",
                columns: table => new
                {
                    JRID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", maxLength: 450, nullable: false),
                    Cdate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    StatusId = table.Column<byte>(type: "tinyint", nullable: true, defaultValueSql: "((0))", comment: "0 : New   \r\n1: Accepted\r\n    2: Rejicted")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblJoinRequests", x => x.JRID);
                    table.ForeignKey(
                        name: "FK_tblJoinRequests_tblCourses",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblJoinRequests_tblStudents",
                        column: x => x.StudentId,
                        principalTable: "tblStudent",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblPostModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tilte = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    youtubeLink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseId = table.Column<long>(type: "bigint", nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsHomeWork = table.Column<bool>(type: "bit", nullable: true),
                    HomeWorkMark = table.Column<int>(type: "int", nullable: true),
                    LastDuration = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblPostModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPostModels_tblCourses",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    TypeId = table.Column<short>(type: "smallint", nullable: false),
                    Chapter = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Subchapter = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Img = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RightAnswer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RightOptionId = table.Column<long>(type: "bigint", nullable: true),
                    Marks = table.Column<float>(type: "real", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblChoices_tblquestionType",
                        column: x => x.TypeId,
                        principalTable: "tblquestionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblQuestions_tblCourses",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblStudentCourses",
                columns: table => new
                {
                    SCID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    CourseId = table.Column<long>(type: "bigint", nullable: true),
                    statusid = table.Column<byte>(type: "tinyint", nullable: true),
                    Islocked = table.Column<bool>(type: "bit", nullable: false),
                    Cdate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblStudentCourses", x => x.SCID);
                    table.ForeignKey(
                        name: "FK_tblStudentCourses_tblCourses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "tblCourses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblStudentCourses_tblStudent_StudentId",
                        column: x => x.StudentId,
                        principalTable: "tblStudent",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCourseExamChapters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CEID = table.Column<long>(type: "bigint", nullable: true),
                    Chapter = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourseExamChapters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCourseExamChapters_tblCourseExams_CEID",
                        column: x => x.CEID,
                        principalTable: "tblCourseExams",
                        principalColumn: "CEID");
                });

            migrationBuilder.CreateTable(
                name: "tblCourseExamDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CEID = table.Column<long>(type: "bigint", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Qcount = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCourseExamDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCourseExamDetails_tblCourseExams_CEID",
                        column: x => x.CEID,
                        principalTable: "tblCourseExams",
                        principalColumn: "CEID");
                });

            migrationBuilder.CreateTable(
                name: "tblCommentModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    userId = table.Column<long>(type: "bigint", nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommentModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommentModels_tblPostModels",
                        column: x => x.PostId,
                        principalTable: "tblPostModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommentModels_tblUsers",
                        column: x => x.userId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblFileModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PostId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFileModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblFileModel_tblPostModels",
                        column: x => x.PostId,
                        principalTable: "tblPostModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblHomworks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    postId = table.Column<int>(type: "int", nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StudentID = table.Column<long>(type: "bigint", nullable: false),
                    Mark = table.Column<int>(type: "int", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Satus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblHomworks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblHomworks_tblPostModels",
                        column: x => x.postId,
                        principalTable: "tblPostModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblHomworks_tblStudents",
                        column: x => x.StudentID,
                        principalTable: "tblStudent",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblMatchingQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MatchQuestionText = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RightAnswer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    MatchQuestionImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightAnswerImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsEssential = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblMatchingQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblMatchingQuestions_tblQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "tblQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblOptions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<long>(type: "bigint", nullable: true),
                    Option = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsRight = table.Column<bool>(type: "bit", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: true),
                    Img = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblOptions_tblChoices",
                        column: x => x.QuestionId,
                        principalTable: "tblQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblExams",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SCID = table.Column<long>(type: "bigint", nullable: true),
                    Startdate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
                    TotalMark = table.Column<float>(type: "real", nullable: true),
                    StudentMark = table.Column<float>(type: "real", nullable: true, defaultValueSql: "((0))"),
                    Finishdate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ExtraTime = table.Column<int>(type: "int", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    CEID = table.Column<long>(type: "bigint", nullable: true),
                    LastAccess = table.Column<DateTime>(type: "datetime", nullable: true),
                    Ip = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblExams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblExams_tblStudentCourses",
                        column: x => x.SCID,
                        principalTable: "tblStudentCourses",
                        principalColumn: "SCID");
                });

            migrationBuilder.CreateTable(
                name: "tblReplayModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CommentId = table.Column<int>(type: "int", nullable: false),
                    postId = table.Column<int>(type: "int", nullable: false),
                    userId = table.Column<long>(type: "bigint", nullable: false),
                    CDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblReplayModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblReplayModel_tblCommentModels",
                        column: x => x.CommentId,
                        principalTable: "tblCommentModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblReplayModel_tblPostModels",
                        column: x => x.postId,
                        principalTable: "tblPostModels",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblReplayModel_tblUsers",
                        column: x => x.userId,
                        principalTable: "tblUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblUploadFileHWs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilePath = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HomworkId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUploadFileHWs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUploadFileHWs_tblHomworks",
                        column: x => x.HomworkId,
                        principalTable: "tblHomworks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblExamdetail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<long>(type: "bigint", nullable: true),
                    Qid = table.Column<int>(type: "int", nullable: true),
                    OptionId = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((1))"),
                    QuestionIndex = table.Column<int>(type: "int", nullable: true),
                    Answer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Answermark = table.Column<float>(type: "real", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblExamdetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblExamdetail_tblExams",
                        column: x => x.ExamId,
                        principalTable: "tblExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblCertficate",
                columns: new[] { "Id", "Active", "Cirtificate", "Level" },
                values: new object[,]
                {
                    { 1, true, " Kindergarten", 1 },
                    { 2, true, " Primary School", 1 },
                    { 3, true, " Middle School", 1 },
                    { 4, true, " High School", 1 },
                    { 5, true, "Diploma", 2 },
                    { 6, true, "Bachelor's Degree", 2 },
                    { 7, true, "Master's Degree", 2 },
                    { 8, true, "PhD (Doctorate)", 2 }
                });

            migrationBuilder.InsertData(
                table: "tblLanguage",
                columns: new[] { "Id", "Language" },
                values: new object[,]
                {
                    { 1, "English" },
                    { 2, "Arabic" }
                });

            migrationBuilder.InsertData(
                table: "tblNotificationTypeModels",
                columns: new[] { "Id", "IconCode", "Title" },
                values: new object[,]
                {
                    { (byte)1, "bi bi-person-plus-fill", "Join Course" },
                    { (byte)2, "bi bi-check-circle-fill", "Accept Course " },
                    { (byte)3, "bi bi-file-earmark-text-fill", "Exam " },
                    { (byte)4, "bi bi-pencil-square", "HomeWork" },
                    { (byte)5, "bi bi-bell-fill", "general notification" }
                });

            migrationBuilder.InsertData(
                table: "tblRegion",
                columns: new[] { "Id", "ARegion", "Region" },
                values: new object[,]
                {
                    { 1, "غزة", "Gaza" },
                    { 2, "شمال غزة", "North Gaza" },
                    { 3, "المنطقة الوسطى ", "Middle" },
                    { 4, "المنطقة الجنوبية ", "South" }
                });

            migrationBuilder.InsertData(
                table: "tblSemesters",
                columns: new[] { "Id", "Semester" },
                values: new object[,]
                {
                    { (short)1, "First " },
                    { (short)2, "Secend " },
                    { (short)3, "Summer" }
                });

            migrationBuilder.InsertData(
                table: "tblUserGroup",
                columns: new[] { "Id", "Group" },
                values: new object[,]
                {
                    { (short)1, "Admin" },
                    { (short)2, "Teacher" },
                    { (short)3, "Student" }
                });

            migrationBuilder.InsertData(
                table: "tblquestionType",
                columns: new[] { "Id", "Active", "Img", "Order", "Type", "TypeA" },
                values: new object[,]
                {
                    { (short)1, true, null, (byte)1, "True/False", "صح ام خطأ" },
                    { (short)2, true, null, (byte)2, "Multiple Choice", "اختيار متعدد" },
                    { (short)3, true, null, (byte)3, "Essay", "مقالي" },
                    { (short)4, true, null, (byte)4, "Matching Question", "سؤال وصل" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCommentModels_PostId",
                table: "tblCommentModels",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommentModels_userId",
                table: "tblCommentModels",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourseAbout_CourseId",
                table: "tblCourseAbout",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourseDetailsFile_CourseId",
                table: "tblCourseDetailsFile",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourseExamChapters_CEID",
                table: "tblCourseExamChapters",
                column: "CEID");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourseExamDetails_CEID",
                table: "tblCourseExamDetails",
                column: "CEID");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourseExams_CourseId",
                table: "tblCourseExams",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourses_CertficateId",
                table: "tblCourses",
                column: "CertficateId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourses_LangId",
                table: "tblCourses",
                column: "LangId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourses_SemesterId",
                table: "tblCourses",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCourses_TeacherId",
                table: "tblCourses",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_tblExamdetail_ExamId",
                table: "tblExamdetail",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_tblExams_SCID",
                table: "tblExams",
                column: "SCID");

            migrationBuilder.CreateIndex(
                name: "IX_tblFileModel_PostId",
                table: "tblFileModel",
                column: "PostId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHomworks_postId",
                table: "tblHomworks",
                column: "postId");

            migrationBuilder.CreateIndex(
                name: "IX_tblHomworks_StudentID",
                table: "tblHomworks",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_tblJoinRequests_CourseId",
                table: "tblJoinRequests",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblJoinRequests_StudentId",
                table: "tblJoinRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblMatchingQuestions_QuestionId",
                table: "tblMatchingQuestions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblNotifications_Type",
                table: "tblNotifications",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_tblOptions_QuestionId",
                table: "tblOptions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblPostModels_CourseId",
                table: "tblPostModels",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblQuestions_CourseId",
                table: "tblQuestions",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblQuestions_TypeId",
                table: "tblQuestions",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblReplayModel_CommentId",
                table: "tblReplayModel",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblReplayModel_postId",
                table: "tblReplayModel",
                column: "postId");

            migrationBuilder.CreateIndex(
                name: "IX_tblReplayModel_userId",
                table: "tblReplayModel",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRoleClaims_RoleId",
                table: "tblRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "tblRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblStudentCourses_CourseId",
                table: "tblStudentCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_tblStudentCourses_StudentId",
                table: "tblStudentCourses",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUploadFileHWs_HomworkId",
                table: "tblUploadFileHWs",
                column: "HomworkId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUserClaims_UserId",
                table: "tblUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUserLogins_UserId",
                table: "tblUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUserRoles_RoleId",
                table: "tblUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "tblUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsers_CertficateId",
                table: "tblUsers",
                column: "CertficateId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsers_RegionId",
                table: "tblUsers",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUsers_UserGroupId",
                table: "tblUsers",
                column: "UserGroupId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "tblUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblCourseAbout");

            migrationBuilder.DropTable(
                name: "tblCourseDetailsFile");

            migrationBuilder.DropTable(
                name: "tblCourseExamChapters");

            migrationBuilder.DropTable(
                name: "tblCourseExamDetails");

            migrationBuilder.DropTable(
                name: "tblExamdetail");

            migrationBuilder.DropTable(
                name: "tblFileModel");

            migrationBuilder.DropTable(
                name: "tblJoinRequests");

            migrationBuilder.DropTable(
                name: "tblMatchingQuestions");

            migrationBuilder.DropTable(
                name: "tblNotifications");

            migrationBuilder.DropTable(
                name: "tblOptions");

            migrationBuilder.DropTable(
                name: "tblReplayModel");

            migrationBuilder.DropTable(
                name: "tblRoleClaims");

            migrationBuilder.DropTable(
                name: "tblSpecialties");

            migrationBuilder.DropTable(
                name: "tblUploadFileHWs");

            migrationBuilder.DropTable(
                name: "tblUserClaims");

            migrationBuilder.DropTable(
                name: "tblUserLogins");

            migrationBuilder.DropTable(
                name: "tblUserRoles");

            migrationBuilder.DropTable(
                name: "tblUserTokens");

            migrationBuilder.DropTable(
                name: "tblCourseExams");

            migrationBuilder.DropTable(
                name: "tblExams");

            migrationBuilder.DropTable(
                name: "tblNotificationTypeModels");

            migrationBuilder.DropTable(
                name: "tblQuestions");

            migrationBuilder.DropTable(
                name: "tblCommentModels");

            migrationBuilder.DropTable(
                name: "tblHomworks");

            migrationBuilder.DropTable(
                name: "tblRoles");

            migrationBuilder.DropTable(
                name: "tblStudentCourses");

            migrationBuilder.DropTable(
                name: "tblquestionType");

            migrationBuilder.DropTable(
                name: "tblPostModels");

            migrationBuilder.DropTable(
                name: "tblStudent");

            migrationBuilder.DropTable(
                name: "tblCourses");

            migrationBuilder.DropTable(
                name: "tblLanguage");

            migrationBuilder.DropTable(
                name: "tblSemesters");

            migrationBuilder.DropTable(
                name: "tblTeacher");

            migrationBuilder.DropTable(
                name: "tblUsers");

            migrationBuilder.DropTable(
                name: "tblCertficate");

            migrationBuilder.DropTable(
                name: "tblRegion");

            migrationBuilder.DropTable(
                name: "tblUserGroup");
        }
    }
}
