using SecondCoreDemo.Models;

namespace SecondCoreDemo.Services
{
    public interface IStudentService
    {
        // 获取全部学生
        List<StudentViewModel> GetAll();
        // 根据id获取单个学生
        StudentViewModel? GetById(int id);

        void Add(StudentViewModel stu);

        bool Update(StudentViewModel stu);

        bool Delete(int id);
    }
}
