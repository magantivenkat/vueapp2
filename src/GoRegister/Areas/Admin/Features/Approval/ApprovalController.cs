using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Approval;
using GoRegister.ApplicationCore.Domain.Clients;
using GoRegister.ApplicationCore.Domain.Countries;
using GoRegister.ApplicationCore.Domain.Projects.Services;
using GoRegister.ApplicationCore.Domain.ServiceCountryMapping;
using GoRegister.ApplicationCore.Domain.Settings.Models;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using GoRegister.ApplicationCore.Framework;
using GoRegister.Areas.Admin.Controllers;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GoRegister.Areas.Admin.Features.Approval
{
    public class ApprovalController : ProjectAdminControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ISettingsService _settingsService;
        private readonly IClientService _clientservice;
        private readonly IApprovalService _approvalService;
        public static int ProjectId { get; set; }
        public static string ClientUuid { get; set; }
        public static int UserId { get; set; }
        public ApprovalController(IProjectService projectService, ISettingsService settingsService, IClientService clientService, IApprovalService approvalservice)
        {
            _projectService = projectService;
            _settingsService = settingsService;
            _clientservice = clientService;
            _approvalService = approvalservice;
        }
        [HttpGet]
        public async Task<IActionResult> AddRule()
        {
            var project = await _settingsService.GetSettingsAsync<GeneralSettingsModel>();
            var client = await _clientservice.GetClientById(project.ClientId);
            ClientUuid = client.ClientUuid;
            UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ProjectId = project.Id;
            await loadData();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddRule(string save,string delete,[FromForm] ApprovalRuleModel dto)
        {
            if (!string.IsNullOrEmpty(save))
            {
                if (ModelState.IsValid)
                {
                   
                    dto.ApprovalRuleDisplay = dto.ApprovalRuleDetails;
                    string rule = dto.ApprovalRuleDetails;
                    try
                    {
                        if (rule != null)
                        {
                            if (rule.Contains("'["))
                            {
                                var rulesplit = rule.Split("'[", StringSplitOptions.RemoveEmptyEntries);
                                List<string> fieldoptions = new List<string>(); ;
                                foreach (string r in rulesplit)
                                {
                                    if (r.Contains("]'"))
                                    {
                                        fieldoptions.Add(r.Replace(r.Substring(r.IndexOf("]'")), ""));
                                    }
                                }
                                foreach (string op in fieldoptions)
                                {
                                    var keyVal = op.Split('~', StringSplitOptions.RemoveEmptyEntries);
                                    if(rule.Contains("RequestorCountry"))
                                        dto.ApprovalRuleDetails = dto.ApprovalRuleDetails.Replace("'[" + op + "]'", "'" + keyVal[1] + "'");
                                    else
                                        dto.ApprovalRuleDetails = dto.ApprovalRuleDetails.Replace("'[" + op + "]'",  keyVal[1] );
                                    dto.ApprovalRuleDisplay = dto.ApprovalRuleDisplay.Replace("'[" + op + "]'", "'" + keyVal[0] + "'");
                                }
                            }
                        }
                    }catch(Exception ex)
                    {
                        throw;
                    }
                    MRFApprovalRuleDetails model = new MRFApprovalRuleDetails();
                    model.ProjectId = ProjectId;
                    model.ClientUuid = ClientUuid;
                    model.ApprovalFieldId = dto.ApprovalFieldId;
                    model.ApproverEmailIds = dto.ApproverEmailIds.Replace(',', ';');
                    model.ApprovalRuleDetails = dto.ApprovalRuleDetails;
                    model.FieldDisplayValue = dto.ApprovalRuleDisplay;
                    model.CreatedBy = UserId;
                    model.DateCreated = DateTime.UtcNow;
                    model.IsActive = true;
                    model.IsDefault = false;
                    var result = await _approvalService.AddRule(model);
                    await loadData();
                    ApprovalRuleModel dto2 = new ApprovalRuleModel();
                    TempData["ToastMessage"] = "Data saved successfully!";
                    TempData["ToastType"] = "success";
                    return View(dto2);
                }
                else
                {

                    await loadData();
                    TempData["ToastMessage"] = "Data save failed!";
                    TempData["ToastType"] = "error";
                    return View(dto);
                }
            }else if (!string.IsNullOrEmpty(delete))
            {
                await _approvalService.DeleteRule(Convert.ToInt32(delete));
                await loadData();
                ModelState["ApprovalFieldId"].Errors.Clear();
                ModelState["ApproverEmailIds"].Errors.Clear();
                ModelState["ApprovalRuleDetails"].Errors.Clear();
                //ApprovalRuleModel dto1 = new ApprovalRuleModel();
                TempData["ToastMessage"] = "Data deleted successfully!";
                TempData["ToastType"] = "success";
                return View();
            }
            return View("AddRule");
        }
        public async Task loadData()
        {
            var filters = await _approvalService.GetFilterJson(ProjectId);
            if (filters.Count != 0)
            {
                rulebasic rule_basic = new rulebasic();
                rule_basic.condition = "AND";
                List<rule> rule = new List<rule>();
                rule rul = new rule();
                rul.id = filters[0].id;
                rul.field = filters[0].label;
                rule.Add(rul);

                ViewBag.rules = JsonConvert.SerializeObject(rule);
                ViewBag.filterJson = JsonConvert.SerializeObject(filters);
            }
            else
            {
                ViewBag.filterJson = "0";
            }
            ViewBag.ApproverList = await _approvalService.GetApprovers(ProjectId);
            ViewBag.ApprovalDetails= await _approvalService.GetApprovalRules(ProjectId);
            ViewBag.ProjectId = ProjectId;
        }
        
        public async Task<IActionResult> DeactivateRule()
        {
            await loadData();
            ApprovalRuleModel dto = new ApprovalRuleModel();
            return View(dto);
        }
        public async Task<JsonResult> getemailids(string approverId)
        {           
            var emailIds = await _approvalService.GetEmailidsbyApproverId(approverId);           
            return Json(emailIds);
        }
    }
    public class rulebasic
    {
        public string condition { get; set; }
        public List<rule> rule { get; set; }
    }
    public class rule
    {
        public string id { get; set; }
        public string field { get; set; }
        
    }
}
