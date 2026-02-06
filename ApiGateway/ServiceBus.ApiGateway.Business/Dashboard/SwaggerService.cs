using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class SwaggerService : ISwaggerService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IMapper mapper;


        public SwaggerService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.mapper = mapper;
        }

        public async Task<List<ModuleSwaggerModels>> ModuleListAsync()
        {
            var modules = await context.Modules
              .Include(a => a.ModuleApis).ThenInclude(s => s.ModuleApiInputOutputTypes)
              .Include("ModuleApis.ModuleApiInputOutputTypes.Bank")
              .Include(s => s.Headers)
              .Include("ModuleApis.ModuleApiSteps.Headers")
              .Include("ModuleApis.Headers")
              .Where(s => s.ModuleApis.Any(x => x.ModuleApiInputOutputTypes.Any(s => s.IsActive)))
              .ToListAsync();

            var moduleSwaggerModels = modules.Select(s => new ModuleSwaggerModels
            {
                Id = s.Id,
                AuthenticationSchema = s.AuthenticationSchema,
                IsActive = s.IsActive,
                Name = s.Name,
                ModuleSection = s.ModuleSection,
                ModuleApis = s.ModuleApis.Select(x => ModuleApiSwaggerModels.Set(x, s.Name)).ToList(),
                Headers = s.Headers
            }).ToList();

            return moduleSwaggerModels;
        }

        public async Task<List<ResultMessage>> ResultMessageListAsync()
        {
            return await context.ResultMessages.ToListAsync();
        }
    }
}
