using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace GoRegister.ApplicationCore.Domain.Approval
{
    public class ApproverDetailsModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Select Approver")]
        [checkApproverselect(ErrorMessage = "Select Approver")]
        public int ApprovalFieldId { get; set; }
        public string ApproverSet { get; set; }
        [Required(ErrorMessage = "First Name Required")]        
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name Required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Enter an email address")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }
        public int ProjectId { get; set; }  
        public int? CreatedBy { get; set; }
        public DateTime? DateCreated { get; set; }
        public bool? isActive { get; set; }  
        
    }
}
