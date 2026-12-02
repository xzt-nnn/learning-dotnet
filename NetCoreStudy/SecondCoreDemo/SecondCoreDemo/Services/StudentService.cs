using SecondCoreDemo.Models;

namespace SecondCoreDemo.Services
{
    public class StudentService:IStudentService
    {
        public static List<StudentViewModel> _students = new List<StudentViewModel>
            {
                new StudentViewModel { Id = 1, StudentName = "Alice", Age = 20 },
                new StudentViewModel { Id = 2, StudentName = "Bob", Age = 22 },
                new StudentViewModel { Id = 3, StudentName = "Charlie", Age = 21 }
            };
        public StudentService()
        {
        }

        public void Add(StudentViewModel stu)
        {
            // 简单自增ID
            int newId = _students.Max(s => s.Id) + 1;
            stu.Id = newId;
            _students.Add(stu);
        }

        public bool Delete(int id)
        {
            if (id < 0)
            {
                return false;
            }
            _students.RemoveAll(s => s.Id == id);
            return true;
        }

        public List<StudentViewModel> GetAll()
        {
            return _students;
        }
        public StudentViewModel? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public bool Update(StudentViewModel stu)
        {
            var old = _students.FirstOrDefault(s => s.Id == stu.Id);
            if (old == null)
            {
                return false;
            }
            old.StudentName = stu.StudentName;
            old.Age = stu.Age;
            old.Major = stu.Major;
            return true;
        }
    }
}
