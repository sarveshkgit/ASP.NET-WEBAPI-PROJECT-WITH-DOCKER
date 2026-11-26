using StudentManagementApp.Models;
using StudentManagementApp.Models.Interfaces;

namespace StudentManagementApp.Services
{
    public class StudentService : IStudentInterface
    {
        private readonly IStudentRepository _studentRepository;
        public StudentService(IStudentRepository studentRepository)
        {
                _studentRepository = studentRepository;
        }
        public StudentModelResponse Add(StudentModelRequest viewModel)
        {
            return _studentRepository.Add(viewModel);   
        }

        public IEnumerable<StudentModelResponse> GetAll()
        {
            return _studentRepository.GetAll();
        }

        public StudentModelResponse GetbyId(int Id)
        {
            return _studentRepository.GetbyId(Id);
        }
    }
}
