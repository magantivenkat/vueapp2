using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GoRegister.ApplicationCore.Domain.Languages.LanguageCacheService;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GoRegister.ApplicationCore.Domain.Languages
{
    public interface ILanguageCacheService
    {
        Task<List<LanguageModel>> GetLanguages();
        Task<LanguageModel> GetLanguage(int langid);
        Task<List<SelectListItem>> GetLanguageDropdownListMRF();
    }

    public class LanguageCacheService : ILanguageCacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ApplicationDbContext _db;
        public static string LanguageCacheKey = "Languages";

        public LanguageCacheService(IMemoryCache memoryCache, ApplicationDbContext db)
        {
            _memoryCache = memoryCache;
            _db = db;
        }

        public async Task<List<LanguageModel>> GetLanguages()
        {
            //var cacheEntry = await _memoryCache.GetOrCreateAsync(LanguageCacheKey, async entry =>
            //{
                //entry.SetSlidingExpiration(TimeSpan.FromHours(12));
                return await _db.Language
                    .Select(e => new LanguageModel
                    {
                        Id = e.Id,
                        LanguageName = e.LanguageName,
                        LanguageCode = e.LanguageCode,
                        IsActive = e.IsActive,
                        SortOrder = e.SortOrder
                    }).ToListAsync();
           // });
            //return cacheEntry;
        }
        public async Task<LanguageModel> GetLanguage(int langid)
        {
            var languages = await GetLanguages();
            return languages.FirstOrDefault(e => e.Id == langid);
        }

        public async Task<List<SelectListItem>> GetLanguageDropdownListMRF()
        {
            var languages = await GetLanguages();
            var languageList = new List<SelectListItem>();

            foreach (var lang in languages.Where(l => l.IsActive && l.LanguageCode.ToLower() != "en"))
            {
                languageList.Add(new SelectListItem() { Text = lang.LanguageName, Value = lang.Id.ToString() });
            }

            return languageList;
        }

    }
}