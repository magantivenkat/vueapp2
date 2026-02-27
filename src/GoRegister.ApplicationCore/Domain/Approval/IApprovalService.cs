using AutoMapper;
using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Enums;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Countries;
using GoRegister.ApplicationCore.Domain.Registration.Framework;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using GoRegister.ApplicationCore.Framework;
using GoRegister.ApplicationCore.Framework.Domain;
using GoRegister.ApplicationCore.Framework.Multitenancy;
using GoRegister.ApplicationCore.Helpers;
using GoRegister.ApplicationCore.Services.Email;
using Hangfire;
using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.Approval
{
    public interface IApprovalService
    {
        Task<IEnumerable<ApproverModel>> GetApprovers(int projectId);
        Task<IEnumerable<string>> GetFilters(int projectId);
        Task<List<filter>> GetFilterJson(int projectId);
        Task<int> AddRule(MRFApprovalRuleDetails model);
        Task<IEnumerable<ApprovalRuleModel>> GetApprovalRules(int projectId);
        Task DeleteRule(int Id);
        Task<IEnumerable<ApproverModel>> GetApproversforDetailsEntry(int projectId);
        Task<IEnumerable<ApproverDetailsModel>> GetApproversSet(int projectId);
        Task<int> SaveApprover(MRFApproverDetails model);
        Task<ApproverDetailsModel> GetApproversSetbyId(int Id, int projectId);
        Task DeleteApprover(int Id);
        Task<string> GetEmailidsbyApproverId(string Id);
        Task ApprovalRemiderBackgroundProcess();
        Task <bool> CheckDuplicateApprover(ApproverDetailsModel dto, int projectId);
        void ScheduleRecurringJob();
    }

    public class ApprovalService : IApprovalService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEnumerable<IFormDriver> _formDrivers;
        private readonly IMapper _mapper;
        private readonly IProjectSettingsAccessor _projectSettingsAccessor;
        private readonly ICountryCacheService _countryCacheService;
        private readonly IConfiguration _configuration;
        private readonly IEmailSendingService _emailSendingService;
        private readonly ITenantAccessor _tenantAccessor;
        public ApprovalService(ApplicationDbContext context, IEnumerable<IFormDriver> formDrivers, IMapper mapper, IProjectSettingsAccessor projectSettingsAccessor, ICountryCacheService countrycacheservice, IConfiguration configuration, IEmailSendingService emailSendingService, ITenantAccessor tenantAccessor)
        {
            _context = context;
            _formDrivers = formDrivers;
            _mapper = mapper;
            _projectSettingsAccessor = projectSettingsAccessor;
            _countryCacheService = countrycacheservice;
            _configuration = configuration;
            _emailSendingService = emailSendingService;
            _tenantAccessor = tenantAccessor;
        }

        public async Task<IEnumerable<ApproverModel>> GetApprovers(int projectId)
        {
            var approvers = await _context.Fields.Where(f => f.ProjectId == projectId && f.IsDeleted == false && ((int)f.FieldTypeId == 20 || (int)f.FieldTypeId == 21 || (int)f.FieldTypeId == 22)).Select(a => new ApproverModel { Id = a.Id, Name = a.Name }).ToListAsync();
            var existApp = await _context.MRFApprovalRuleDetails.Where(f => f.ProjectId == projectId && f.IsActive == true).ToListAsync();
            foreach (var exApp in existApp)
            {
                approvers.Remove(approvers.SingleOrDefault(a => a.Id == exApp.ApprovalFieldId));
            }
            return approvers;
        }
        public async Task<IEnumerable<ApproverModel>> GetApproversforDetailsEntry(int projectId)
        {
            var approvers = await _context.Fields.Where(f => f.ProjectId == projectId && f.IsDeleted == false && ((int)f.FieldTypeId == 20 || (int)f.FieldTypeId == 21 || (int)f.FieldTypeId == 22)).Select(a => new ApproverModel { Id = a.Id, Name = a.Name }).ToListAsync();
            return approvers;
        }
        public async Task<IEnumerable<ApproverDetailsModel>> GetApproversSet(int projectId)
        {
            try
            {
                var approverset = await _context.Fields.Where(f => f.ProjectId == projectId && f.IsDeleted == false && ((int)f.FieldTypeId == 20 || (int)f.FieldTypeId == 21 || (int)f.FieldTypeId == 22)).Select(a => new ApproverModel { Id = a.Id, Name = a.Name }).ToListAsync();

                var approvers = await _context.MRFApproverDetails.Where(f => f.ProjectId == projectId && f.IsActive == true).ToListAsync();
                List<ApproverDetailsModel> dtos = new List<ApproverDetailsModel>();
                foreach (var approver in approvers)
                {
                    var apset = approverset.Where(a => a.Id == approver.ApprovalFieldId).FirstOrDefault();
                    if (apset != null)
                    {
                        ApproverDetailsModel dto = new ApproverDetailsModel();
                        dto.Id = approver.Id;
                        dto.ApprovalFieldId = approver.ApprovalFieldId;
                        dto.ApproverSet = apset.Name;
                        dto.FirstName = approver.FirstName;
                        dto.LastName = approver.LastName;
                        dto.Email = approver.ApproverEmail;
                        dto.ProjectId = approver.ProjectId;
                        dto.CreatedBy = approver.CreatedBy;
                        dto.DateCreated = approver.DateCreated;
                        dto.isActive = approver.IsActive;
                        dtos.Add(dto);
                    }

                }
                return dtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ApproverDetailsModel> GetApproversSetbyId(int Id, int projectId)
        {
            var approver = await _context.MRFApproverDetails.Where(f => f.ProjectId == projectId && f.Id == Id).FirstOrDefaultAsync();

            ApproverDetailsModel dto = new ApproverDetailsModel();
            dto.Id = approver.Id;
            dto.ApprovalFieldId = approver.ApprovalFieldId;
            dto.FirstName = approver.FirstName;
            dto.LastName = approver.LastName;
            dto.Email = approver.ApproverEmail;
            //dto.ProjectId = approver.ProjectId;
            dto.CreatedBy = approver.CreatedBy;
            dto.DateCreated = approver.DateCreated;
            dto.isActive = approver.IsActive;

            return dto;
        }
        public async Task<string> GetEmailidsbyApproverId(string Id)
        {
            var approvers = await _context.MRFApproverDetails.Where(f => f.ApprovalFieldId == Convert.ToInt32(Id) && f.IsActive == true).ToListAsync();
            string emails = "";
            if (approvers.Count > 0)
            {
                foreach (var approver in approvers)
                {
                    emails = emails + approver.ApproverEmail + ",";
                }
                emails = emails.Remove(emails.Length - 1);
            }
            return emails;
        }
        public async Task<IEnumerable<string>> GetFilters(int projectId)
        {
            var filters = await _context.Fields.Where(f => f.ProjectId == projectId && f.IsDeleted == false && ((int)f.FieldTypeId == 20 || (int)f.FieldTypeId == 21 || (int)f.FieldTypeId == 22)).Select(a => a.Name).ToListAsync();
            return filters;
        }
        public async Task<List<filter>> GetFilterJson(int projectId)
        {
            try
            {
                var fields = await _context.Fields.Where(f => f.ProjectId == projectId && f.IsDeleted == false && f.EnableApproval == true).ToListAsync();
                List<filter> filters = new List<filter>();
                var countries = await _countryCacheService.GetCountries();
                foreach (var f in fields)
                {
                    filter filter = new filter();
                    filter.id = f.DataTag.ToString();
                    filter.label = f.Name;
                    switch (f.FieldTypeId)
                    {
                        case FieldTypeEnum.Budget:
                        case FieldTypeEnum.Textbox:
                        case FieldTypeEnum.TextSquare:
                            if (f.DataTag.Contains("Number"))
                            {
                                filter.type = "integer";
                                filter.input = "number";
                                filter.operators = new string[] { "equal", "not_equal", "less_or_equal", "greater_or_equal" };
                                filter.validation = new validations { step = 1 };
                                break;
                            }
                            else if (f.DataTag.Contains("Amount") || f.DataTag.Contains("Budget"))
                            {
                                filter.type = "double";
                                filter.input = "number";
                                filter.label = f.Name + " (in USD)";
                                filter.description = "This filter is \"unique\", it can be used only once";
                                filter.operators = new string[] { "equal", "not_equal", "less_or_equal", "greater_or_equal" };
                                filter.validation = new validations { step = 0.01f };
                            }
                            else
                            {
                                filter.type = "string";
                                filter.input = "text";
                                filter.operators = new string[] { "contains", "not_contains", "begins_with", "ends_with" };
                            }
                            break;
                        case FieldTypeEnum.Date:
                            filter.type = "date";
                            filter.operators = new string[] { "equal", "not_equal", "less_or_equal", "greater_or_equal", "between" };
                            filter.validation = new validations { format = "YYYY-MM-DD" };
                            filter.plugin = "datepicker";
                            filter.plugin_config = new pluginconfig { format = "yyyy-mm-dd", todayBtn = "linked", todayHighlight = true, autoclose = true };
                            break;
                        case FieldTypeEnum.RadioButton:
                            filter.type = "integer";
                            filter.input = "select";
                            if (f.DataTag == "Areyourdatesordestinationflexible?")
                            {
                                filter.operators = new string[] { "equal" };
                            }
                            else
                            {
                                filter.operators = new string[] { "equal", "not_equal" };
                            }
                            var rvals = await _context.FieldOptions.Where(op => op.FieldId == f.Id).Select(o => new { o.Id, o.Description }).ToListAsync();
                            //filter.value = new Dictionary<int, string> { { 1, "Yes" }, { 0, "No" } };
                            filter.values = rvals.ToDictionary(rvals => "[" + rvals.Description + "~" + rvals.Id.ToString() + "]", rvals => rvals.Description);
                            break;
                        case FieldTypeEnum.Checkbox:
                            filter.type = "integer";
                            filter.input = "checkbox";
                            if (f.DataTag == "Areyourdatesordestinationflexible?")
                            {
                                filter.operators = new string[] { "equal" };
                            }
                            else
                            {
                                filter.operators = new string[] { "equal", "not_equal" };
                            }
                            var cvals = await _context.FieldOptions.Where(op => op.FieldId == f.Id).Select(o => new { o.Id, o.Description }).ToListAsync();
                            //filter.value = new Dictionary<int, string> { { 1, "Yes" }, { 0, "No" } };
                            filter.values = cvals.ToDictionary(cvals => "[" + cvals.Description + "~" + cvals.Id.ToString() + "]", cvals => cvals.Description);
                            break;

                        case FieldTypeEnum.MRFDestination:
                            filter.type = "string";
                            filter.input = "select";
                            filter.operators = new string[] { "contains", "not_contains" };
                            filter.values = countries.ToDictionary(countries => countries.Name, countries => countries.Name);
                            break;
                        case FieldTypeEnum.MRFRequestorCountry:
                            filter.type = "string";
                            filter.input = "select";
                            filter.operators = new string[] { "equal", "not_equal" };
                            var reqCountry = await _context.MRFServiceCountryMapping.Where(p => p.ProjectId == projectId && p.IsActive == true).ToListAsync();
                            filter.values = reqCountry.ToDictionary(countries => "[" + countries.RequestCountry + "~" + countries.RequestCountryId + "]", countries => countries.RequestCountry);
                            break;
                        case FieldTypeEnum.Country:
                        case FieldTypeEnum.MRFServicingCountry:
                            filter.type = "string";
                            filter.input = "text";
                            filter.operators = new string[] { "equal", "not_equal" };
                            break;
                    }
                    filters.Add(filter);
                }
                return filters;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, " [Error in IApprovalService]:" + ex.Message);
                throw;
            }
        }
        public async Task<int> AddRule(MRFApprovalRuleDetails model)
        {
            try
            {
                _context.MRFApprovalRuleDetails.Add(model);
                var result = await _context.SaveChangesAsync();
                return result;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return 0;
            }

        }

        public async Task<IEnumerable<ApprovalRuleModel>> GetApprovalRules(int projectId)
        {
            var model = await _context.MRFApprovalRuleDetails.Where(a => a.ProjectId == projectId && a.IsActive == true).ToListAsync();
            List<ApprovalRuleModel> dtos = new List<ApprovalRuleModel>();
            foreach (var rule in model)
            {
                ApprovalRuleModel dto = new ApprovalRuleModel();
                dto.Id = rule.MRFApprovalId;
                dto.ProjectId = rule.ProjectId;
                dto.IsActive = rule.IsActive;
                dto.ApprovalRuleDetails = rule.ApprovalRuleDetails;
                dto.ApprovalRuleDisplay = rule.FieldDisplayValue;
                dto.ApprovalFieldId = rule.ApprovalFieldId;
                dto.ClientUuid = rule.ClientUuid;
                dto.Approver = await _context.Fields.Where(f => f.Id == rule.ApprovalFieldId).Select(x => x.Name).SingleOrDefaultAsync();
                dtos.Add(dto);

            }
            return dtos;

        }
        public async Task DeleteRule(int Id)
        {
            try
            {
                var dto = await _context.MRFApprovalRuleDetails.SingleOrDefaultAsync(i => i.MRFApprovalId == Id);
                dto.IsActive = false;
                _context.Update(dto);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int> SaveApprover(MRFApproverDetails model)
        {
            try
            {
                if (model.Id == 0)
                {
                    _context.MRFApproverDetails.Add(model);
                }
                else
                {
                    var edit = await _context.MRFApproverDetails.Where(a => a.Id == model.Id).FirstOrDefaultAsync();
                    edit.FirstName = model.FirstName;
                    edit.LastName = model.LastName;
                    edit.ApproverEmail = model.ApproverEmail;
                    edit.ApprovalFieldId = model.ApprovalFieldId;
                    _context.MRFApproverDetails.Update(edit);
                }

                var result = await _context.SaveChangesAsync();
                return result;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return 0;
            }

        }

        public async Task DeleteApprover(int Id)
        {
            try
            {
                var dto = await _context.MRFApproverDetails.SingleOrDefaultAsync(i => i.Id == Id);
                dto.IsActive = false;
                _context.Update(dto);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void ScheduleRecurringJob()
        {
            var AprvRemEmailServiceConfig = _configuration.GetSection("ApprovalReminderJobSchedule");
            RecurringJob.AddOrUpdate(
                "ApprovalReminderJobSchedule", 
                () => ApprovalRemiderBackgroundProcess(),
                AprvRemEmailServiceConfig["CronString"], new RecurringJobOptions{
                    MisfireHandling = MisfireHandlingMode.Ignorable
                });
         
        }
        public async Task ApprovalRemiderBackgroundProcess()
        {
            ProjectTenant _projectTenant = new ProjectTenant();
            var defaulProject = await _context.Projects.SingleOrDefaultAsync(p => p.Name.Trim() == Constants.DefaultEmailTemplateProjectName);
            _projectTenant.Id = defaulProject.Id;
            _tenantAccessor.SetTenant(_projectTenant);
            int id = 0;
            var mrfFromEmailId = this._configuration.GetSection("MRFNotifications")["MRFSubmisionFromEmailId"];
            if (DateTime.UtcNow.Date.DayOfWeek != DayOfWeek.Sunday && DateTime.UtcNow.Date.DayOfWeek != DayOfWeek.Saturday)
                try
                {
                    var mapperList = await _context.MRFApprvalMAPWithUFR.FromSqlRaw(@"Select m.* from MRFClientResponseDetails r inner join 
                                                                        MRFApprvalMAPWithUFR m on r.UserGUID=m.UserGUID
                                                                        where (m.Status='Pending Approval') and m.UserFormResponseId Not in 
                                                                        (select UserFormResponseId from MRFApprovalActionDetails) and m.Reminder<>0 and m.Reminder is not NULL and r.EnableApproval=1").ToListAsync();
                    foreach (var map in mapperList)
                    {
                        if (map.ApproverLink != null && map.ApproverLink != string.Empty)
                        {
                            
                            var data = map.ApproverLink.Split(" || ", StringSplitOptions.RemoveEmptyEntries);
                            string link = data[0];
                            string emailids = data[1];
                            var emailList = emailids.Split(";", StringSplitOptions.RemoveEmptyEntries);
                            var emailTemplateApprv = await _context.EmailTemplates.Include(e => e.Email).Where(e => e.ProjectId == map.ProjectId && e.Email.Name == "MRF Approver Reminder Email" && e.LanguageCode==map.LanguageCode).FirstOrDefaultAsync();
                            var emailnotificationApprv = await _context.Emails.SingleOrDefaultAsync(x => x.ProjectId == map.ProjectId && x.Name == "MRF Approver Reminder Email" && x.LanguageCode==map.LanguageCode);
                            string eventName = map.EventName;
                            var client = await _context.Clients.SingleOrDefaultAsync(c => c.ClientUuid == map.ClientGUID);
                            string clientName = client.Name;
                            DateTime Createdat = Convert.ToDateTime(map.DateCreated);
                            bool sendEmail = false;
                            int diff = 0;
                            if (Createdat.Date.AddDays(Convert.ToDouble(map.Reminder)) <= DateTime.UtcNow.Date)
                            {
                                sendEmail = true;
                                if(map.Reminder==2)
                                {
                                    diff= (DateTime.UtcNow.Date - Createdat.Date).Days - 2;
                                }
                            }
                            if (sendEmail)
                            {
                                foreach (var email in emailList)
                                {
                                    var apdata = email.Split(",", StringSplitOptions.RemoveEmptyEntries);
                                    StringBuilder emailbody = new StringBuilder(emailTemplateApprv.BodyHtml);
                                    var approver = await _context.MRFApproverDetails.Where(a => a.ApprovalFieldId == Convert.ToInt32(apdata[1]) && a.IsActive == true && a.ProjectId == map.ProjectId && a.ApproverEmail == apdata[0].Trim()).FirstOrDefaultAsync();
                                    if (approver != null)
                                    {
                                        emailbody.Replace("[UserName]", approver.FirstName + " " + approver.LastName);
                                        emailbody.Replace("[MRFEventName]", eventName);
                                        emailbody.Replace("[click Here]", "<a href='" + link + "&info=" + apdata[0] + ":" + map.UserFormResponseId + "'>Click Here</a>");
                                        emailbody.Replace("[Company Name]", clientName);
                                        emailbody.Replace("&lt;", "<");
                                        emailbody.Replace("&gt;", ">");
                                        emailbody.Replace("<br>", "");
                                        emailbody.Replace("&nbsp;", "");
                                        var emailObject = new EmailObject
                                        {
                                            Subject = emailnotificationApprv.Subject.Replace("[client name]", clientName),
                                            Bcc = emailnotificationApprv.Bcc,
                                            //Cc = map.Email,
                                            Body = emailbody.ToString(),
                                            FromEmail = mrfFromEmailId.ToString(),
                                            FromEmailDisplayName = "MRF",
                                            To = apdata[0].ToString().TrimEnd(';')
                                        };
                                        await _emailSendingService.Send(emailObject);
                                        if (id != map.Id)
                                        {
                                            switch (map.Reminder)
                                            {
                                                case 2:
                                                    map.Reminder = 5 + diff;
                                                    break;
                                                case 5:
                                                    map.Reminder = 0;
                                                    break;
                                            }

                                            _context.MRFApprvalMAPWithUFR.Update(map);
                                            await _context.SaveChangesAsync();
                                            id = map.Id;
                                        }
                                        Serilog.Log.Information(" [Info from ApprovalRemiderBackgroundProcess]: Reminder Email from link:'" + link + "&info=" + apdata[0] + ":" + map.UserFormResponseId + "' \nSent to Approver: " + approver.FirstName + " " + approver.LastName + " (" + apdata[0].ToString().TrimEnd(';') + ")");
                                    }
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Serilog.Log.Error(" [Error in ApprovalRemiderBackgroundProcess]:");
                    throw;
                }

        }

        public async Task<bool> CheckDuplicateApprover(ApproverDetailsModel dto, int projectId)
        {
            try
            {
                if (dto.Id == 0)
                {
                    var approver = await _context.MRFApproverDetails.Where(f => f.ProjectId == projectId && f.ApproverEmail.ToLower() == dto.Email.ToLower() && f.IsActive == true && f.ApprovalFieldId==dto.ApprovalFieldId).FirstOrDefaultAsync();
                    if (approver != null)
                    {
                        return true;
                    }else
                        return false;
                }
                else
                {
                    var approver = await _context.MRFApproverDetails.Where(f => f.ProjectId == projectId && f.ApproverEmail.ToLower() == dto.Email.ToLower() && f.IsActive == true && f.Id!=dto.Id && f.ApprovalFieldId == dto.ApprovalFieldId).FirstOrDefaultAsync();
                    if (approver != null)
                    {
                        return true;
                    }else
                        return false;
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}
