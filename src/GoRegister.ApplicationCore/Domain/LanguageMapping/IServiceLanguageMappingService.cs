using AutoMapper;
using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Data.Models.Emails;
using GoRegister.ApplicationCore.Domain.Auth;
using GoRegister.ApplicationCore.Domain.Languages;
using GoRegister.ApplicationCore.Domain.Registration.Services;
using GoRegister.ApplicationCore.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GoRegister.ApplicationCore.Domain.ServiceLanguageMapping
{
    public interface IServiceLanguageMappingService
    {
        Task<List<ServiceLanguageMappingModel>> GetList(int projectId);
        Task<int> CreateMRFLanguage(List<MRFLanguage> dtos, int projectId);
        Task<int> CreateMRFLanguageResource(List<MRFLanguage> dtos, int projectId);
        Task<List<SelectListItem>> LoadRequestLanguages();
        Task<ServiceLanguageMappingModel> GetMappingbyServiceLanguage(int projectId, int langid);
        Task DeleteMRFLanguage(int projectId, int langid);
        Task DeleteMRFLanguageResource(int projectId, int langid);
        Task<List<LanguageModel>> GetLanguages();
        Task<MRFLanguage> GetItem(int projectId, int langId);
        Task UpdateMRFLanguage(int projectId, int langId);
        Task AddEmailTemplatesforLanguage(string langCode, int projectId);

    }
    public class ServiceLanguageMappingService : IServiceLanguageMappingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IFormService _formService;
        private readonly IConfiguration _configuration;
        private readonly ILanguageCacheService _languageCacheService;
        private readonly ITokenizer _tokenizer;
        public ServiceLanguageMappingService(ApplicationDbContext context, IMapper mapper, UserManager<ApplicationUser> userManager, ILanguageCacheService languageCacheService, IFormService formService, IConfiguration configuration, ITokenizer tokenize)
        {
            _context = context;
            _mapper = mapper;
            _userManager = userManager;
            _formService = formService;
            _configuration = configuration;
            _languageCacheService = languageCacheService;
            _tokenizer = tokenize;
        }

        public async Task<int> CreateMRFLanguage(List<MRFLanguage> dtos, int projectId)
        {
            if (dtos == null || !dtos.Any())
            {
                return 0;
            }

            // Get existing LanguageIds from the database
            var existingLanguageIds = await _context.MRFLanguage
            .Where(m => m.ProjectId == projectId) // Filter by ProjectId
            .Select(m => m.LanguageId) // Select LanguageId and ProjectId
            .ToListAsync();

            var newDtos = dtos.Where(dto => !existingLanguageIds.Contains(dto.LanguageId) && dto.ProjectId == projectId).ToList();

            // Get English language ID
            var englishLanguageId = await _context.Language
                .Where(l => l.LanguageCode.ToLower() == "en")
                .Select(l => l.Id)
                .FirstOrDefaultAsync();

            // Check if English language is already present
            if (!existingLanguageIds.Contains(englishLanguageId) && !newDtos.Any(n => n.LanguageId == englishLanguageId))
            {
                newDtos.Add(new MRFLanguage { LanguageId = englishLanguageId, ProjectId = dtos.First().ProjectId });
            }

            if (!newDtos.Any())
            {
                return 0; // No new entries to insert
            }

            try
            {
                await _context.MRFLanguage.AddRangeAsync(newDtos);
                return await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public async Task<int> CreateMRFLanguageResource(List<MRFLanguage> dtos, int projectId)
        {
            if (dtos == null || !dtos.Any())
            {
                return 0;
            }

            var langIds = dtos.Select(dto => dto.LanguageId).Distinct().ToList();

            var languageResources = await _context.LanguageResource
                .Where(lr => langIds.Contains(lr.LanguageId))
                .Join(_context.Fields.Where(f => f.IsStandardField == true),
                      lr => lr.DataTag,
                      f => f.DataTag,
                      (lr, f) => new MRFLanguageResource
                      {
                          FieldId = f.Id,
                          LanguageResourceId = lr.Id,
                          ProjectId = dtos.First().ProjectId,
                          LanguageResourceText = lr.LanguageResourceText,
                          LanguageId = lr.LanguageId
                      })
                .ToListAsync();

            if (languageResources == null || !languageResources.Any())
            {
                return 0;
            }

            var existingResources = await _context.MRFLanguageResource
                .Where(mr => mr.ProjectId == dtos.First().ProjectId &&
                             languageResources.Select(lr => lr.LanguageResourceId).Contains(mr.LanguageResourceId))
                .ToListAsync();


			#region insert fieldoptionresource
			
			var fieldOptionResources = await (from fo in _context.FieldOptions
											  join lr in _context.LanguageResource on fo.Description equals lr.DataTag
											  join l in _context.Language on lr.LanguageId equals l.Id
											  where fo.ProjectId == projectId && langIds.Contains(lr.LanguageId)
											  select new FieldOptionResource
											  {
												  ProjectId = fo.ProjectId,
												  FieldId = fo.FieldId,
												  FieldOptionId = fo.Id,
												  Description = fo.Description,
												  LanguageResourceText = lr.LanguageResourceText,
												  AdditionalInformation = fo.AdditionalInformation,
												  LanguageId = lr.LanguageId,
												  SortOrder = fo.SortOrder,
												  IsDeleted = fo.IsDeleted,
												  IsHidden = fo.IsHidden,
												  LanguageCode = l.LanguageCode
											  }).ToListAsync();

			if (fieldOptionResources.Any())
			{
				// prevent duplicates
				var existingFieldOptionResources = await _context.FieldOptionResource
					.Where(f =>
						f.ProjectId == projectId &&
						langIds.Contains(f.LanguageId))
					.ToListAsync();

				var newFieldOptionResources = fieldOptionResources
					.Where(f =>
						!existingFieldOptionResources.Any(e =>
							e.ProjectId == f.ProjectId &&
							e.FieldId == f.FieldId &&
							e.FieldOptionId == f.FieldOptionId &&
							e.LanguageId == f.LanguageId))
					.ToList();

				if (newFieldOptionResources.Any())
				{
					try
					{
						await _context.FieldOptionResource.AddRangeAsync(newFieldOptionResources);
					}
					catch
					{				
					}
				}
			}
			#endregion

			if (!existingResources.Any())
			{
				try
				{
					await _context.MRFLanguageResource.AddRangeAsync(languageResources);
					return await _context.SaveChangesAsync();
				}
				catch
				{
					return 0;
				}
			}
			return 0;
		}

        public async Task<List<SelectListItem>> LoadRequestLanguages()
        {
            var scm = await _languageCacheService.GetLanguageDropdownListMRF();
            foreach (var item in scm)
            {
                item.Text = item.Text.Replace(",", "");
                item.Value = item.Value.Replace(",", "");
            }
            return scm;
        }
        public async Task<string> GetLanguageCode(string language)
        {
            var languages = await _languageCacheService.GetLanguages();
            foreach (var item in languages)
            {
                item.LanguageName = item.LanguageName.Replace(",", "");
            }
            var langcode = languages.FirstOrDefault(i => i.LanguageName == language).LanguageCode;
            return langcode;
        }


        public async Task<List<ServiceLanguageMappingModel>> GetList(int projectId)
        {
            var dtos = await _context.MRFLanguage
                .Where(i => i.ProjectId == projectId)
                .Join(_context.Language,
                      m => m.LanguageId,
                      l => l.Id,
                      (m, l) => new { m, l })
                .Where(x => x.l.LanguageCode != "en") // Exclude English
                .OrderByDescending(e => e.m.LanguageId)
                .Select(e => new ServiceLanguageMappingModel
                {
                    MRFLanguageId = e.m.Id,
                    RequestLanguage = e.l.LanguageName,
                    ProjectId = e.m.ProjectId,
                    LanguageId = e.m.LanguageId,
                    IsActive = e.m.IsActive
                })
                .ToListAsync();
            return dtos;
        }
        public async Task<ServiceLanguageMappingModel> GetMappingbyServiceLanguage(int projectId, int langid)
        {
            var dto = await _context.MRFLanguage
                .Where(i => i.ProjectId == projectId && i.LanguageId == langid)
                .Join(_context.Language,
                      m => m.LanguageId,
                      l => l.Id,
                      (m, l) => new { m, l })
                .Where(x => x.l.IsActive)
                .OrderByDescending(e => e.m.LanguageId)
                .Select(e => new ServiceLanguageMappingModel
                {
                    MRFLanguageId = e.m.Id,
                    RequestLanguage = e.l.LanguageName,
                    ProjectId = e.m.ProjectId,
                    LanguageId = e.m.LanguageId
                })
                .FirstOrDefaultAsync();
            return dto;
        }
        public async Task DeleteMRFLanguage(int projectId, int langid)
        {
            try
            {
                var dto = await _context.MRFLanguage
                    .Where(i => i.LanguageId == langid && i.ProjectId == projectId)
                    .Join(_context.Language,
                        m => m.LanguageId,
                        l => l.Id,
                        (m, l) => new { m, l })
                    .Where(x => x.l.LanguageCode != "en") // Exclude English language
                    .Select(x => x.m)
                    .FirstOrDefaultAsync();

                if (dto != null)
                {
                    _context.MRFLanguage.Remove(dto);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task DeleteMRFLanguageResource(int projectId, int langid)
        {
            try
            {
                var languageResourceId = await _context.LanguageResource
                .Where(lr => lr.LanguageId == langid)
                .Select(lr => lr.Id)
                .ToListAsync();

                if (languageResourceId.Any())
                {
                    var dtos = await _context.MRFLanguageResource
                    .Where(i => i.ProjectId == projectId && languageResourceId.Contains(i.LanguageResourceId))
                    .ToListAsync();

                    if (dtos != null && dtos.Any())
                    {
                        _context.MRFLanguageResource.RemoveRange(dtos);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<List<LanguageModel>> GetLanguages()
        {
            return await _languageCacheService.GetLanguages();
        }

        public async Task<MRFLanguage> GetItem(int projectId, int langId)
        {
            return await _context.MRFLanguage
                .FirstOrDefaultAsync(x => x.ProjectId == projectId && x.LanguageId == langId);
        }

        //public async Task UpdateMRFLanguage(int projectId, int langId, bool isActive)
        //{
        //	var entity = await _context.MRFLanguage
        //		.FirstOrDefaultAsync(x => x.ProjectId == projectId && x.LanguageId == langId);

        //	if (entity != null)
        //	{
        //		entity.IsActive = isActive;
        //		await _context.SaveChangesAsync();
        //	}
        //}

        public async Task UpdateMRFLanguage(int projectId, int langId)
        {
            var entity = await _context.MRFLanguage
                .FirstOrDefaultAsync(x => x.ProjectId == projectId && x.LanguageId == langId);

            if (entity == null)
                return;

            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
        }

        public async Task AddEmailTemplatesforLanguage(string langCode, int projectId)
        {
            try
            {
                var emaillndefault = await _context.Emails.Include(e => e.EmailLayout).Include(p => p.Project).Where(et => et.Project.Name.Trim() == Constants.DefaultEmailTemplateProjectName && et.LanguageCode==langCode).ToListAsync();
                foreach(var emailln in emaillndefault)
                {
                    Email email = new Email();

                    email.ProjectId = projectId;
                    email.Name = emailln.Name;
                    email.Description = emailln.Name;
                    email.EmailType = GoRegister.ApplicationCore.Data.Enums.EmailType.Custom;
                    email.IsEnabled = true;
                    email.Subject = emailln.Subject;
                    email.Cc = emailln.Cc;
                    email.Bcc = emailln.Bcc;
                    email.EmailLayoutId = emailln.EmailLayoutId;
                    email.LanguageCode = langCode;
                    _context.Emails.Add(email);

                    await _context.SaveChangesAsync();

                    var defaultEmailTemplate =await _context.EmailTemplates.Include(e => e.Email).Include(et => et.Project).FirstOrDefaultAsync(et => et.Project.Name.Trim() == Constants.DefaultEmailTemplateProjectName && et.Email.Name == emailln.Name && et.LanguageCode==langCode);
                    EmailTemplate mrfEmailTemplate = null;
                    mrfEmailTemplate = new EmailTemplate
                    {
                        ProjectId = projectId,
                        BodyHtml = defaultEmailTemplate.BodyHtml,
                        HasTextBody = false,
                        BodyText = defaultEmailTemplate.BodyText,
                        EmailId = email.Id,
                        IsDefault = true,
                        LanguageCode = langCode
                    };
                    _context.EmailTemplates.Add(mrfEmailTemplate);

                    await _context.SaveChangesAsync();

                }                  
               
            }
            catch(Exception ex)
            {
                throw;
            }
        }

    }
}