using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ClientInfoAccessService : IClientInfoAccessService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IClientInfoAccessExceptionFactory _clientInfoAccessExceptionFactory;
        private const int AccessstringFormatLength = 4000;
        private readonly ILogger<ClientInfoAccessService> _logger;

        public ClientInfoAccessService(BaseContext context, IDashboardCacheService cacheService, IClientInfoAccessExceptionFactory clientInfoAccessExceptionFactory, ILogger<ClientInfoAccessService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            _clientInfoAccessExceptionFactory = clientInfoAccessExceptionFactory;
            _logger = logger;

        }

        public async Task<List<ClientInfoAccess>> GetClientInfoAccessesAsync()
        {
            _logger.LogInformation($"{nameof(GetClientInfoAccessesAsync)} started");

            try
            {
                var result = await context
                    .ClientInfoAccess
                    .ToListAsync();

                if (result != null && result.Any())
                    _logger.LogInformation($"{nameof(GetClientInfoAccessesAsync)} completed successfully - Count: {result.Count}");
                else
                    _logger.LogInformation($"{nameof(GetClientInfoAccessesAsync)} finished successfully without any fetched data.");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetClientInfoAccessesAsync)} failed");
                throw;
            }
        }

        public async Task AddClientInfoAccessAsync(IEnumerable<ClientInfoAccess> clientInfoAccesses)
        {
            _logger.LogDebug($"{nameof(AddClientInfoAccessAsync)} started . clientInfoAccesses : {clientInfoAccesses?.ToSafeJson()}");

            try
            {
                foreach (var item in clientInfoAccesses)
                {
                    var prevRecord = await context.ClientInfoAccess
                    .FirstOrDefaultAsync(s => s.UserName == item.UserName &&
                                              s.GateType == item.GateType &&
                                              s.Ip == item.Ip);

                    if (prevRecord != null)
                    {
                        _logger.LogWarning($"{nameof(AddClientInfoAccessAsync)} - Duplicate ClientInfoAccess detected - UserName: {item.UserName}, GateType: {item.GateType}, Ip: {item.Ip}");
                        throw _clientInfoAccessExceptionFactory.DuplicateForInput(prevRecord);
                    }
                }

                context.ClientInfoAccess.AddRange(clientInfoAccesses);
                await context.SaveChangesAsync(true);

                _logger.LogInformation($"{nameof(AddClientInfoAccessAsync)} completed successfully .");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(AddClientInfoAccessAsync)} failed");
                throw;
            }
        }


        public async Task DeleteClientInfoAccessAsync(IEnumerable<int> clientInfoAccessIds)
        {
            _logger.LogInformation($"{nameof(DeleteClientInfoAccessAsync)} started . Ids: {clientInfoAccessIds?.ToSafeJson()}");

            try
            {
                foreach (var item in clientInfoAccessIds)
                {
                    ClientInfoAccess clientInfoAccess = await GetClientInfoAccessAsync(item);

                    if (clientInfoAccess == null)
                        throw _clientInfoAccessExceptionFactory.ClientInfoAccessNotFound(item);

                    _logger.LogInformation($"{nameof(DeleteClientInfoAccessAsync)} - ClientInfoAccess found, attempting to delete . clientInfoAccess : {clientInfoAccess.ToSafeJson()}");

                    context.ClientInfoAccess.Remove(clientInfoAccess);

                    try
                    {
                        await context.SaveChangesAsync(true);
                        _logger.LogInformation($"{nameof(DeleteClientInfoAccessAsync)} completed successfully .");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"{nameof(DeleteClientInfoAccessAsync)} - SaveChanges failed - Id: {item}");
                        throw;
                    }
                    finally
                    {
                        await cacheService.RemoveClientInfoAccessAsync(clientInfoAccess.UserName, clientInfoAccess.Ip, clientInfoAccess.GateType);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(DeleteClientInfoAccessAsync)} failed");
                throw;
            }
        }


        public async Task<ClientInfoAccess> GetClientInfoAccessAsync(int clientInfoAccessId)
        {
            _logger.LogInformation($"{nameof(GetClientInfoAccessAsync)} started - Id: {clientInfoAccessId}");

            try
            {
                ClientInfoAccess clientInfoAccess = await context.ClientInfoAccess
                    .FirstOrDefaultAsync(c => c.Id == clientInfoAccessId);

                if (clientInfoAccess == null)
                {
                    _logger.LogWarning($"{nameof(GetClientInfoAccessAsync)} - ClientInfoAccess not found - Id: {clientInfoAccessId}");
                    throw _clientInfoAccessExceptionFactory.ClientInfoAccessNotFound(clientInfoAccessId);
                }

                _logger.LogInformation($"{nameof(GetClientInfoAccessAsync)} completed successfully . clientInfoAccess : {clientInfoAccess.ToSafeJson()}");

                return clientInfoAccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetClientInfoAccessAsync)} failed - Id: {clientInfoAccessId}");
                throw;
            }
        }

        public async Task<ClientInfoAccess> UpdateClientInfoAccess(ClientInfoAccess clientInfoAccess)
        {
            _logger.LogInformation($"{nameof(UpdateClientInfoAccess)} started . clientInfoAccess : {clientInfoAccess?.ToSafeJson()}");

            try
            {
                var _clientInfoAccess = await ValidateAndFetchClientInfoAccess(clientInfoAccess);

                _logger.LogInformation($"Original before update properties . clientInfoAccess : {_clientInfoAccess?.ToSafeJson()}");

                _clientInfoAccess.Ip = clientInfoAccess.Ip;
                _clientInfoAccess.UserName = clientInfoAccess.UserName;
                _clientInfoAccess.GateType = clientInfoAccess.GateType;
                _clientInfoAccess.Access = clientInfoAccess.Access;

                try
                {
                    await context.SaveChangesAsync(true);
                    _logger.LogInformation($"{nameof(UpdateClientInfoAccess)} completed successfully - Id: {_clientInfoAccess.Id}, UserName: {_clientInfoAccess.UserName}, Ip: {_clientInfoAccess.Ip}, GateType: {_clientInfoAccess.GateType}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"{nameof(UpdateClientInfoAccess)} - SaveChanges failed - Id: {clientInfoAccess?.Id}");
                    throw;
                }
                finally
                {
                    await cacheService.RemoveClientInfoAccessAsync(_clientInfoAccess.UserName, _clientInfoAccess.Ip, _clientInfoAccess.GateType);
                }

                return _clientInfoAccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateClientInfoAccess)} failed - Id: {clientInfoAccess?.Id}");
                throw;
            }
        }


        ///
        ///Dashboard v2 methods
        ///

        public async Task<ClientInfoAccessDTOV2> GetClientInfoAccessV2Async(int clientInfoAccessId)
        {
            _logger.LogInformation($"{nameof(GetClientInfoAccessV2Async)} started - Id: {clientInfoAccessId}");

            try
            {
                var clientInfo = await GetClientInfoAccessAsync(clientInfoAccessId);
                var result = new ClientInfoAccessDTOV2
                {
                    Id = clientInfo.Id,
                    UserName = clientInfo.UserName,
                    GateType = clientInfo.GateType,
                    Ip = clientInfo.Ip,
                    Accesses = MapFromStringFormatToAccessList(clientInfo.Access)
                };

                _logger.LogInformation($"{nameof(GetClientInfoAccessV2Async)} completed successfully . result : {result.ToSafeJson()}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(GetClientInfoAccessV2Async)} failed - Id: {clientInfoAccessId}");
                throw;
            }
        }

        public async Task<ClientInfoAccess> UpdateClientInfoAccessV2Async(ClientInfoAccess UpdatedclientInfoAccess)
        {
            _logger.LogInformation($"{nameof(UpdateClientInfoAccessV2Async)} started . UpdatedclientInfoAccess : {UpdatedclientInfoAccess?.ToSafeJson()}");

            try
            {
                var clientInfoAccessInDb = await ValidateAndFetchClientInfoAccess(UpdatedclientInfoAccess);

                if (clientInfoAccessInDb != null)
                    _logger.LogInformation($"Original before update properties . clientInfoAccessInDb : {clientInfoAccessInDb?.ToSafeJson()}");

                clientInfoAccessInDb.Ip = UpdatedclientInfoAccess.Ip;
                clientInfoAccessInDb.UserName = UpdatedclientInfoAccess.UserName;
                clientInfoAccessInDb.GateType = UpdatedclientInfoAccess.GateType;
                clientInfoAccessInDb.Access = ConvertAccessToStringFormat(UpdatedclientInfoAccess.Access);

                var resultUpdated = await context.SaveChangesAsync(true) > 0;

                if (resultUpdated)
                {
                    await cacheService.RemoveClientInfoAccessAsync(clientInfoAccessInDb.UserName, clientInfoAccessInDb.Ip, clientInfoAccessInDb.GateType);
                    _logger.LogInformation($"{nameof(UpdateClientInfoAccessV2Async)} completed successfully - Id: {clientInfoAccessInDb.Id}, UserName: {clientInfoAccessInDb.UserName}, Ip: {clientInfoAccessInDb.Ip}, GateType: {clientInfoAccessInDb.GateType}");
                }
                else
                {
                    _logger.LogWarning($"{nameof(UpdateClientInfoAccessV2Async)} - No changes detected - Id: {clientInfoAccessInDb.Id}");
                }

                return clientInfoAccessInDb;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{nameof(UpdateClientInfoAccessV2Async)} failed - Id: {UpdatedclientInfoAccess?.Id}");
                throw;
            }
        }


        #region private methods

        private async Task<ClientInfoAccess> ValidateAndFetchClientInfoAccess(ClientInfoAccess clientInfoAccess)
        {
            var _clientInfoAccess = await context.ClientInfoAccess.FirstOrDefaultAsync(c => c.Id == clientInfoAccess.Id);

            if (_clientInfoAccess == null)
                throw _clientInfoAccessExceptionFactory.ClientInfoAccessNotFound(clientInfoAccess.Id);

            var duplicateRecord = await context.ClientInfoAccess
                .FirstOrDefaultAsync(s => s.Id != clientInfoAccess.Id &&
                                     s.UserName == clientInfoAccess.UserName &&
                                     s.GateType == clientInfoAccess.GateType &&
                                     s.Ip == clientInfoAccess.Ip);

            if (duplicateRecord != null)
                throw _clientInfoAccessExceptionFactory.DuplicateForInput(duplicateRecord);

            return _clientInfoAccess;
        }


        private string ConvertAccessToStringFormat(string updatedAccess)
        {
            var accessInStringFormat = string.Concat(Enumerable.Repeat("0", AccessstringFormatLength));
            var stringBuilder = new StringBuilder(accessInStringFormat);

            var accessAsList = updatedAccess.Split(',').ToList();
            var removedPrefixAccessList = new List<string>();
            accessAsList.ForEach(a => removedPrefixAccessList.Add(a.Remove(0, 3)));

            removedPrefixAccessList.ForEach(a => stringBuilder[Convert.ToInt32(a)] = '1');

            return stringBuilder.ToString();
        }

        #region map FromFormat string to access
        private List<StringPlaceHolder> MapFromStringFormatToAccessList(string accessAsString)
        {
            var charArr = accessAsString.ToCharArray();
            var accessList = new List<StringPlaceHolder>();

            for (int i = 0; i < AccessstringFormatLength; i++)
                if (charArr[i] == '1')
                    accessList.Add(new StringPlaceHolder { Value = $"101{MapIndexToAccess(i)}" });

            return accessList;
        }

        private string MapIndexToAccess(int index)
        {
            var access = $"0000{index}";
            var validAccessLength = 4;
            return access.Substring(access.Length - validAccessLength);
        }
        #endregion

        #endregion
    }
}