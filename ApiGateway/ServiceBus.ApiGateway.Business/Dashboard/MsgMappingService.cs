using AutoMapper;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Polly;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System.Reflection;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class MsgMappingService : IMsgMappingService
    {
        private readonly BaseContext _context;
        private readonly IDashboardCacheService _cacheService;
        private readonly IMapper _mapper;
        private readonly IMsgMappingExceptionFactory _msgMappingExceptionFactory;
        private readonly IResultMessageService _resultMessageService;
        private readonly ILogger<MsgMappingService> _logger;

        public MsgMappingService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IMsgMappingExceptionFactory msgMappingExceptionFactory,
            IResultMessageService resultMessageService,
            ILogger<MsgMappingService> logger
        )
        {
            _context = context;
            _cacheService = cacheService;
            _mapper = mapper;
            _msgMappingExceptionFactory = msgMappingExceptionFactory;
            _resultMessageService = resultMessageService;
            _logger = logger;
        }

        public async Task<List<ThirdPartyMsgMapping>> GetList()
        {
            _logger.LogInformation("Starting GetList for ThirdPartyMsgMappings");

            return await _context.ThirdPartyMsgMappings.Include(i => i.ResultMessage)
                                                                  .OrderBy(o => o.SourceName)
                                                                  .AsNoTracking()
                                                                  .ToListAsync();
        }

        public async Task<bool> Insert(MsgMappingBaseModel model)
        {
            _logger.LogInformation($"Starting Insert for MsgMapping. model : {model?.ToSafeJson()}");

            if (await _context.ThirdPartyMsgMappings.AnyAsync(a =>
                a.SourceName.ToLower() == model.SourceName.ToLower() &&
                a.SourceRsCode.ToLower() == model.SourceRsCode.ToLower()))
            {
                _logger.LogWarning("Duplicate MsgMapping detected: SourceName: {SourceName}, SourceRsCode: {SourceRsCode}",
                    model?.SourceName, model?.SourceRsCode);
                throw _msgMappingExceptionFactory.DuplicateMsgMapping(model.SourceName, model.SourceRsCode);
            }

            var resultMessage = await _resultMessageService.GetByRscode(model.RsCode);
            if (resultMessage == null)
            {
                _logger.LogWarning("ResultMessage not found: RsCode: {RsCode}", model?.RsCode);
                throw _msgMappingExceptionFactory.ResultMessageNotFound(model.RsCode);
            }

            _logger.LogInformation("ResultMessage found: RsCode: {RsCode}, Title: {Title}", model.RsCode, resultMessage.Title);

            var msgMapping = new ThirdPartyMsgMapping
            {
                SourceRsCode = model.SourceRsCode,
                SourceName = model.SourceName,
                IPGRsCode = model.RsCode,
                ResultMessage = resultMessage
            };

            _context.ThirdPartyMsgMappings.Add(msgMapping);
            bool msgMappingSaved = false;

            try
            {
                try
                {
                    await _context.SaveChangesAsync(true);
                    _logger.LogInformation("MsgMapping inserted successfully: SourceName: {SourceName}, SourceRsCode: {SourceRsCode}",
                        model.SourceName, model.SourceRsCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SaveChangeError while inserting MsgMapping: SourceName: {SourceName}", model?.SourceName);
                    throw;
                }
                finally
                {
                    await _cacheService.AddOrUpdateThirdPartyMsgAsync(model.SourceName, model.SourceRsCode, ThirdPartyMsgMappingModel.Set(msgMapping));
                }

            }
            catch (Exception ex)
            {
                if (ex?.InnerException?.InnerException?.Message?.Contains("RSCode Is Reserved") == true)
                    throw _msgMappingExceptionFactory.ReservedMsgMapping(model.SourceName, model.SourceRsCode);
            }
            return msgMappingSaved;

        }

        public async Task<bool> Delete(MsgMappingBaseModel model)
        {
            _logger.LogInformation($"Starting Delete for MsgMapping. model : {model?.ToSafeJson()}");

            var msgMapping = await _context.ThirdPartyMsgMappings.FirstOrDefaultAsync(f => f.SourceName.ToLower() == model.SourceName.ToLower() &&
                                                                                           f.SourceRsCode.ToLower() == model.SourceRsCode.ToLower());
            if (msgMapping == null)
            {
                _logger.LogWarning("MsgMapping not found for deletion: SourceName: {SourceName}, SourceRsCode: {SourceRsCode}",
                    model?.SourceName, model?.SourceRsCode);
                throw _msgMappingExceptionFactory.MsgMappingNotFound(model.SourceName, model.SourceRsCode);
            }

            _logger.LogInformation($"MsgMapping found for deletion: msgMapping : {msgMapping.ToSafeJson()}");

            _context.ThirdPartyMsgMappings.Remove(msgMapping);

            try
            {
                await _context.SaveChangesAsync(true);
                _logger.LogInformation("MsgMapping deleted successfully: SourceName: {SourceName}, SourceRsCode: {SourceRsCode}",
                    model.SourceName, model.SourceRsCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting MsgMapping: SourceName: {SourceName}, SourceRsCode: {SourceRsCode}",
                    model?.SourceName, model?.SourceRsCode);
                throw;
            }
            finally
            {
                await _cacheService.RemoveThirdPartyMsgAsync(msgMapping.SourceName, msgMapping.SourceRsCode);
            }

            return true;
        }

        public async Task<bool> FillRedisByAllMsgMapping()
        {
            _logger.LogInformation("Starting FillRedisByAllMsgMapping");

            try
            {
                var thirdPartylist = _context.ThirdPartyMsgMappings.Include(i => i.ResultMessage).AsNoTracking().AsEnumerable()
                    .Select(ThirdPartyMsgMappingModel.Set).ToList();

                _logger.LogInformation("Fetched {Count} ThirdPartyMsgMappings for Redis bulk insert", thirdPartylist.Count);

                var msgMappingSaved = await _cacheService.BulkInsertThirdPartyMsgAsync(thirdPartylist);

                if (msgMappingSaved.Any(a => false))
                {
                    _logger.LogError("Redis provider failed during FillRedisByAllMsgMapping");
                    throw _msgMappingExceptionFactory.RedisProviderFailed();
                }

                _logger.LogInformation("FillRedisByAllMsgMapping completed successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during FillRedisByAllMsgMapping");
                throw;
            }
        }

    }
}
