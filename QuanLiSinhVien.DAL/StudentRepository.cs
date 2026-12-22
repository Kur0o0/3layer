using Microsoft.EntityFrameworkCore;
using QuanLiSinhVien.DAL.Model;

namespace QuanLiSinhVien.DAL
{
    public class StudentRepository
    {
        public async Task KhoiTaoDatabaseAsync()
        {
            using var context = new QLSVDBcontext();
            if (context.Database.GetMigrations().Any())
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }
        }

        public async Task<List<Class>> LayDanhSachLopAsync()
        {
            using var context = new QLSVDBcontext();
            return await context.Classes
                .AsNoTracking()
                .OrderBy(l => l.ClassName)
                .ToListAsync();
        }

        public async Task<List<Student>> LayDanhSachAsync()
        {
            using var context = new QLSVDBcontext();
            return await context.Students
                .AsNoTracking()
                .Include(sv => sv.Class)
                .OrderBy(sv => sv.Id)
                .ToListAsync();
        }

        public async Task<List<Student>> LayDanhSachTheoDiemToiThieuAsync(double diemToiThieu)
        {
            using var context = new QLSVDBcontext();
            return await context.Students
                .AsNoTracking()
                .Include(sv => sv.Class)
                .Where(sv => sv.Grade >= diemToiThieu)
                .OrderByDescending(sv => sv.Grade)
                .ToListAsync();
        }

        public async Task<Student> ThemAsync(Student sv)
        {
            using var context = new QLSVDBcontext();
            context.Students.Add(sv);
            await context.SaveChangesAsync();
            return sv;
        }

        public async Task<bool> SuaAsync(Student svMoi)
        {
            using var context = new QLSVDBcontext();
            Student? sv = await context.Students.FindAsync(svMoi.Id);
            if (sv == null)
                return false;

            sv.FullName = svMoi.FullName;
            sv.Grade = svMoi.Grade;
            sv.ClassId = svMoi.ClassId;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> XoaAsync(int id)
        {
            using var context = new QLSVDBcontext();
            Student? sv = await context.Students.FindAsync(id);
            if (sv == null)
                return false;

            context.Students.Remove(sv);
            await context.SaveChangesAsync();

            bool conSinhVien = await context.Students.AnyAsync();
            if (!conSinhVien)
            {
                await context.Database.ExecuteSqlRawAsync(
                    "DBCC CHECKIDENT ('dbo.Students', RESEED, 0);");
            }

            return true;
        }
    }
}
