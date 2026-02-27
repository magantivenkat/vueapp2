using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Approval
{
    public class ApprovalRuleModel
    {
        public int Id { get; set; }
        public string? ClientUuid { get; set; }
        [Required(ErrorMessage = "Select Approver")]
        [checkApproverselect(ErrorMessage = "Select Approver")]       
        public int ApprovalFieldId { get; set; }
        public string Approver { get; set; }
        [Required (ErrorMessage = "Atleast one Approver EmailId required")]       
        public string? ApproverEmailIds { get; set; }
       // [Required(ErrorMessage = "Approving Rule conditions required")]
        public string? ApprovalRuleDetails { get; set; }
        public string? ApprovalRuleDisplay { get; set; }
        public string? DateCreated { get; set; }
        public int? CreatedBy { get; set; }
        public string? DateModified { get; set; }
        public int? ModifiedBy { get; set; }
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public int ProjectId { get; set; }      
    }

    public class checkApproverselect : ValidationAttribute
    {
        public int approverId;
     

        public checkApproverselect()
        {          
           
        }

        public override bool IsValid(object value)
        {
            int Value = (int)value;
            if (Value==0)
            {
                return false;
            }
            return true;
        }
    }
}
