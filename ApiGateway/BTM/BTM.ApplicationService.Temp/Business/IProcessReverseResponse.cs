using System;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.ResponseModels;

namespace ServiceBus.ApiGateway.BTM.Business
{
    public interface IProcessReverseResponse
    {
        BaseServiceCallResponse IsSuccess(string reqId, TrxReverseJobInfoConfig trxConfig, string rsCode,DateTime trxDateTime, DateTime? reverseDateTime=null);
    }
}
