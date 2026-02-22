namespace studentApi.Models.Entities
{
    public class Student
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public int? Age { get; set; }

        public int? DepartmentID { get; set; }

        public Department Department { get; set; }

        public int? ChairId { get; set; }

        public Chair Chair { get; set; }

        public List<StudentCourses> Courses { get; set; }


    }
}
