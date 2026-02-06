//using AutoMapper;
//using MediatR;
//using ServiceBus.ApiGateway.Business.Helper;
//using ServiceBus.ApiGateway.Core.Business.Dashboard;
//using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
//using System;
//using System.Collections.Generic;
//using System.Threading;
//using System.Threading.Tasks;
//using ServiceBus.ApiGateway.Core.Business.Entities;
//using ServiceBus.Dashboard.Api.SharedModel.Exceptions;

//namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
//{
//    public class CompareSwaggerCommand : IRequest<IEnumerable<ModuleApiCompareDTO>>
//    {
//        public int ModuleId { get; set; }
//        public string SwaggerJson { get; set; }
//    }

//    public class CompareSwaggerCommandhandler : IRequestHandler<CompareSwaggerCommand, IEnumerable<ModuleApiCompareDTO>>
//    {
//        private readonly IModuleService _moduleService;
//        private readonly IMapper _mapper;

//        public CompareSwaggerCommandhandler(IMapper mapper, IModuleService moduleService)
//        {
//            _moduleService = moduleService;
//            _mapper = mapper;
//        }

//        public async Task<IEnumerable<ModuleApiCompareDTO>> Handle(CompareSwaggerCommand request, CancellationToken cancellationToken)
//        {
//            Module module = await _moduleService.GetModuleWithDetailsAsync(request.ModuleId);

//            if (module == null)
//            {
//                throw new EntityNotFoundException
//                {
//                    EntityName = "Module",
//                    EntityId = request.ModuleId.ToString()
//                };
//            }

//            List<ApiModel> apiModels = await RestApiHelper.GetApisAsync(request.SwaggerJson);

//            List<ModuleApiDTO> newModules = Mapper.Map<List<ModuleApiDTO>>(apiModels);
//            List<ModuleApiDTO> oldModules = Mapper.Map<List<ModuleApiDTO>>(module.ModuleApis);



//            List<ModuleApiCompareDTO> compareList = new List<ModuleApiCompareDTO>();

//            for (int i = 0; i < newModules.Count; i++)
//            {
//                new ModuleApiCompareDTO
//                {

//                }
//                newModules[0]
//            }
//        }
//    }
//}