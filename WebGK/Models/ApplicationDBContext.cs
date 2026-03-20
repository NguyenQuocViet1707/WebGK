using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace WebGK.Models
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // ⚠️ bắt buộc

            // Seed Category
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Công nghệ thông tin" },
                new Category { Id = 2, Name = "Kinh tế" },
                new Category { Id = 3, Name = "Ngoại ngữ" }
            );

            // Seed Course
            // Seed Course (15 môn)
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Name = "Lập trình C#", Credits = 3, Lecturer = "Nguyễn Văn A", CategoryId = 1, Image = "csharp.jpg" },
                new Course { Id = 2, Name = "ASP.NET Core MVC", Credits = 4, Lecturer = "Trần Thị B", CategoryId = 1, Image = "aspnet.jpg" },
                new Course { Id = 3, Name = "Cơ sở dữ liệu SQL", Credits = 3, Lecturer = "Lê Văn C", CategoryId = 1, Image = "sql.jpg" },
                new Course { Id = 4, Name = "Java cơ bản", Credits = 3, Lecturer = "Phạm Văn D", CategoryId = 1, Image = "java.jpg" },
                new Course { Id = 5, Name = "Python cơ bản", Credits = 3, Lecturer = "Hoàng Thị E", CategoryId = 1, Image = "python.jpg" },

                new Course { Id = 6, Name = "Thiết kế Web", Credits = 3, Lecturer = "Võ Văn F", CategoryId = 1, Image = "web.jpg" },
                new Course { Id = 7, Name = "Kinh tế vi mô", Credits = 2, Lecturer = "Trần Văn G", CategoryId = 2, Image = "micro.jpg" },
                new Course { Id = 8, Name = "Kinh tế vĩ mô", Credits = 2, Lecturer = "Nguyễn Thị H", CategoryId = 2, Image = "macro.jpg" },
                new Course { Id = 9, Name = "Marketing căn bản", Credits = 3, Lecturer = "Lê Văn I", CategoryId = 2, Image = "marketing.jpg" },
                new Course { Id = 10, Name = "Quản trị kinh doanh", Credits = 3, Lecturer = "Phạm Thị K", CategoryId = 2, Image = "business.jpg" },

                new Course { Id = 11, Name = "Tiếng Anh giao tiếp", Credits = 2, Lecturer = "Nguyễn Văn L", CategoryId = 3, Image = "english.jpg" },
                new Course { Id = 12, Name = "IELTS cơ bản", Credits = 2, Lecturer = "Trần Thị M", CategoryId = 3, Image = "ielts.jpg" },
                new Course { Id = 13, Name = "Tiếng Nhật N5", Credits = 2, Lecturer = "Lê Văn N", CategoryId = 3, Image = "japanese.jpg" },
                new Course { Id = 14, Name = "Tiếng Hàn cơ bản", Credits = 2, Lecturer = "Phạm Văn O", CategoryId = 3, Image = "korean.jpg" },
                new Course { Id = 15, Name = "Tiếng Trung cơ bản", Credits = 2, Lecturer = "Hoàng Thị P", CategoryId = 3, Image = "chinese.jpg" }
            );
        }
    }
}
