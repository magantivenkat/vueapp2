using GoRegister.ApplicationCore.Data.Models.Fields;
using GoRegister.ApplicationCore.Domain.Registration.Framework;
using GoRegister.ApplicationCore.Domain.Registration.Framework.Translators;
using System.Threading.Tasks;
using GoRegister.ApplicationCore.Data.Enums;
using OfficeOpenXml;
using GoRegister.ApplicationCore.Domain.Registration.Fields.Text;
using GoRegister.ApplicationCore.Domain.Registration.Framework.Models;
using System.ComponentModel.DataAnnotations;
using GoRegister.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using Microsoft.CodeAnalysis;
using GoRegister.ApplicationCore.Data.Models;
using System.Linq;
using System;

namespace GoRegister.ApplicationCore.Domain.Registration.Fields.Approver
{
    public class ApproverField1FormDriver : FormDriverBase<ApproverField1, string>
    {
        private readonly ApplicationDbContext _db;
        private readonly IProjectSettingsAccessor _projectSettingsAccessor;
        public ApproverField1FormDriver(ApplicationDbContext db, IProjectSettingsAccessor projectSettingsAccessor)
        {
            _db = db;
            _projectSettingsAccessor = projectSettingsAccessor;
        }
         protected override string OverrideName => "Approver1";
         protected override string DataTagFixed => "Approver1";
        public override FieldTypeEnum FieldType => FieldTypeEnum.Approver1;        

        public override IFormResponseTranslator<string> FormResponseTranslator => new StringFormResponseTranslator();

        public override DataStorageStrategyEnum StorageStrategy => DataStorageStrategyEnum.String;
        public override async Task<IFormDriverResult> Display(ApproverField1 field, FieldDisplayContext fieldDisplayContextMRF, int projectId = 0, string LangCode = null)
        {
            var model = new TextFieldDisplayModel();
            field.IsReadOnly = true;
            
            model.Type = "text-input";
            model.Build(field);
            return new FormDriverResult("_RegistrationFormTextField_New", model);
        }
        protected override void Process(ApproverField1 field, ResponseResult<string> response, FieldResponseContext context)
        {
            if (response.HasValue)
                context.SetStringValue(response.Value);
            else
                context.ClearStringValue();
        }
        public override ResponseResult<string> GetExcelResponse(ApproverField1 field, ExcelRange excelRange)
        {
            if (string.IsNullOrWhiteSpace(excelRange.Text))
            {
                return ResponseResult.Empty<string>();
            }

            return ResponseResult.Ok(excelRange.Text?.Trim());
        }
        public override object BuildUserResponses(UserResponseContext userResponseContextMRF)
        {
            var foResult = userResponseContextMRF.UserFormResponseMRF.GetStringValue(userResponseContextMRF.FieldId);
            if (foResult)
                return foResult.Value;

            return null;
        }
        public async override Task ValidateAsync(ApproverField1 field, ResponseResult<string> responseMRF, FormValidationContext formValidationContextMRF, FieldResponseContext responseContext)
        {
            // generally this should be redundant as we'll always make the email field mandatory but that property could be manually changed in the db
            //if (!responseMRF || string.IsNullOrWhiteSpace(responseMRF.Value))
            //{
            //    formValidationContextMRF.AddError("Please provide a valid email address");
            //    return;
            //}
            
            //var emails= responseMRF.Value.Split(';',System.StringSplitOptions.RemoveEmptyEntries);
            //foreach (var email in emails)
            //{
            //    if (!new EmailAddressAttribute().IsValid(email.Trim()))
            //    {
            //        formValidationContextMRF.AddError("Please provide a valid email address");
            //        return;
            //    }
            //}
            // for bulk upload we will run this check beforehand
            //if (responseContext.FormContext.FormExecutionFrom != FormExecutionFrom.BulkUpload)
            //{
            //    var settings = await _projectSettingsAccessor.GetAsync();
            //    // only validate email is unique if site doesn't allow duplicate email addresses and this is not a test user
            //    if (!responseContext.FormContext.UserFormResponseMRF.DelegateUser.IsTest &&
            //        !settings.AllowDuplicateEmails &&
            //        (await _db.Delegates.AnyAsync(e => e.ApplicationUser.NormalizedEmail == normalizedEmail && !e.IsTest))) // ignore test users, duplicates allowed
            //    {
            //        formValidationContextMRF.AddError("A user with this email already exists");
            //        return;
            //    }
            //}
        }

    }
}
