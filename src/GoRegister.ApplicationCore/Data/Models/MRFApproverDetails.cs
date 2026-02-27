using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Data.Models
{
    public class MRFApproverDetails
    {
        [Key]
        public int Id
        {
            get;
            set;
        }

        public int ApprovalFieldId
        {
            get;
            set;
        }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ApproverEmail { get; set; }

        public int ProjectId
        {
            get;
            set;
        }

        public DateTime? DateCreated
        {
            get;
            set;
        }

        public int? CreatedBy
        {
            get; set;
        }
        public bool IsActive { get; set; }

    }
}
