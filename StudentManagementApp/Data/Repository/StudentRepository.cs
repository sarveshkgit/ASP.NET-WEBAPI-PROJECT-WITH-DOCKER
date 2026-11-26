using Dapper;
using StudentManagementApp.Models;
using StudentManagementApp.Models.Interfaces;

namespace StudentManagementApp.Data.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly IDapperDbContext _dapper;
        public StudentRepository(IDapperDbContext dapper)
        {
            _dapper = dapper;
                
        }
        public StudentModelResponse Add(StudentModelRequest viewModel)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Name", viewModel.Name, System.Data.DbType.String);
            dynamicParameters.Add("@FatherName", viewModel.FatherName, System.Data.DbType.String);
            dynamicParameters.Add("@MobileNo", viewModel.MobileNo, System.Data.DbType.String);
            dynamicParameters.Add("@EmailId", viewModel.EmailId, System.Data.DbType.String);

            return _dapper.ExecuteGet<StudentModelResponse>("InsertStudentsDetails", dynamicParameters);
        }

        public IEnumerable<StudentModelResponse> GetAll()
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            return _dapper.ExecuteGetAll<StudentModelResponse>("GetAllStudents", dynamicParameters);

        }

        public StudentModelResponse GetbyId(int Id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Id", Id, System.Data.DbType.Int32);
            return _dapper.ExecuteGet<StudentModelResponse>("GetStudentbyId", dynamicParameters);

        }
    }
}
