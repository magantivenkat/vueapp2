using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Languages
{
    public class LanguageModel
    {
        public int Id
        {
            get;
            set;
        }
        public string LanguageName
        {
            get;
            set;
        }

        public string LanguageCode
        {
            get;
            set;
        }

        public bool IsActive
        {
            get;
            set;
        }
        public int SortOrder
        {
            get;
            set;
        }
    }
}