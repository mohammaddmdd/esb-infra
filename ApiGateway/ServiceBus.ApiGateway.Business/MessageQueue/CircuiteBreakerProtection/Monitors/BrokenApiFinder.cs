//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Infrastructures.CircuitBreaker.Infra.Configs;
//using System.Linq;
//using ServiceBus.ApiGateway.Infra.DataContext.EF;
//using Microsoft.EntityFrameworkCore;
//using Infrastructures.CircuitBreaker;
//using Microsoft.Extensions.Logging;

//namespace ServiceBus.ApiGateway.Business.MessageQueue
//{
//    public class BrokenApiFinder : IBrokenApiFinder
//    {
//        private readonly ICircuitBreakerContainer _circuitBreakerContainer;
//        private readonly CircuitBreakerConfigurations _circuitBreakerConfigurations;
//        private readonly BaseContext _context;
//        private readonly ILogger _logger;

//        public BrokenApiFinder(CircuitBreakerConfigurations circuitBreakerConfigurations,
//            BaseContext context, ICircuitBreakerContainer circuitBreakerContainer, ILogger<BrokenApiFinder> logger)
//        {
//            _circuitBreakerConfigurations = circuitBreakerConfigurations;
//            _context = context;
//            _circuitBreakerContainer = circuitBreakerContainer;
//            _logger = logger;
//        }

//        public async Task FindBasedOnBrokenMediator(ICircuitBreaker circuit)
//        {
//            if (!_circuitBreakerConfigurations.ActiveMediatorInAllApis)
//                return;

//            if (string.IsNullOrWhiteSpace(circuit.BrokenMediator))
//                return;

//            var moduleApis = await FindModuleApis(circuit.BrokenMediator);//todo: check both rest and soap 

//            moduleApis.ForEach(async api=>
//            {
//                if (api == circuit.Id)
//                    return;//todo: chek to avoid infinit loop

//                var cb = await _circuitBreakerContainer.Get(api);
//                cb.SetStateAsOpenByMonitoring();
//            });
//        }

//        private async Task<List<string>> FindModuleApis(string mediatorName)
//        {
//            try
//            {
//                //todo: impo=> exclude mediator.empty 
//                return await _context.ModuleApis
//                                        .Include(moduleApi => moduleApi.ModuleApiSteps)
//                                            .ThenInclude(moduleApiStep => moduleApiStep.Mediator)
//                                        .Include(moduleApi => moduleApi.Module)
//                                        .Where(moduleApi => moduleApi.ModuleApiSteps.Any(step => step.Mediator.NameSpace.ToUpper() == mediatorName && moduleApi.IsCircuitBreakerActive))
//                                        .Select(moduleApi => $"{moduleApi.Module.ModuleSection}/{moduleApi.ApiUrl}")
//                                        .ToListAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, ex.Message);
//                return null;
//            }
//        }
//    }
//}

