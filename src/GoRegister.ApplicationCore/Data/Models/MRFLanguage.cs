using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoRegister.ApplicationCore.Data.Models
{
    public class MRFLanguage
    {
        [Key]
        public int Id
        {
            get;
            set;
        }

        // Foreign key
        public int ProjectId
        {
            get;
            set;
        }

        // Foreign key   
        public int LanguageId
        {
            get;
            set;
        }
        public bool IsActive
        {
            get;
            set;
        } = true;

        // Navigation property
        [ForeignKey("LanguageId")]
        public Language Language { get; set; }

        // Navigation property
        [ForeignKey("ProjectId")]
        public Project Project { get; set; }



    }
}