using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using SendGrid.Helpers.Mail;
using GoRegister.ApplicationCore.Data.Enums;

namespace GoRegister.ApplicationCore.Domain.CustomFieldResource
{
    public interface ICustomFieldResourceCacheService
    {
        Task<CustomFieldResourceViewModel> LoadPageAsync(int projectid);
        Task SaveAsync(CustomFieldResourceViewModel model);
        Task UpdateLanguageResource(int id, int projectId);
        Task UpdateAsync(CustomFieldResourceViewModel model);
        Task DeleteAsync(int id, int projectid);
        Task<EditCustomFieldResourceViewModel> LoadForEditAsync(int id, int projectId);
        Task<CustomFieldResourceViewModel> ReloadPageWithSelectionsAsync(CustomFieldResourceViewModel vm);
        Task<bool> ExistsAsync(int projectId, int languageId, int fieldId);

    }

    public class CustomFieldResourceCacheService : ICustomFieldResourceCacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ApplicationDbContext _context;
        public static string LanguageCacheKey = "CustomFieldResource";

        public CustomFieldResourceCacheService(IMemoryCache memoryCache, ApplicationDbContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
        }

        public async Task<CustomFieldResourceViewModel> LoadPageAsync(int projectId)
        {
            var vm = new CustomFieldResourceViewModel
            {
                ProjectId = projectId
            };

            // 1. Languages mapped to this project (MRFLanguage)
            vm.Languages = await (
                from ml in _context.MRFLanguage
                join l in _context.Language on ml.LanguageId equals l.Id
                where ml.ProjectId == projectId && ml.IsActive && l.IsActive && l.LanguageCode.ToLower() != "en"
                orderby l.SortOrder
                select new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.LanguageName
                }
            ).ToListAsync();


