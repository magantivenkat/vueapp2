using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Approval;
using GoRegister.ApplicationCore.Domain.Clients;
using GoRegister.ApplicationCore.Domain.Projects.Services;
using GoRegister.ApplicationCore.Domain.Settings.Models;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using GoRegister.Areas.Admin.Controllers;
using GoRegister.Areas.Admin.Features.RegistrationPaths;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GoRegister.Areas.Admin.Features.Approval
{
    public class ApproverDetailsController : ProjectAdminControllerBase
    {
        private readonly IProjectService _projectService;
        private readonly ISettingsService _settingsService;
        private readonly IClientService _clientservice;
        private readonly IApprovalService _approvalService;
        public static int ProjectId { get; set; }
        public static string ClientUuid { get; set; }
        public static int UserId { get; set; }
        public ApproverDetailsController(IProjectService projectService, ISettingsService settingsService, IClientService clientService, IApprovalService approvalservice)
        {
            _projectService = projectService;
            _settingsService = settingsService;
            _clientservice = clientService;
            _approvalService = approvalservice;
        }
        [HttpGet]
        public async Task<IActionResult> AddApprover()
        {
            var project = await _settingsService.GetSettingsAsync<GeneralSettingsModel>();
            var client = await _clientservice.GetClientById(project.ClientId);
            ClientUuid = client.ClientUuid;
            UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ProjectId = project.Id;
            await loadData();
            return View();
        }

        public async Task loadData()
        {
            ViewBag.ApproverList = await _approvalService.GetApproversforDetailsEntry(ProjectId);
            ViewBag.ApprovalDetails = await _approvalService.GetApproversSet(ProjectId);
        }
        [HttpPost]
        public async Task<IActionResult> AddApprover(string save,string edit,string delete, [FromForm] ApproverDetailsModel dto)
        {
            if (!string.IsNullOrEmpty(delete))
            {
                //Delete
                await _approvalService.DeleteApprover(Convert.ToInt32(delete));
                await loadData();
                TempData["ToastMessage"] = "Data deleted successfully!";
                TempData["ToastType"] = "success";
                return RedirectToAction("AddApprover");
            }
            else
            {
                if (ModelState.IsValid)
                {
                    if (dto.Id == 0)
                    {
                        //Add
                        var dup= await _approvalService.CheckDuplicateApprover(dto, ProjectId);
                        if(dup)
                        {
                            await loadData();
                            TempData["ToastMessage"] = "Duplicate approver email found!";
                            TempData["ToastType"] = "error";
                            return View(dto);
                        }
                        MRFApproverDetails entity = new MRFApproverDetails();
                        entity.FirstName = dto.FirstName;
                        entity.ApprovalFieldId = dto.ApprovalFieldId;
                        entity.LastName = dto.LastName;
                        entity.ApproverEmail = dto.Email;
                        entity.IsActive = true;
                        entity.CreatedBy = UserId;
                        entity.ProjectId = ProjectId;
                        entity.DateCreated = System.DateTime.UtcNow;
                        await _approvalService.SaveApprover(entity);
                    }
                    else
                    {
                        //Edit
                        var dup = await _approvalService.CheckDuplicateApprover(dto, ProjectId);
                        if (dup)
                        {
                            await loadData();
                            TempData["ToastMessage"] = "Duplicate approver email found!";
                            TempData["ToastType"] = "error";
                            return View(dto);
                        }
                        MRFApproverDetails entity = new MRFApproverDetails();
                        entity.FirstName = dto.FirstName;
                        entity.ApprovalFieldId = dto.ApprovalFieldId;
                        entity.LastName = dto.LastName;
                        entity.ApproverEmail = dto.Email;
                        entity.Id = dto.Id;
                        await _approvalService.SaveApprover(entity);
                    }

                    await loadData();
                    TempData["ToastMessage"] = "Data saved successfully!";
                    TempData["ToastType"] = "success";
                    return RedirectToAction("AddApprover");
                }
                else
                {
                    await loadData();
                    return View(dto);
                }
            }

        }
    }
}
