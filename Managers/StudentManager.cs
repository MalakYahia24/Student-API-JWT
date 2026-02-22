using studentApi.DTO;
using studentApi.Models.Entities;
using Microsoft.EntityFrameworkCore;
using studentApi.Models;

namespace studentApi.Managers
{
    public class StudentManager
    {
        private StudentDBConnect DBContext;
        public StudentManager(StudentDBConnect myDBContext)
        {
            DBContext= myDBContext;
        }

        public List<Student> GetStudents()
        {
            return DBContext.Students.ToList();
        }

        public Student? GetStudentById(int id) {
            return DBContext.Students.Include(x =>x.Department).FirstOrDefault(x=>x.ID==id);
        }

        public List<Student> GetStudentByName(string name)
        {
            return DBContext.Students.Where(x=>x.Name==name).ToList();
        }

        public void AddStudent(Student student)
        {
            DBContext.Students.Add(student);
            DBContext.SaveChanges();
        }
    }
}
