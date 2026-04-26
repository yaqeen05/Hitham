using Hitham.Areas.Student.Models;
using Hitham.Models.Teacher;
using Hitham.Models;
using Hitham.Models.PostModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hitham.Data
{
    public class ApplicationDBContext : IdentityDbContext<UserModel, IdentityRole<long>, long>
    {
        public ApplicationDBContext()
        {
        }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {

        }

        public virtual DbSet<UserGroupModel> tblUserGroup { get; set; } = null!;
        public virtual DbSet<RegionModel> tblRegions { get; set; } = null!;

        public virtual DbSet<CertficateModel> tblCertficates { get; set; } = null!;
        public virtual DbSet<QuestionTypeModel> tblQuestionTypes { get; set; } = null!;
        public virtual DbSet<SemesterModel> tblSemesters { get; set; } = null!;

        public virtual DbSet<CourseModel> tblCourses { get; set; } = null!;
        public virtual DbSet<CourseExamModel> tblCourseExams { get; set; } = null!;
        public virtual DbSet<CourseExamDetailModel> tblCourseExamDetails { get; set; } = null!;
        public virtual DbSet<CourseExamChaptersModel> tblCourseExamChapters { get; set; } = null!;

        public virtual DbSet<ExamModel> tblExams { get; set; } = null!;
        public virtual DbSet<ExamdetailModel> tblExamDetails { get; set; } = null!;
        public virtual DbSet<JoinRequestModel> tblJoinRequests { get; set; } = null!;
        public virtual DbSet<OptionModel> tblOptions { get; set; } = null!;
        public virtual DbSet<QuestionModel> tblQuestions { get; set; } = null!;
        public virtual DbSet<SpecialtyModel> tblSpecialties { get; set; } = null!;
        public virtual DbSet<StudentModel> tblStudents { get; set; } = null!;
        public virtual DbSet<StudentCourseModel> tblStudentCourses { get; set; } = null!;
        public virtual DbSet<TeacherModel> tblTeacher { get; set; } = null!;

        public virtual DbSet<UserModel> tblUsers { get; set; } = null!;
        public virtual DbSet<LanguageModel> tblLanguage { get; set; } = null;
        public virtual DbSet<CourseAbout>? tblCourseAbout { get; set; } = null!;

        public virtual DbSet<PostModel> tblPostModels { get; set; }
        public virtual DbSet<CommentModel> tblCommentModels { get; set; }
        public virtual DbSet<ReplayModel> tblReplayModel { get; set; }

        public virtual DbSet<FileModel> tblFileModel { get; set; }
        // public virtual DbSet<notification> Notifications { get; set; }

        public virtual DbSet<UploadFileHW> tblUploadFileHWs { get; set; }
        public virtual DbSet<Homwork> tblHomworks { get; set; }

        public virtual DbSet<NotificationsModel> tblNotifications { get; set; } = null!;

        public virtual DbSet<NotificationTypeModel> tblNotificationTypeModels { get; set; } = null!;
        public virtual DbSet<MatchingQuestionModel> tblMatchingQuestions { get; set; }
        public virtual DbSet<CourseDetails> tblCourseDetailsFile { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Final_Project;Integrated Security=True");
        //    }
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserModel>().ToTable("tblUsers");
            modelBuilder.Entity<IdentityRole<long>>().ToTable("tblRoles");
            modelBuilder.Entity<IdentityUserRole<long>>().ToTable("tblUserRoles");
            modelBuilder.Entity<IdentityUserClaim<long>>().ToTable("tblUserClaims");
            modelBuilder.Entity<IdentityUserLogin<long>>().ToTable("tblUserLogins");
            modelBuilder.Entity<IdentityRoleClaim<long>>().ToTable("tblRoleClaims");
            modelBuilder.Entity<IdentityUserToken<long>>().ToTable("tblUserTokens");





            modelBuilder.Entity<CertficateModel>(entity =>
            {
                entity.ToTable("tblCertficate");
                entity.Property(e => e.Active)
                    .HasDefaultValueSql("((1))");
                entity.Property(e => e.Level).HasComment("school=1, unvirsity=2");
            });

            modelBuilder.Entity<CourseModel>(entity =>
            {
                entity.ToTable("tblCourses");
                //entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.CDate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CertficateId)
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Img)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("(N'noimage.png')");

                entity.Property(e => e.Islocked)
                    .HasDefaultValueSql("((0))");


                entity.HasOne(d => d.Teacher)
                    .WithMany(p => p.tblCourses)
                    .HasForeignKey(d => d.TeacherId)
                    .HasConstraintName("FK_tblCourses_tblTeacher");
            });

            modelBuilder.Entity<CourseModel>()
               .HasMany(c => c.CourseAbouts)
               .WithOne(ca => ca.Course)
               .HasForeignKey(ca => ca.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseExamModel>(entity =>
            {
                entity.HasKey(e => e.CEID);

                entity.ToTable("tblCourseExams");

                entity.Property(e => e.Active)
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Cdate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                //entity.Property(e => e.Chapters)
                //    .HasColumnName("chapters");

                entity.Property(e => e.Deadline)
                    .HasColumnType("datetime");

                entity.Property(e => e.FinalRate)
                    .HasDefaultValueSql("((100))");

                //entity.HasOne(d => d.Course)
                //    .WithMany(p => p.tblCourseExams)
                //    .HasForeignKey(d => d.CourseId)
                //    .HasConstraintName("FK_tblCourseExams_tblCourses");
            });

            modelBuilder.Entity<CourseExamDetailModel>(entity =>
            {
                entity.ToTable("tblCourseExamDetails");

                //entity.HasOne(d => d.Ce)
                //    .WithMany(p => p.tblCourseExamDetails)
                //    .OnDelete(DeleteBehavior.Cascade)
                //    .HasConstraintName("FK_tblCourseExamDetails_tblCourseExams1");
            });

            modelBuilder.Entity<ExamModel>(entity =>
            {
                entity.ToTable("tblExams");

                entity.Property(e => e.Finishdate)
                    .HasColumnType("datetime");

                entity.Property(e => e.LastAccess)
                    .HasColumnType("datetime");

                entity.Property(e => e.Startdate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.StudentMark)
                    .HasColumnType("real")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Totalmark)
                    .HasColumnType("real")
                    .HasColumnName("TotalMark");

                entity.HasOne(d => d.StudentCourse)
                    .WithMany(p => p.tblExams)
                    .HasForeignKey(d => d.SCID)
                    .HasConstraintName("FK_tblExams_tblStudentCourses");
            });

            modelBuilder.Entity<ExamdetailModel>(entity =>
            {
                entity.ToTable("tblExamdetail");

                entity.Property(e => e.Optionid)
                    .HasColumnName("OptionId")
                    .HasDefaultValueSql("((1))");

                entity.HasOne(d => d.Exam)
                    .WithMany(p => p.tblExamdetails)
                    .HasForeignKey(d => d.ExamId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblExamdetail_tblExams");
            });

            modelBuilder.Entity<JoinRequestModel>(entity =>
            {
                entity.HasKey(e => e.JRID);

                entity.ToTable("tblJoinRequests");

                entity.Property(e => e.Cdate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");


                entity.Property(e => e.StatusId)
                    .HasDefaultValueSql("((0))")
                    .HasComment("0 : New   \r\n1: Accepted\r\n    2: Rejicted");

                entity.HasOne(p => p.Course).WithMany(c => c.JosinRequerMent).OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_tblJoinRequests_tblCourses");
                entity.HasOne(p => p.Student).WithMany(c => c.JoinRequestModels).OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_tblJoinRequests_tblStudents");


            });


            modelBuilder.Entity<OptionModel>(entity =>
            {
                entity.ToTable("tblOptions");

                entity.HasOne(d => d.Question)
                    .WithMany(p => p.tblOptions)
                    .HasForeignKey(d => d.QuestionId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblOptions_tblChoices");
            });

            modelBuilder.Entity<QuestionModel>(entity =>
            {
                entity.ToTable("tblQuestions");

                entity.HasOne(d => d.Course)
                    .WithMany(p => p.tblQuestions)
                    .HasForeignKey(d => d.CourseId)
                     .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblQuestions_tblCourses");

                entity.HasOne(d => d.QuestionType)
                    .WithMany(p => p.tblQuestions)
                    .HasForeignKey(d => d.TypeId)
                     .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblChoices_tblquestionType");
            });

            modelBuilder.Entity<PostModel>(entity =>
            {
                entity.ToTable("tblPostModels");

                entity.HasOne(d => d.Course)
                    .WithMany(p => p.PostModels)
                    .HasForeignKey(d => d.CourseId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblPostModels_tblCourses");

            });
            modelBuilder.Entity<Homwork>(entity =>
            {

                entity.ToTable("tblHomworks");

                entity.HasOne(p => p.Student)
                .WithMany(c => c.Homworks)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_tblHomworks_tblStudents");


                entity.HasOne(p => p.post)
                .WithMany(c => c.Homworks)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_tblHomworks_tblPostModels");


            });
            modelBuilder.Entity<UploadFileHW>(entity =>
            {

                entity.ToTable("tblUploadFileHWs");



                entity.HasOne(p => p.Hw)
                .WithMany(c => c.FileHWs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_tblUploadFileHWs_tblHomworks");


            });



            modelBuilder.Entity<CommentModel>(entity =>
            {
                entity.ToTable("tblCommentModels");

                entity.HasOne(d => d.Post)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.PostId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblCommentModels_tblPostModels");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.commentModels)
                    .HasForeignKey(d => d.userId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_tblCommentModels_tblUsers");
            });


            modelBuilder.Entity<FileModel>(entity =>
            {
                entity.ToTable("tblFileModel");

                entity.HasOne(d => d.Post)
                    .WithMany(p => p.FilesModel)
                    .HasForeignKey(d => d.PostId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblFileModel_tblPostModels");


            });



            modelBuilder.Entity<ReplayModel>(entity =>
            {
                entity.ToTable("tblReplayModel");

                entity.HasOne(d => d.Comment)
                    .WithMany(p => p.ReplayModels)
                    .HasForeignKey(d => d.CommentId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_tblReplayModel_tblCommentModels");



                entity.HasOne(d => d.User)
                    .WithMany(p => p.ReplayModels)
                    .HasForeignKey(d => d.userId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_tblReplayModel_tblUsers");

                entity.HasOne(d => d.posts)
                .WithMany(p => p.ReplayModels)
                .HasForeignKey(d => d.postId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_tblReplayModel_tblPostModels");
            });

            modelBuilder.Entity<RegionModel>(entity =>
            {
                entity.ToTable("tblRegion");
            });

            modelBuilder.Entity<SpecialtyModel>(entity =>
            {
                entity.ToTable("tblSpecialties");

                entity.Property(e => e.Title)
                    .HasMaxLength(100)
                    .HasColumnName("Title");
            });

            modelBuilder.Entity<StudentModel>(entity =>
            {
                entity.ToTable("tblStudent");

                entity.HasOne(d => d.UserModel)
                   .WithOne(p => p.Student)
                   .HasForeignKey<StudentModel>(d => d.StudentId)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("FK_tblUsers_tblStudent");
            });

            modelBuilder.Entity<StudentCourseModel>(entity =>
            {
                entity.HasKey(e => e.SCID);

                entity.ToTable("tblStudentCourses");

                entity.Property(e => e.Cdate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                //entity.HasOne(d => d.Course)
                //   .WithMany(p => p.tb)
                //   .HasForeignKey(d => d.CourseId)
                //   .HasConstraintName("FK_tblStudentCourses_tblCourses");

                //entity.HasOne(d => d.Student)
                //    .WithMany(p => p.tblStudentCourses)
                //    .HasForeignKey(d => d.StudentId)
                //    .OnDelete(DeleteBehavior.ClientSetNull)
                //    .HasConstraintName("FK_tblStudentCourses_tblStudent");
            });

            modelBuilder.Entity<TeacherModel>(entity =>
            {
                entity.ToTable("tblTeacher");

                entity.HasOne(d => d.UserModel)
                  .WithOne(p => p.Teacher)
                  .HasForeignKey<TeacherModel>(d => d.TeacherId)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_tblUsers_tblTeacher");

            });

            modelBuilder.Entity<UserModel>(entity =>
            {
                //entity.ToTable("tblUsers");

                entity.Property(e => e.Dob)
                    .HasColumnType("date");

                entity.Property(e => e.Fullname)
                    .IsUnicode(false);

                entity.Property(e => e.CDate)
                    .HasColumnType("datetime")
                    .HasColumnName("CDate")
                    .HasDefaultValueSql("(getdate())");


            });

            modelBuilder.Entity<QuestionTypeModel>(entity =>
            {
                //entity.HasKey(e => e.Id);

                entity.ToTable("tblquestionType");

                entity.Property(e => e.Type)
                    .HasMaxLength(20)
                    .HasColumnName("Type");

                entity.Property(e => e.Active)
                    .HasColumnName("Active")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.Order).HasColumnName("Order");

                entity.Property(e => e.TypeA)
                    .HasMaxLength(50)
                    .HasColumnName("TypeA");
            });
            //   modelBuilder.Ignore<ShowExamVM>();
            //modelBuilder.Entity<StudentMarkVM>().HasNoKey();
            modelBuilder.Ignore<StudentMarkVM>();

            //OnModelCreatingPartial(modelBuilder);

            Seed(modelBuilder);
        }



        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CertficateModel>().HasData(
              new CertficateModel { Id = 1, Cirtificate = " Kindergarten", Level = 1, Active = true },
               new CertficateModel { Id = 2, Cirtificate = " Primary School", Level = 1, Active = true },
                new CertficateModel { Id = 3, Cirtificate = " Middle School", Level = 1, Active = true },
                 new CertficateModel { Id = 4, Cirtificate = " High School", Level = 1, Active = true },
                   new CertficateModel { Id = 5, Cirtificate = "Diploma", Level = 2, Active = true },
                     new CertficateModel { Id = 6, Cirtificate = "Bachelor's Degree", Level = 2, Active = true },
                       new CertficateModel { Id = 7, Cirtificate = "Master's Degree", Level = 2, Active = true },
                        new CertficateModel { Id = 8, Cirtificate = "PhD (Doctorate)", Level = 2, Active = true }
            );


            modelBuilder.Entity<UserGroupModel>().HasData(
                new UserGroupModel { Id = 1, Group = "Admin" },
                 new UserGroupModel { Id = 2, Group = "Teacher" },
                  new UserGroupModel { Id = 3, Group = "Student" }
            );

            modelBuilder.Entity<RegionModel>().HasData(
                new RegionModel { Id = 1, Region = "Gaza", ARegion = "غزة" },
                 new RegionModel { Id = 2, Region = "North Gaza", ARegion = "شمال غزة" },
                 new RegionModel { Id = 3, Region = "Middle", ARegion = "المنطقة الوسطى " },
                 new RegionModel { Id = 4, Region = "South", ARegion = "المنطقة الجنوبية " }

             );

            modelBuilder.Entity<QuestionTypeModel>().HasData(
      new QuestionTypeModel { Id = 1, Type = "True/False", TypeA = "صح ام خطأ", Active = true, Order = 1 },
      new QuestionTypeModel { Id = 2, Type = "Multiple Choice", TypeA = "اختيار متعدد", Active = true, Order = 2 },
      new QuestionTypeModel { Id = 3, Type = "Essay", TypeA = "مقالي", Active = true, Order = 3 },
      new QuestionTypeModel { Id = 4, Type = "Matching Question", TypeA = "سؤال وصل", Active = true, Order = 4 }
  );


            modelBuilder.Entity<LanguageModel>().HasData(
             new LanguageModel() { Id = 1, Language = "English" },
             new LanguageModel() { Id = 2, Language = "Arabic" }

             );

            modelBuilder.Entity<SemesterModel>().HasData(
            new SemesterModel() { Id = 1, Semester = "First " },
            new SemesterModel() { Id = 2, Semester = "Secend " },
            new SemesterModel() { Id = 3, Semester = "Summer" }


        );


            modelBuilder.Entity<NotificationTypeModel>().HasData(
      new NotificationTypeModel { Id = 1, Title = "Join Course", IconCode = "bi bi-person-plus-fill" },
      new NotificationTypeModel { Id = 2, Title = "Accept Course ", IconCode = "bi bi-check-circle-fill" },
      new NotificationTypeModel { Id = 3, Title = "Exam ", IconCode = "bi bi-file-earmark-text-fill" },
      new NotificationTypeModel { Id = 4, Title = "HomeWork", IconCode = "bi bi-pencil-square" },
      new NotificationTypeModel { Id = 5, Title = "general notification", IconCode = "bi bi-bell-fill" }

      );



        }



    }
}
