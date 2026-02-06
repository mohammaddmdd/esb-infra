using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.IPGApplication;
using Mediator.IPG.DbLayer.Models;
using Mediator.IPG.DbLayer.Services;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.IPG.DbLayer.Commands
{
    public class BankBinServices : BasicService
    {
        public BankBinServices(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService) : base(_dispatcherMessage, _logger, _requestManager, _cacheService)
        {
        }

        public async Task<List<BankBin>> Get(bool useCache = true)
        {
            bool useLock=false;
            try
            {
                var result = string.Empty;

                if (useCache)
                {
                    result = await cacheService.GetKey<string>(RedisKeyConst.BankBins);
                    if (string.IsNullOrEmpty(result))
                    {
                        useLock = true;
                        dbLock.WaitAsync();
                        result = await cacheService.GetKey<string>(RedisKeyConst.BankBins);
                        if (string.IsNullOrEmpty(result))
                        {
                            result = await GetFromDb();
                            if (!string.IsNullOrEmpty(result))
                                await cacheService.SetAsync(RedisKeyConst.BankBins, result, null);
                        }
                    }
                }
                else
                    result = await GetFromDb();

                return result?.JsonDeserialize<List<BankBin>>();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (useLock)
                    dbLock.Release();
            }
        }

        public async Task<BankBin> GetBankByBin(int bin, bool useCache = true)
        {
            BankBin res = null;
            try
            {
                var banksCollection = await Get(useCache);
                res = banksCollection.SingleOrDefault(a => a.Bin == bin);

                if (res == null)
                    throw new MediatorException("BankBin not found",(int)RsCodeType.IncorrectCardNumber);
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                ex.Data.Add("Bank Bin", bin);
                logger.LogError(ex, ex.Message);
            }

            return res;
        }

        public async Task<string> GetFromDb()
        {
            var dbReq = DataBaseRequest.Create(
                command: "select * from dbo.BankBins",
                commandOperator: DbCommandOperator.QueryAsync
            );

            return await dbManagement.Get(dbReq);
        }
    }
}
