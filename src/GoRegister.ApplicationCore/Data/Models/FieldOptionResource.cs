using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GoRegister.ApplicationCore.Data.Models
{
	public class FieldOptionResource
	{
		[Key]
		public int Id
		{
			get;
			set;
		}


		public int ProjectId
		{
			get;
			set;
		}	
	

		public int FieldId
		{
			get;
			set;
		}

		public int FieldOptionId
		{
			get;
			set;
		}

		public string Description
		{
			get;
			set;
		}

		public string LanguageResourceText
		{
			get;
			set;
		}

		public string AdditionalInformation
		{
			get;
			set;
		}
		public int LanguageId
		{
			get;
			set;
		}

		public string LanguageCode
		{
			get;
			set;
		}

		public int SortOrder
		{
			get;
			set;
		}

		public bool IsDeleted
		{
			get;
			set;
		}

		public bool IsHidden
		{
			get;
			set;
		}

		




	}
}
