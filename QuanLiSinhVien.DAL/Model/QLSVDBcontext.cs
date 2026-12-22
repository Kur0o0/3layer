using Microsoft.EntityFrameworkCore;

namespace QuanLiSinhVien.DAL.Model
{
    public class QLSVDBcontext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                @"Server=localhost\SQLEXPRESS;Database=QuanLySinhVienBaiTap5;Trusted_Connection=True;TrustServerCertificate=True;",
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure();
                });
        }
    }
}
