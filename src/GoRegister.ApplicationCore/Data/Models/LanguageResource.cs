using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoRegister.ApplicationCore.Data.Models
{
    public class LanguageResource
    {
        [Key]
        public int Id
        {
            get;
            set;
        }


        public string LanguageResourceText
        {
            get;
            set;
        }

        public int LanguageId
        {
            get;
            set;
        }

        public bool StandardField
        {
            get;
            set;
        }

        public int? ProjectId
        {
            get;
            set;
        }

        public bool IsActive { get; set; } = true;

        public string DataTag { get; set; }

		    public string ResourceType { get; set; }

		    public string LanguageCode { get; set; }


		// Navigation property
		[ForeignKey("LanguageId")]
        public Language Language { get; set; }

        public ICollection<MRFLanguageResource> MRFLanguageResources { get; set; }

    }

}