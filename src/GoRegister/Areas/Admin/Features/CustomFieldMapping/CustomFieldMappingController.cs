using System.Threading.Tasks;
using GoRegister.ApplicationCore.Domain.Clients;
using GoRegister.ApplicationCore.Domain.CustomFieldResource;
using GoRegister.ApplicationCore.Domain.Projects.Services;
using GoRegister.ApplicationCore.Domain.Settings.Services;
using GoRegister.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace GoRegister.Areas.Admin.Features.CustomFieldMapping
{
	public class CustomFieldMappingController : ProjectAdminControllerBase
	{
		private readonly IProjectService _projectService;
		private readonly ISettingsService _settingsService;
		private readonly IClientService _clientservice;
		private readonly ICustomFieldResourceCacheService _customFieldMappingService;
		public CustomFieldMappingController(ICustomFieldResourceCacheService languageMappingService, IProjectService projectService, ISettingsService settingsService, IClientService clientService)
		{
			_customFieldMappingService = languageMappingService;
			_projectService = projectService;
			_settingsService = settingsService;
			_clientservice = clientService;
		}

		[HttpGet]
		public async Task<IActionResult> AddCustomFieldMapping(int projectId)
		{
			var vm = await _customFieldMappingService.LoadPageAsync(projectId);
			return View(vm);
		}

		[HttpPost]
		public async Task<IActionResult> AddCustomFieldMapping([FromForm] CustomFieldResourceViewModel vm)
		{
			// Required fields check
			if (vm.SelectedLanguageId == 0 ||
				vm.SelectedFieldId == 0 ||
				string.IsNullOrWhiteSpace(vm.LanguageResourceText))
			{
				vm.ValidationMessage = "All fields are required.";
				vm = await _customFieldMappingService.ReloadPageWithSelectionsAsync(vm);
				return View(vm);
			}

			// INSERT MODE
			if (!vm.MRFLanguageResourceId.HasValue)
			{
				var exists = await _customFieldMappingService.ExistsAsync(vm.ProjectId,
														vm.SelectedLanguageId,
														vm.SelectedFieldId);

				if (exists)
				{
					vm.ValidationMessage = "A resource already exists for selected Language + Custom Field combination.";
					vm = await _customFieldMappingService.ReloadPageWithSelectionsAsync(vm);
					return View(vm);
				}

				await _customFieldMappingService.SaveAsync(vm);
				TempData["SuccessMessage"] = "Translation added successfully!";
			}
			else
			{
				// UPDATE MODE
				await _customFieldMappingService.UpdateAsync(vm);
				TempData["SuccessMessage"] = "Translation updated successfully!";
			}
			return RedirectToAction(nameof(AddCustomFieldMapping));
		}

		[HttpPost("delete")]
		public async Task<IActionResult> Delete(int id, int projectId)
		{
			await _customFieldMappingService.DeleteAsync(id, projectId);
			TempData["SuccessMessage"] = "Translation deleted successfully!";
			return RedirectToAction(nameof(AddCustomFieldMapping), new { projectId });
		}

		[HttpGet("edit")]
		public async Task<IActionResult> Edit(int id, int projectId)
		{
			var vm = await _customFieldMappingService.LoadPageAsync(projectId);
			var editItem = await _customFieldMappingService.LoadForEditAsync(id, projectId);

			vm.MRFLanguageResourceId = editItem.MRFLanguageResourceId;
			vm.SelectedLanguageId = editItem.SelectedLanguageId;
			vm.SelectedFieldId = editItem.SelectedFieldId;
			vm.LanguageResourceText = editItem.LanguageResourceText;
			vm.DataTag = editItem.DataTag;
			vm.IsActive = editItem.IsActive;

			return View(nameof(AddCustomFieldMapping), vm);
		}

		[HttpPost]
		public async Task<IActionResult> ToggleStatus(int id, int projectId)
		{
			await _customFieldMappingService.UpdateLanguageResource(id, projectId);
			TempData["SuccessMessage"] = "Translation updated successfully!";
			return RedirectToAction(nameof(AddCustomFieldMapping), new { refresh = true });
		}

	}
}