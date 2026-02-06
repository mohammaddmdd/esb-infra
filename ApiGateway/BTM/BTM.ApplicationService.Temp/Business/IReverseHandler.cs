using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IReverseHandler
    {
        Task<string> SendReverseByBillSerial(string reqId, string billSerialNumber, QueueExecutorZone reqZone, string endPointAddress, string branch = "", MetaData metaData = null);
        Task<TransactionCodeResponseModel> FillTransactionCode(string reqId, string reqTrxId, QueueExecutorZone reqZone, DateTime insertDateTime, string endPointAddress, MetaData metaData = null);
        Task<ReverseByTrxCodeResponseModel> SendReverseByTrxCode(string reqId, string trxCode, QueueExecutorZone reqZone, DateTime insertDateTime, string endPointAddress, string branch = "", MetaData metaData = null);
        Task<string> SendReverseCancelSettleByTrxCode(string reqId, string trxCode, QueueExecutorZone requestZone, string endPointAddress);
        Task<EsbResponse> SendReverseToEsb(string reqId, string model, QueueExecutorZone requestZone, string endPointUri, string apiKey);
        Task<T> SendReverseToEsb<T>(string reqId, string model, QueueExecutorZone requestZone, string endPointUri, string apiKey);
        Task<string> SendReverseBySerial(string reqId, string serial, QueueExecutorZone requestZone, string endPointAddress, string methodName, MetaData metaData = null);
        Task<string> SendReverseByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, string location, QueueExecutorZone requestZone, string endPointAddress, MetaData metaData = null);
        Task<string> SendReverseByTrxCodeFileNumber(string reqId, string reqTrxId, string trxCode, string fileNum, string methodName, QueueExecutorZone requestZone, string endPointAddress, string accessToken = null);
        Task<string> SendRequestCoreByTid(string reqId, string reqTrxId, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "", MetaData metaData = null);
        Task<string> SendCmsReverseRequest(string reqId, string reqTrxId, QueueExecutorZone reqZone, Dictionary<string, string> queryStrings);
        Task<string> SendReverseByTrxCodeFileNumberlocationPad(string reqId, string trxCode, string fileNum, string location, QueueExecutorZone requestZone, string endPointAddress, MetaData metaData = null);
        Task<string> SendReverseLoanSettleByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, QueueExecutorZone requestZone, string endpointAddress, MetaData metaData = null, string location = null);
        Task<string> SendReverseByTrxCode(string reqId, string trxCode, string methodName, QueueExecutorZone requestZone, string endPointAddress, string transactionName);
        Task<string> SendRequestCoreByTidAndDueDate(string reqId, string reqTrxId, string reqDueDate, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "");
        Task<string> SendRequestCoreBySayadId(string reqId, string sayadId, QueueExecutorZone reqZone, string methodName, string endPointAddress, string branch = "", MetaData metaData = null);
    }
}