using System.Buffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System.Threading;
using Microsoft.Extensions.Caching.Memory;
using Org.BouncyCastle.Crypto.Digests;
using System.Drawing;
using ServiceBus.ApiGateway.BTM.Configs;
using Microsoft.Extensions.Options;
using Options = ServiceBus.ApiGateway.BTM.Configs.Options;

namespace BTM.ApplicationService.Temp.ApplicationServices.Transactions.TransactionReverseHandlers
{
    public class ByKindStepTransactionReverseHandler : TransactionReverseHandler
    {
        private List<object> _tranReversedModels;
        private List<string> _tranKindReversed;
        private string[] _kindSteps;
        private string[] _successfullKindSteps;
        private string _token;
        private Options _options;
        private static readonly SemaphoreSlim GetSampleLock = new SemaphoreSlim(1, 1);

        public ByKindStepTransactionReverseHandler(Transaction transaction,
                                                   TransactionsContext dbContext,
                                                   IGeneralReverseManager generalReverseManager,
                                                   ILogger logger,
                                                   IMemoryCache memoryCache,
                                                   string token, Options options)
        : base(transaction, dbContext, generalReverseManager, logger, options,memoryCache, token)
        {
            _token = token;
            _options = options;
        }

        protected override async Task ExtractReverseCollection()
        {
            Logger.LogInformation($"Req- {Transaction.RequestId} - Rev TrxId: {Transaction.TransactionId} - KindStep:{Transaction.TransactionKindStep} - ReversedKind:{Transaction.TransactionKindReversed}.");

            _kindSteps = Transaction.TransactionKindStep?.SplitString(",");

            var dbReversedModels = ExtractReverseObject(Transaction.ReversedObject);
            _tranReversedModels = dbReversedModels.Any()
                ? Enumerable.Range(0, _kindSteps.Length).Select(i => i > dbReversedModels.Count - 1 ? null : dbReversedModels[i]).ToList()
                : Enumerable.Range(0, _kindSteps.Length).Select(s => (object)null).ToList();

            var dbReversedKind = Transaction.TransactionKindReversed?.SplitString(",").ToList() ?? new List<string>();
            _tranKindReversed = dbReversedKind.Any()
                ? Enumerable.Range(0, _kindSteps.Length).Select(i => i > dbReversedKind.Count - 1 ? "NotModified" : dbReversedKind[i]).ToList()
                : Enumerable.Range(0, _kindSteps.Length).Select(s => "NotModified").ToList();

            if (_kindSteps.Any(a => a.ToLower().EndsWith("_inquiry")))
                await GetLastSuccessTrxKindSteps();

            ReverseCollection = GeneralReverseManager.GetReverseCollection(Transaction, GetReversedResult, _tranReversedModels, _tranKindReversed);
        }











        private async Task GetLastSuccessTrxKindSteps()
        {
            try
            {
                string sampleKey = $"{Transaction.ModuleApiId}_{Transaction.EsbRequestZone}";

                 _successfullKindSteps = _memoryCache.Get<string[]>(sampleKey);
                if (_successfullKindSteps == null)
                {
                    try
                    {
                        await GetSampleLock.WaitAsync();

                        _successfullKindSteps = _memoryCache.Get<string[]>(sampleKey);
                        if (_successfullKindSteps == null)
                        {
                            Transaction sample = null;
                            int counter = 1;
                            while (sample is null && counter <=  _options.Job.ReverseJobInfo.LastSuccessTrxKindStepPeriodDays)
                            {
                                sample = DbContext.Transactions
                                    .FirstOrDefault(m =>
                                                   m.InsertDate > DateTime.Now.AddDays(-counter) &&
                                                   m.InsertDate < (counter == 1 ? DateTime.Now.AddMinutes(-5) : DateTime.Now.AddDays(-counter + 1)) &&
                                                   m.ModuleApiId == Transaction.ModuleApiId &&
                                                   m.EsbRequestZone == Transaction.EsbRequestZone &&
                                                   m.State == ServiceBus.ApiGateway.Core.Business.Enums.TransactionState.Success);

                                if (sample != null)
                                {
                                    _successfullKindSteps = sample.TransactionKindStep?.SplitString(",");
                                    if (_successfullKindSteps != null)
                                        _memoryCache.Set(sampleKey, _successfullKindSteps);
                                }
                                counter++;
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                         
                        GetSampleLock.Release();
                    }

                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"GetSampleSuccessTransaction", ex);
            }
        }

        protected override async Task DoReverseAndCollectReversedResultIfNeed(string tranKindReversedFailMessage, bool? forceReverse = null)
        {

            var isMultiReverse = _kindSteps?.Length > 1;

            if (isMultiReverse && _kindSteps.SkipLast(1).Any(a => a.ToLower().EndsWith("_inquiry")))
            {
                transactionState = ServiceBus.ApiGateway.Core.Business.Enums.TransactionState.Contradiction;
                Logger.LogWarning("cannot reverse trx with success inqury");
                return;
            }

            foreach (var item in ReverseCollection)
            {

                var doReverse = await item.ReverseManager.DoReverseVer02(item.RequestId, item.TransactionId, item.RequestTransactionId, forceReverse, _token);

                if (doReverse.IsSuccess && doReverse.InquiryState == InquiryState.Success)
                {
                    if (_successfullKindSteps != null && _successfullKindSteps.Count() == _kindSteps.Length)
                        transactionState = ServiceBus.ApiGateway.Core.Business.Enums.TransactionState.Success;
                    else
                        transactionState = ServiceBus.ApiGateway.Core.Business.Enums.TransactionState.Contradiction;
                    break;
                }
                else if (!doReverse.IsSuccess)
                {
                    TotalReverseResult = false;
                    LastUnsuccessMsg = doReverse.Message;
                    LastUnsuccessRsCode = doReverse.RsCode;
                    if (doReverse.InquiryState == InquiryState.Success || doReverse.InquiryState == InquiryState.Failed)
                    {
                        transactionState = ServiceBus.ApiGateway.Core.Business.Enums.TransactionState.Contradiction;
                        Logger.LogWarning("response from reverse method is not acceptable.");
                    }
                }

                _tranReversedModels[item.FlowIndex] = doReverse.ReverseResult;
                _tranKindReversed[item.FlowIndex] = doReverse.IsSuccess
                                ? doReverse.TransactionKind.ToString()
                                : tranKindReversedFailMessage;

                IsRequierdChangeTrx = isMultiReverse || !doReverse.SkipUnSuccessTrx;
                if (!TotalReverseResult && !Transaction.SkipFailedReverse)
                    break;

                if (GetReversedResult && doReverse.IsSuccess)
                    ReversedCollection.Add(doReverse.ReverseResult);
            }

            if (IsRequierdChangeTrx)
            {
                Transaction.ReversedObject = _tranReversedModels.ToSafeJson();
                Transaction.TransactionKindReversed = string.Join(",", _tranKindReversed).TrimEnd(',');
            }
        }


        protected override async Task CheckReverseResultAsync()
        {
            if (TotalReverseResult)
                return;

            await DbContext.SaveChangesAsync();
            throw new FaildToReverseTransacionException(LastUnsuccessRsCode, LastUnsuccessMsg);
        }
        private List<object> ExtractReverseObject(string reversedObject)
        {
            if (string.IsNullOrWhiteSpace(reversedObject))
                return new List<object>();

            if (reversedObject.StartsWith('['))
                return reversedObject.JsonDeserialize<List<object>>();

            return new List<object> { reversedObject.JsonDeserialize<object>() };
        }
    }
}

