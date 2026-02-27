using System.ComponentModel.DataAnnotations.Schema;

namespace GoRegister.ApplicationCore.Data.Models
{
    public class MRFLanguageResource
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public int FieldId { get; set; }
        public int LanguageResourceId { get; set; }

        public LanguageResource LanguageResource { get; set; }

        public string LanguageResourceText { get; set; }

        public int LanguageId { get; set; }

		// Navigation property
		[ForeignKey("FieldId")]
        public Field Field { get; set; }

        // Navigation property
        [ForeignKey("ProjectId")]
        public Project Project { get; set; }




    }
}