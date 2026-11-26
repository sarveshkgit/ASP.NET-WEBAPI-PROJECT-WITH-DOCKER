namespace StudentManagementApp.Models.Interfaces
{
    public interface IStudentRepository
    {
        StudentModelResponse Add(StudentModelRequest viewModel);
        StudentModelResponse GetbyId(int Id);
        IEnumerable<StudentModelResponse> GetAll();

    }
}
