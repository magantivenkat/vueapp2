using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Data.Models
{
    public class MRFApprvalMAPWithUFR 
    {
        [Key]
        public int Id
        {
            get;
            set;
        }

        public int UserFormResponseId
        {
            get;
            set;
        }

        public string UserGUID
        {
            get;
            set;
        }

        public string ClientGUID
        {
            get;
            set;
        }

        public int UserId
        {
            get;
            set;
        }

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
        public string? Status { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string? ApproverLink { get; set; }
		public string? EventName { get; set; }

        public int? Reminder { get; set; }
        public string LanguageCode { get; set; }

    }
}
