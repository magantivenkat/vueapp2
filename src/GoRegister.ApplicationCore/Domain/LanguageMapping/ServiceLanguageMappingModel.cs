using GoRegister.ApplicationCore.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace GoRegister.ApplicationCore.Domain.ServiceLanguageMapping
{
    public class ServiceLanguageMappingModel
    {
        public int MRFLanguageId { get; set; }
        public string? RequestLanguage { get; set; }
        public int ProjectId { get; set; }
        public int LanguageId { get; set; }
        public int SelectedLanguageId { get; set; }

        public string Smessage { get; set; }
        public string Rmessage { get; set; }
        public string AddEdit { get; set; }
        public bool IsActive { get; set; }

    }
}