            // 2. Custom Fields (where IsStandardField == null)
            vm.CustomFields = await _context.Fields
            .Where(f => f.ProjectId == projectId && f.IsStandardField == false && !string.IsNullOrEmpty(f.DataTag))
                .OrderBy(f => f.SortOrder)
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = f.Name ?? f.DataTag
                })
                .ToListAsync();


            // 3. Existing Translations
            vm.ExistingResources = await (
                from mr in _context.MRFLanguageResource
                join lr in _context.LanguageResource on mr.LanguageResourceId equals lr.Id
                join f in _context.Fields on mr.FieldId equals f.Id
                join l in _context.Language on lr.LanguageId equals l.Id
                where mr.ProjectId == projectId && !lr.StandardField
                select new CustomFieldResourceViewModel.CustomFieldResourceListItem
                {
                    Id = lr.Id,
                    LanguageName = l.LanguageName,
                    FieldName = f.Name ?? f.DataTag,
                    ResourceText = mr.LanguageResourceText,
                    IsActive = lr.IsActive
                }
            ).ToListAsync();

            return vm;
        }

        public async Task SaveAsync(CustomFieldResourceViewModel vm)
        {
            // Fetch field to get DataTag 
            var field = await _context.Fields
                .Where(f => f.Id == vm.SelectedFieldId)
                .Select(f => new { f.DataTag })
                .FirstOrDefaultAsync();

            // Save into LanguageResource
            var lr = new LanguageResource
            {
                LanguageId = vm.SelectedLanguageId,
                LanguageResourceText = vm.LanguageResourceText,
                ProjectId = vm.ProjectId,
                StandardField = false,
                DataTag = field.DataTag,
                IsActive = true,
                ResourceType = ResourceType.CLR.ToString()
            };

            _context.LanguageResource.Add(lr);
            await _context.SaveChangesAsync();

			// Link to MRFLanguageResource
			var mrflr = new MRFLanguageResource
			{
				ProjectId = vm.ProjectId,
				FieldId = vm.SelectedFieldId,
				LanguageResourceId = lr.Id,
				LanguageResourceText = vm.LanguageResourceText,
				LanguageId = vm.SelectedLanguageId
			};

            _context.MRFLanguageResource.Add(mrflr);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLanguageResource(int id, int projectId)
        {
            var entity = await _context.LanguageResource
                .FirstOrDefaultAsync(x => x.ProjectId == projectId && x.Id == id);

            if (entity == null)
                return;

            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, int projectId)
        {
            var mrflr = await _context.MRFLanguageResource.FindAsync(id);

            if (mrflr != null)
            {
                var lr = await _context.LanguageResource.FindAsync(mrflr.LanguageResourceId);
                if (lr != null) _context.LanguageResource.Remove(lr);

                _context.MRFLanguageResource.Remove(mrflr);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(CustomFieldResourceViewModel vm)
        {
            var mr = await _context.MRFLanguageResource
                .FirstAsync(x => x.Id == vm.MRFLanguageResourceId);

            var lr = await _context.LanguageResource
                .FirstAsync(x => x.Id == mr.LanguageResourceId);

            // Update LanguageResource
            lr.LanguageId = vm.SelectedLanguageId;
            lr.LanguageResourceText = vm.LanguageResourceText;
            lr.IsActive = vm.IsActive;

            // Update DataTag based on selected field
            var field = await _context.Fields.FirstAsync(f => f.Id == vm.SelectedFieldId);
            lr.DataTag = field.DataTag;

			// Update MRFLanguageResource
			mr.FieldId = vm.SelectedFieldId;
			mr.LanguageResourceText = vm.LanguageResourceText;
			mr.LanguageId = vm.SelectedLanguageId;

            await _context.SaveChangesAsync();
        }

        public async Task<EditCustomFieldResourceViewModel> LoadForEditAsync(int id, int projectId)
        {
            // Load MRFLanguageResource + LanguageResource + Field
            var record = await (
                from mr in _context.MRFLanguageResource
                join lr in _context.LanguageResource on mr.LanguageResourceId equals lr.Id
                join f in _context.Fields on mr.FieldId equals f.Id
                where lr.Id == id && mr.ProjectId == projectId
                select new
                {
                    MRFLRId = mr.Id,
                    lr.LanguageId,
                    lr.LanguageResourceText,
                    lr.IsActive,
                    FieldId = f.Id,
                    f.DataTag
                }
            ).FirstOrDefaultAsync();

            if (record == null)
                throw new Exception("Custom field translation not found.");

            var vm = new EditCustomFieldResourceViewModel
            {
                ProjectId = projectId,
                MRFLanguageResourceId = record.MRFLRId,
                SelectedLanguageId = record.LanguageId,
                SelectedFieldId = record.FieldId,
                LanguageResourceText = record.LanguageResourceText,
                IsActive = record.IsActive,
                DataTag = record.DataTag
            };

            // --------------------------------------------------
            // 1️ Load languages mapped to this project
            // --------------------------------------------------
            vm.Languages = await (
                from ml in _context.MRFLanguage
                join l in _context.Language on ml.LanguageId equals l.Id
                where ml.ProjectId == projectId && ml.IsActive && l.IsActive
                orderby l.SortOrder
                select new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.LanguageName
                }
            ).ToListAsync();

            // --------------------------------------------------
            // 2️ Load all custom fields for this project
            // --------------------------------------------------
            vm.CustomFields = await _context.Fields
                .Where(f => f.ProjectId == projectId && f.IsStandardField == null)
                .OrderBy(f => f.SortOrder)
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = f.Name ?? f.DataTag
                })
                .ToListAsync();

            return vm;
        }

        public async Task<bool> ExistsAsync(int projectId, int languageId, int fieldId)
        {
            return await (
                from mr in _context.MRFLanguageResource
                join lr in _context.LanguageResource on mr.LanguageResourceId equals lr.Id
                where mr.ProjectId == projectId
                      && mr.FieldId == fieldId
                      && lr.LanguageId == languageId
                select mr.Id
            ).AnyAsync();
        }

        public async Task<CustomFieldResourceViewModel> ReloadPageWithSelectionsAsync(CustomFieldResourceViewModel vm)
        {
            var page = await LoadPageAsync(vm.ProjectId);

            // Keep user's selected values
            page.MRFLanguageResourceId = vm.MRFLanguageResourceId;
            page.SelectedLanguageId = vm.SelectedLanguageId;
            page.SelectedFieldId = vm.SelectedFieldId;
            page.LanguageResourceText = vm.LanguageResourceText;
            page.ValidationMessage = vm.ValidationMessage;

            return page;
        }


    }
}