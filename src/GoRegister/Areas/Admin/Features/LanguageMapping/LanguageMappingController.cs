using FluentValidation.Resources;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Domain.Clients;
using GoRegister.ApplicationCore.Domain.Projects.Services;
using GoRegister.ApplicationCore.Domain.Settings.Models;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using GoRegister.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.ServiceLanguageMapping
{
	public class LanguageMappingController : ProjectAdminControllerBase
	{
		private readonly IServiceLanguageMappingService _languageMappingService;
		private readonly IProjectService _projectService;
		private readonly ISettingsService _settingsService;
		private readonly IClientService _clientservice;
		public LanguageMappingController(IServiceLanguageMappingService languageMappingService, IProjectService projectService, ISettingsService settingsService, IClientService clientService)
		{
			_languageMappingService = languageMappingService;
			_projectService = projectService;
			_settingsService = settingsService;
			_clientservice = clientService;
		}
		private async Task<int> GetProjectIdAsync()
		{
			var project = await _settingsService.GetSettingsAsync<GeneralSettingsModel>();
			return project.Id;
		}

		[HttpGet]
		public async Task<IActionResult> AddLanguage()
		{
			await LoadData();			
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> AddLanguage([FromForm] ServiceLanguageMappingModel model)
		{
			int projectId = await GetProjectIdAsync();
			await LoadData();
			if (model.LanguageId <= 0)
			{
				TempData["ErrorMessage"] = "Please select a language.";
				return RedirectToAction("AddLanguage", "LanguageMapping", new { refresh = true });
			}

			var languages = await _languageMappingService.GetLanguages();
			var eng = languages.Where(l => l.LanguageCode.ToLower() == "en");

			var existingLanguages = await _languageMappingService.GetList(projectId);
			var existingLanguageIds = existingLanguages.Select(lang => lang.LanguageId).ToHashSet();

			var requestedLanguageIds = model.RequestLanguage.Split(",", StringSplitOptions.RemoveEmptyEntries)
				.Select(int.Parse)
				.ToList();

			var newDtos = requestedLanguageIds
				.Where(languageId => !existingLanguageIds.Contains(languageId))
				.Select(languageId => new MRFLanguage
				{
					ProjectId = projectId,
					LanguageId = languageId
				})
				.ToList();

			if (!newDtos.Any())
			{
				TempData["ErrorMessage"] = "Selected languages are already exist.";
				await LoadData();
				return RedirectToAction("AddLanguage", "LanguageMapping", new { refresh = true });
			}


            foreach (int languageId in requestedLanguageIds)
            {
                string lncode = languages.Where(l => l.Id == languageId).Select(l => l.LanguageCode).First();
                await _languageMappingService.AddEmailTemplatesforLanguage(lncode, projectId);
            }
            await _languageMappingService.CreateMRFLanguage(newDtos, projectId);
            await _languageMappingService.CreateMRFLanguageResource(newDtos, projectId);
            TempData["SuccessMessage"] = newDtos.Count == requestedLanguageIds.Count ? "Selected language(s) are successfully added." : "Some languages are already existed; others were successfully added.";
			await LoadData();
			return View(model);
		}

		public async Task LoadData()
		{
			int projectId = await GetProjectIdAsync();
			ViewBag.ProjectId = projectId;
			ViewBag.LanguageList = await _languageMappingService.LoadRequestLanguages();
			ViewBag.ServiceLanguageMappingList = await _languageMappingService.GetList(projectId);
		}

		[HttpPost]
		public async Task<IActionResult> ToggleStatus(int projectId, int langId)
		{
			await _languageMappingService.UpdateMRFLanguage(
				projectId,
				langId
			);			
			TempData["SuccessMessage"] = "Language updated successfully.";
			return RedirectToAction("AddLanguage", "LanguageMapping", new { refresh = true });
		}

	}
}