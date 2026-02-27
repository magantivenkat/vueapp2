using GoRegister.ApplicationCore.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Registration.Models
{
    public class ReviewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public FieldTypeEnum FieldTypeId { get; set; }
        public string DefaultValue { get; set; }
        public int SortOrder { get; set; }
        public string DataTag { get; set; }
        public string Value { get;set; }
    }

    public class ReviewDetails
    {
        public int FormId { get; set; }
        public int UserId { get; set; }
        public int UserFormResponseId { get; set; }
        public string ApproverEmail { get;set; }
        public string Comments { get; set; }   
        public string Status { get; set; }
        public List<ReviewModel> Response { get; set; }

        public bool isTPNCountry { get; set; }
        public string TPNClientEmails { get; set; }
        public string EventName { get; set; }

    }
        

}
