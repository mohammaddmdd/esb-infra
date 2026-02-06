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
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ResultMessageService : IResultMessageService
    {
        private readonly BaseContext _context;
        private readonly IDashboardCacheService _cacheService;
        private readonly IMapper _mapper;
        private readonly IResultMessageExceptionFactory _resultMessageExceptionFactory;
        private readonly ILogger<ResultMessageService> _logger;

        public ResultMessageService(BaseContext context,
            IDashboardCacheService cacheService,
            IMapper mapper,
            IResultMessageExceptionFactory resultMessageExceptionFactory,
            ILogger<ResultMessageService> logger
            )
        {
            _context = context;
            _cacheService = cacheService;
            _mapper = mapper;
            _resultMessageExceptionFactory = resultMessageExceptionFactory;
            _logger = logger;
        }
        public async Task<List<ResultMessage>> GetList()
        {
            _logger.LogInformation("Starting GetList for ResultMessages");
            return await _context.ResultMessages.AsNoTracking().ToListAsync();
        }

        public async Task<ResultMessage> GetByRscode(int rscode)
        {
            _logger.LogInformation("Starting GetByRscode: rscode: {RsCode}", rscode);
            try
            {
                var result = await _context.ResultMessages.FindAsync(rscode);
                _logger.LogInformation("GetByRscode completed: rscode: {RsCode}", rscode);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching ResultMessage by RsCode: {RsCode}", rscode);
                throw;
            }
        }

        public async Task<bool> CheckExistsByRscode(int rscode)
        {
            _logger.LogInformation("Starting CheckExistsByRscode: rscode: {RsCode}", rscode);
            return await _context.ResultMessages.AnyAsync(a => a.RsCode == rscode);
        }
        public async Task<bool> Insert(ResultMessageInsertOrUpdateModel model)
        {
            _logger.LogInformation($"Starting Insert for ResultMessage. model : {model?.ToSafeJson()}");

            if (await _context.ResultMessages.AnyAsync(f => f.RsCode == model.RsCode))
            {
                _logger.LogWarning("Duplicate ResultMessage RsCode detected: RsCode: {RsCode}", model?.RsCode);
                throw _resultMessageExceptionFactory.DuplicateResutMessageRscode(model.RsCode);
            }

            if (await _context.ResultMessages.AnyAsync(f => f.Title.ToLower() == model.Title.ToLower()))
            {
                _logger.LogWarning("Duplicate ResultMessage Title detected: Title: {Title}", model?.Title);
                throw _resultMessageExceptionFactory.DuplicateResutMessageTitle(model.Title);
            }

            var resultMessage = _mapper.Map<ResultMessage>(model);

            _context.ResultMessages.Add(resultMessage);
            try
            {
                var resultMessageSaved = await _context.SaveChangesAsync(true) > 0;
                if (resultMessageSaved)
                {
                    _logger.LogInformation("ResultMessage inserted successfully: RsCode: {RsCode}, Title: {Title}", model.RsCode, model.Title);
                    var message = Message.Set(resultMessage);
                    await _cacheService.AddOrUpdateResultMsgByTitleAsync(model.Title, message);
                    await _cacheService.AddOrUpdateResultMsgByRscodeAsync(model.RsCode, message);
                    _logger.LogInformation("ResultMessage cache updated: RsCode: {RsCode}, Title: {Title}", model.RsCode, model.Title);
                }

                return resultMessageSaved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while inserting ResultMessage: RsCode: {RsCode}, Title: {Title}",
                    model?.RsCode, model?.Title);
                throw;
            }
        }

        public async Task<bool> Update(ResultMessageInsertOrUpdateModel model)
        {
            _logger.LogInformation($"Starting Update for ResultMessage. model : {model?.ToSafeJson()}");

            var resultMessage = await _context.ResultMessages.FirstOrDefaultAsync(f => f.RsCode == model.RsCode);

            if (resultMessage == null)
            {
                _logger.LogWarning("ResultMessage not found for update: RsCode: {RsCode}", model?.RsCode);
                throw _resultMessageExceptionFactory.ResultMessageNotFound(model.RsCode);
            }

            _logger.LogInformation("ResultMessage found for update: RsCode: {RsCode}, CurrentTitle: {CurrentTitle}",
                model.RsCode, resultMessage.Title);

            if (model.Title.ToLower() != resultMessage.Title.ToLower() && await _context.ResultMessages.AnyAsync(f => f.Title.ToLower() == model.Title.ToLower()))
            {
                _logger.LogWarning("Duplicate ResultMessage Title detected during update: Title: {Title}", model?.Title);
                throw _resultMessageExceptionFactory.DuplicateResutMessageTitle(model.Title);
            }

            resultMessage.Title = model.Title;
            resultMessage.RsCode = model.RsCode;
            resultMessage.FaMessage = model.FaMessage;
            resultMessage.EnMessage = model.EnMessage;

            try
            {
                var resultMessageSaved = await _context.SaveChangesAsync(true) > 0;

                if (resultMessageSaved)
                {
                    _logger.LogInformation("ResultMessage updated successfully: RsCode: {RsCode}, Title: {Title}", model.RsCode, model.Title);
                    await _cacheService.RemoveResultMessages(model.RsCode, model.Title);
                    var message = Message.Set(resultMessage);
                    await _cacheService.AddOrUpdateResultMsgByTitleAsync(model.Title, message);
                    await _cacheService.AddOrUpdateResultMsgByRscodeAsync(model.RsCode, message);
                    _logger.LogInformation("ResultMessage cache updated: RsCode: {RsCode}, Title: {Title}", model.RsCode, model.Title);
                }

                return resultMessageSaved;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating ResultMessage: RsCode: {RsCode}, Title: {Title}",
                    model?.RsCode, model?.Title);
                throw;
            }
        }

        public async Task<bool> Delete(int rscode)
        {
            _logger.LogInformation("Starting Delete for ResultMessage: rscode: {RsCode}", rscode);

            var resultMessage = await _context.ResultMessages.FirstOrDefaultAsync(f => f.RsCode == rscode);

            if (resultMessage == null)
            {
                _logger.LogWarning("ResultMessage not found for deletion: rscode: {RsCode}", rscode);
                throw _resultMessageExceptionFactory.ResultMessageNotFound(rscode);
            }

            _logger.LogInformation("ResultMessage found for deletion: RsCode: {RsCode}, Title: {Title}",
                rscode, resultMessage.Title);

            _context.ResultMessages.Remove(resultMessage);

            try
            {
                var resultMessageDeleted = await _context.SaveChangesAsync(true) > 0;

                if (resultMessageDeleted)
                {
                    _logger.LogInformation("ResultMessage deleted successfully: rscode: {RsCode}", rscode);
                    await _cacheService.RemoveResultMessages(resultMessage.RsCode, resultMessage.Title);
                }

                return resultMessageDeleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting ResultMessage: rscode: {RsCode}", rscode);
                throw;
            }
        }

        public async Task<bool> FillRedisByAllResultMessage()
        {
            _logger.LogInformation("Starting FillRedisByAllResultMessage");

            try
            {
                var messageList = _context.ResultMessages.AsNoTracking().AsEnumerable()
                    .Select(Message.Set).ToList();

                _logger.LogInformation("Fetched {Count} ResultMessages for Redis bulk insert", messageList.Count);

                var resultMessageSaved = await _cacheService.BulkInsertResultMsgByRscodeAsync(messageList);

                if (resultMessageSaved.Any(a => false))
                {
                    _logger.LogError("cache provider failed during BulkInsertResultMsgByRscode");
                    throw _resultMessageExceptionFactory.RedisProviderFailed();
                }

                resultMessageSaved = await _cacheService.BulkInsertResultMsgByTitleAsync(messageList);

                if (resultMessageSaved.Any(a => false))
                {
                    _logger.LogError("cache provider failed during BulkInsertResultMsgByTitle");
                    throw _resultMessageExceptionFactory.RedisProviderFailed();
                }

                _logger.LogInformation("FillRedisByAllResultMessage completed successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during FillRedisByAllResultMessage");
                throw;
            }
        }
    }
}
