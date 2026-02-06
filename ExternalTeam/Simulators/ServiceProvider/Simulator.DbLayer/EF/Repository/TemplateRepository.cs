using System;
using System.Linq;
using Simulator.Shared.Enums;
using System.Threading.Tasks;
using Simulator.Shared.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Simulator.Shared.Resources;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Models.EntityModels;
using Microsoft.Extensions.Configuration;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Helpers;

namespace Simulator.DbLayer.EF.Repository
{
    public class TemplateRepository : BaseRepository<Template>, ITemplateRepository
    {
        private readonly SimulatorDbContext _context;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        private readonly IAreaRepository _areaRepository;

        public TemplateRepository(SimulatorDbContext context, ILogger<ModuleApiRepository> logger, IConfiguration configuration, IAreaRepository areaRepository)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _areaRepository = areaRepository;
        }
        public async Task<DbResult<List<Template>>> GetTemplates(int areaId)
        {
            var templates = await _context.Templates.AsNoTracking().Where(m => m.AreaId == areaId).ToListAsync();
            return await DbResultSuccess<List<Template>>.Create(templates);
        }

        public async Task<DbResult<bool>> UpSert(Template template, long userId, int areaId, Role role)
        {
            try
            {
                var generalAreas = _configuration.GetSection("GeneralAreas").Value.SplitString(",").ToList();
                var generalAreaIds = (await _areaRepository.GetGeneralAreaIds(generalAreas))?.ResultData;

                if (template.Id == 0)
                {
                    template.UserId = userId;
                    template.AreaId = areaId;
                    await _context.Templates.AddAsync(template);
                    await _context.SaveChangesAsync();
                }
                else
                {

                    var existingTemplate = await _context.Templates.Where(m => m.Id == template.Id).FirstOrDefaultAsync();
                    if (existingTemplate == null)
                        return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.TemplateNotFound, template.Id), failureType: FailureType.NotFound);

                    if (role != Role.SuperAdmin && existingTemplate.AreaId != areaId)
                        return await DbResultFailed<bool>.Create(data: false, message: string.Format(MessageResource.AccessDenied), failureType: FailureType.Forbidden);

                    existingTemplate.Name = template.Name;
                    existingTemplate.Kind = template.Kind;
                    existingTemplate.Content = template.Content;
                    existingTemplate.UserId = generalAreaIds.Contains(areaId) ? existingTemplate.UserId : userId;
                    existingTemplate.AreaId = generalAreaIds.Contains(areaId) ? existingTemplate.AreaId : areaId;

                    _context.Entry(existingTemplate).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                return await DbResultSuccess<bool>.Create(true);

            }
            catch (Exception ex)
            {
                return TranslateException(ex, template);
            }
        }

        protected override DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, Template entity = null)
        {
            if (ex is SqlException)
            {
                switch ((ex as SqlException).Number)
                {
                    default:
                        result.Message = ex.Message;
                        break;
                }
            }
            _logger.EntityPersistenceCatch(result.Message, ex);
            return result;
        }

    }
}
