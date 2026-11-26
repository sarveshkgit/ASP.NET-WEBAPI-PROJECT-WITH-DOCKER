using StudentManagementApp.Models;

namespace StudentManagementApp.Services
{
    public interface IStudentInterface
    {
        StudentModelResponse Add(StudentModelRequest viewModel);
        StudentModelResponse GetbyId(int Id);
        IEnumerable<StudentModelResponse> GetAll();
    }
}
