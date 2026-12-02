using System.ComponentModel.DataAnnotations;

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

        [Required(ErrorMessage ="姓名不能为空")]
        public string StudentName { get; set; }
        [Range(10,50,ErrorMessage ="年龄必须在10~50之间")]
        public int Age { get; set; }

        [Required(ErrorMessage = "专业不能为空")]
        public string Major { get; set; }
    }
}
