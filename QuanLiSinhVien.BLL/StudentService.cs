using QuanLiSinhVien.DAL;
using QuanLiSinhVien.DAL.Model;

namespace QuanLiSinhVien.BLL
{
    public class StudentService
    {
        private const double DiemDat = 5;
        private readonly StudentRepository _repository;

        public StudentService() : this(new StudentRepository())
        {
        }

        public StudentService(StudentRepository repository)
        {
            _repository = repository;
        }

        public Task KhoiTaoDatabaseAsync()
        {
            return _repository.KhoiTaoDatabaseAsync();
        }

        public Task<List<Class>> LayDanhSachLopAsync()
        {
            return _repository.LayDanhSachLopAsync();
        }

        public Task<List<Student>> LayDanhSachAsync()
        {
            return _repository.LayDanhSachAsync();
        }

        public Task<List<Student>> LayDanhSachDatAsync()
        {
            return _repository.LayDanhSachTheoDiemToiThieuAsync(DiemDat);
        }

        public Task<Student> ThemAsync(Student sv)
        {
            sv.FullName = sv.FullName.Trim();
            if (string.IsNullOrWhiteSpace(sv.FullName))
                throw new ArgumentException("Ho ten khong duoc de trong!");

            return _repository.ThemAsync(sv);
        }

        public Task<bool> SuaAsync(Student sv)
        {
            sv.FullName = sv.FullName.Trim();
            if (string.IsNullOrWhiteSpace(sv.FullName))
                throw new ArgumentException("Ho ten khong duoc de trong!");

            return _repository.SuaAsync(sv);
        }

        public Task<bool> XoaAsync(int id)
        {
            return _repository.XoaAsync(id);
        }
    }
}
