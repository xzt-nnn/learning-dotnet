namespace SecondCoreDemo.Models
{
    public class StudentViewModel
    {
        public StudentViewModel()
        {
        }

        public StudentViewModel(int id, string studentName, int age, string major)
        {
            Id = id;
            StudentName = studentName;
            Age = age;
            Major = major;
        }

        public int Id { get; set; }
        public string StudentName { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }
    }
}
