using GoRegister.ApplicationCore.Data;
using GoRegister.ApplicationCore.Data.Models;
using GoRegister.ApplicationCore.Framework.Multitenancy;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace GoRegister.ApplicationCore.Domain.Settings.Services
{
    public interface IProjectSettingsAccessor
    {
        Task<Project> GetAsync();
        Task<ProjectTheme> GetTheme();
    }

    public class ProjectSettingsAccessor : IProjectSettingsAccessor
    {
        private Project _projectSettings;
        private ProjectTheme _projectTheme;
        private readonly ITenantAccessor _tenantAccessor;
        private readonly ApplicationDbContext _context;

        public ProjectSettingsAccessor(ApplicationDbContext context, ITenantAccessor tenantAccessor)
        {
            _context = context;
            _tenantAccessor = tenantAccessor;
        }

        public async Task<Project> GetAsync()
        {
            return _projectSettings
                ?? (_projectSettings = await _context.Projects
                    .Include(p => p.CustomPages)
                        .ThenInclude(p => p.ProjectPage)
                    .Include(p => p.ProjectThemes)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == _tenantAccessor.Get.Id));
        }

        public async Task<ProjectTheme> GetTheme()
        {
            return _projectTheme
                ?? (_projectTheme = await _context.ProjectThemes.Include(p=>p.Fonts)
                    .OrderByDescending(e => e.DateUpdated)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.ProjectId == _tenantAccessor.Get.Id));
        }
    }
}
