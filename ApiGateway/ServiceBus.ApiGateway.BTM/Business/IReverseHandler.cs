using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.DomainModels;
using ServiceBus.ApiGateway.BTM.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IReverseHandler
    {
        Task<string> SendReverseByBillSerial(string reqId, string billSerialNumber, ActiveMqQueueName reqZone, string branch = "");
        Task<TransactionCodeResponseModel> FillTransactionCode(string reqId, string reqTrxId, ActiveMqQueueName reqZone, DateTime insertDateTime);
        Task<ReverseByTrxCodeResponseModel> SendReverseByTrxCode(string reqId, string trxCode, ActiveMqQueueName reqZone, DateTime insertDateTime, string branch = "");
        Task<string> SendReverseCancelSettleByTrxCode(string reqId, string trxCode, ActiveMqQueueName requestZone);
        Task<EsbResponse> SendReverseToEsb(string reqId, string model, ActiveMqQueueName requestZone, string endPointUri, string apiKey);
        Task<T> SendReverseToEsb<T>(string reqId, string model, ActiveMqQueueName requestZone, string endPointUri, string apiKey);
        Task<string> SendReverseBySerial(string reqId, string serial, ActiveMqQueueName requestZone, string methodName);
        Task<string> SendReverseByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, ActiveMqQueueName requestZone);
        Task<string> SendReverseLoanSettleByTrxCodeFileNumber(string reqId, string trxCode, string fileNum, ActiveMqQueueName requestZone);
        Task<string> SendRequestCoreByTid(string reqId, string reqTrxId, ActiveMqQueueName reqZone, string methodName, string branch = "");
        Task<string> SendCmsReverseRequest(string reqId, string reqTrxId, ActiveMqQueueName reqZone, Dictionary<string, string> queryStrings);
        Task<string> SendReverseByTrxCodeFileNumberPad(string reqId, string trxCode, string fileNum, ActiveMqQueueName requestZone);
    }
}
