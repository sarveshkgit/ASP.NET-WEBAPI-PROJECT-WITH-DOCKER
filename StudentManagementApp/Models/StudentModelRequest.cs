using System.ComponentModel.DataAnnotations;

namespace StudentManagementApp.Models
{
    public class StudentModelRequest
    {
        [Required(ErrorMessage = "Required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Required")]
        public string FatherName { get; set; }
        [Required(ErrorMessage = "Required")]
        public string MobileNo { get; set; }
        [Required(ErrorMessage = "Required")]
        public string EmailId { get; set; }
    }
}
