using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GoRegister.ApplicationCore.Domain.CustomFieldResource
{
    public class CustomFieldResourceViewModel
    {
        public int ProjectId { get; set; }
        public int? MRFLanguageResourceId { get; set; } // null = new, not null = edit mode
        public int SelectedLanguageId { get; set; }
        public int SelectedFieldId { get; set; }
        public string LanguageResourceText { get; set; }
        public string DataTag { get; set; }
        public bool IsActive { get; set; }
        public List<SelectListItem> Languages { get; set; } = new();
        public List<SelectListItem> CustomFields { get; set; } = new();
        public List<CustomFieldResourceListItem> ExistingResources { get; set; } = new();
        public bool IsEditMode => MRFLanguageResourceId.HasValue;
        public string ValidationMessage { get; set; }
        public bool HasError => !string.IsNullOrEmpty(ValidationMessage);

        public class CustomFieldResourceListItem
        {
            public int Id { get; set; }  // MRFLanguageResource.Id
            public string LanguageName { get; set; }
            public string FieldName { get; set; }
            public string ResourceText { get; set; }
            public bool IsActive { get; set; }
        }
    }

    public class EditCustomFieldResourceViewModel
    {
        public int ProjectId { get; set; }
        public int MRFLanguageResourceId { get; set; }   // PK of MRFLanguageResource

        public int SelectedLanguageId { get; set; }
        public int SelectedFieldId { get; set; }

        public string LanguageResourceText { get; set; }
        public string DataTag { get; set; }
        public bool IsActive { get; set; }

        public List<SelectListItem> Languages { get; set; } = new();
        public List<SelectListItem> CustomFields { get; set; } = new();
    }


}