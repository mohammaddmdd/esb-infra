using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ApiGateway.Infra.DataContext.EF;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class CircuitBreakerService : ICircuitBreakerService
    {
        #region properties & constructors 

        private readonly BaseContext _context;
        private readonly ICircuitBreakerExceptionFactory _circuitBreakerExceptionFactory;
        private readonly ICircuitBreakerRepository _circuitBreakerRepository;
        private readonly IDashboardCircuitBreakerCacheProvider _cacheProvider;
        private readonly ICurrentUser _currentUser;
        private readonly CircuitBreakerConfigurations _configurations;
        private readonly ILogger<CircuitBreakerService> _logger;

        public CircuitBreakerService(BaseContext context, ICircuitBreakerExceptionFactory circuitBreakerExceptionFactory,
                             IDashboardCacheService cacheService, IMapper mapper, ICircuitBreakerRepository circuitBreakerRepository,
                             IDashboardCircuitBreakerCacheProvider cacheProvider, ICurrentUser currentUser, CircuitBreakerConfigurations configurations,
                             ILogger<CircuitBreakerService> logger)
        {
            _context = context;
            _circuitBreakerExceptionFactory = circuitBreakerExceptionFactory;
            _circuitBreakerRepository = circuitBreakerRepository;
            _cacheProvider = cacheProvider;
            _currentUser = currentUser;
            _configurations = configurations;
            _logger = logger;
        }

        #endregion

        #region client services

        public async Task<List<CircuitbreakeStateChangeHistory>> GetCircuitbreakeStateChangeHistoryListAsync()
        {
            _logger.LogInformation($"{nameof(GetCircuitbreakeStateChangeHistoryListAsync)} started");

            try
            {
                var result = await _context.CircuitbreakeStateChangeHistorys
                                            .AsNoTracking()
                                            .OrderByDescending(s => s.LastChangeState)
                                            .Select(s => new CircuitbreakeStateChangeHistory
                                            {
                                                Id = s.Id,
                                                circuitBreakerStateChanger = s.circuitBreakerStateChanger,
                                                CircuiteId = s.CircuiteId,
                                                CircuitState = s.CircuitState,
                                                FailureCode = s.FailureCode,
                                                FailureContent = s.FailureContent,
                                                LastChangeState = s.LastChangeState,
                                                ReporterNodeId = s.ReporterNodeId
                                            }).ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetCircuitbreakeStateChangeHistoryListAsync)} completed successfully - Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetCircuitbreakeStateChangeHistoryListAsync)} finished successfully without any fetched data.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetCircuitbreakeStateChangeHistoryListAsync)} failed");
                throw _circuitBreakerExceptionFactory.CircuitbreakeStateChangeHistoryFailed(ex);
            }
        }

        public async Task<List<CurrentCircuitBreakerState>> GetCurrentCircuitBreakerStateListAsync()
        {
            _logger.LogInformation($"{nameof(GetCurrentCircuitBreakerStateListAsync)} started");

            try
            {
                var result = await _context.CurrentCircuitBreakerStates
                                           .AsNoTracking()
                                           .OrderByDescending(s=> s.LastUpdateDateTime)
                                           .Select(s => new CurrentCircuitBreakerState
                                           {
                                               Id = s.Id,
                                               circuitBreakerStateChanger = s.circuitBreakerStateChanger,
                                               CircuitState = s.CircuitState,
                                               FailureCode = s.FailureCode,
                                               FailureContent = s.FailureContent,
                                               ReporterNodeId = s.ReporterNodeId,
                                               BrokenMediator = s.BrokenMediator,
                                               CreationDateTime = s.CreationDateTime,
                                               LastUpdateDateTime = s.LastUpdateDateTime,
                                               CircuitId = s.CircuitId
                                           }).ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetCurrentCircuitBreakerStateListAsync)} completed successfully - Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetCurrentCircuitBreakerStateListAsync)} finished successfully without any fetched data.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetCurrentCircuitBreakerStateListAsync)} failed");
                throw _circuitBreakerExceptionFactory.CurrentCircuitBreakerStateFailed(ex);
            }
        }

        public async Task CloseCircuitManually(string circuitId)
        {
            _logger.LogInformation($"{nameof(CloseCircuitManually)} started - CircuitId: {circuitId}");

            try
            {
                var circuit = (ApiCircuitBreaker)await _cacheProvider.GetDashboard(circuitId, 0, 0, _configurations);
                if (circuit == null)
                {
                    _logger.LogWarning($"{nameof(CloseCircuitManually)} - Circuit not found in cache, removing state - CircuitId: {circuitId}");
                    await _circuitBreakerRepository.RemoveState(circuitId, _configurations.UseConnectionPool);
                    return;
                }

                _logger.LogWarning($"Circuit found . circuit : {circuit.ToSafeJson()}");

                var userId = "Dashboard/" + _currentUser.GetUserId();
                circuit.UseConnectionPool = _configurations.UseConnectionPool;
                circuit.SetStateAsClosedManually(userId);

                await _cacheProvider.RemoveDashboard(circuit.Id);
                if (await _circuitBreakerRepository.RemoveState(circuit))
                    await _circuitBreakerRepository.AddHistory(new List<ApiCircuitBreaker> { circuit });

                _logger.LogInformation($"{nameof(CloseCircuitManually)} completed successfully - CircuitId: {circuitId}, ClosedBy: {userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(CloseCircuitManually)} failed - CircuitId: {circuitId}");
                throw _circuitBreakerExceptionFactory.CloseCircuitManuallyFailed(circuitId, ex);
            }
        }


        //public async Task OpenCircuitManually(ApiCircuitBreaker circuit)
        //{
        //    circuit.CircuitBreakerStateChanger = CircuitBreakerStateChanger.Manual;
        //    //circuit.ReporterNodeId = "Dashboard/" + _currentUser.GetUserId();//todo : fill with current user of dashboard

        //    await _cacheProvider.AddOrUpdateDashboard(circuit);
        //    _circuitBreakerRepository.AddState(circuit);
        //    _circuitBreakerRepository.AddHistory(circuit);
        //}


        public async Task<string> GetCircuitbreakeStateChangeHistoryAsync(int id)
        {
            _logger.LogInformation($"{nameof(GetCircuitbreakeStateChangeHistoryAsync)} started - Id: {id}");

            try
            {
                var result = (await _context.CircuitbreakeStateChangeHistorys.SingleOrDefaultAsync(s => s.Id == id))?.CircuitBreaker;

                if (string.IsNullOrWhiteSpace(result))
                    _logger.LogWarning($"{nameof(GetCircuitbreakeStateChangeHistoryAsync)} - CircuitBreaker history not found - Id: {id}");
                else
                    _logger.LogInformation($"{nameof(GetCircuitbreakeStateChangeHistoryAsync)} completed successfully . CircuitBreaker found : {result.ToSafeJson()}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetCircuitbreakeStateChangeHistoryAsync)} failed - Id: {id}. msg:{ex.Message}");
                throw;
            }
        }

        public async Task<List<CircuitbreakeStateChangeHistory>> GetHistoryItemsAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                _logger.LogInformation($"{nameof(GetHistoryItemsAsync)} started - FromDate: {fromDate:yyyy-MM-dd}, ToDate: {toDate:yyyy-MM-dd}");

                var from = new DateTime(fromDate.Year, fromDate.Month, fromDate.Day, 0, 0, 0);
                var to = new DateTime(toDate.Year, toDate.Month, toDate.Day, 23, 59, 59);

                var result = await _context.CircuitbreakeStateChangeHistorys
                                            .AsNoTracking()
                                            .Where(x => x.LastChangeState >= from && x.LastChangeState <= to)
                                            .Select(s => new CircuitbreakeStateChangeHistory
                                            {
                                                Id = s.Id,
                                                circuitBreakerStateChanger = s.circuitBreakerStateChanger,
                                                CircuiteId = s.CircuiteId,
                                                CircuitState = s.CircuitState,
                                                FailureCode = s.FailureCode,
                                                FailureContent = s.FailureContent,
                                                LastChangeState = s.LastChangeState,
                                                ReporterNodeId = s.ReporterNodeId
                                            }).ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetHistoryItemsAsync)} completed successfully - Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetHistoryItemsAsync)} finished successfully without any fetched data.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetHistoryItemsAsync)} failed - FromDate: {fromDate:yyyy-MM-dd}, ToDate: {toDate:yyyy-MM-dd}");
                throw _circuitBreakerExceptionFactory.CircuitbreakeStateChangeHistoryFailed(ex);
            }
        }


        #endregion
    }
}
