using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLiSinhVien.DAL.Model
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public double Grade { get; set; }

        public int? ClassId { get; set; }

        public Class? Class { get; set; }

        [NotMapped]
        public string ClassName => Class?.ClassName ?? "";
    }
}
