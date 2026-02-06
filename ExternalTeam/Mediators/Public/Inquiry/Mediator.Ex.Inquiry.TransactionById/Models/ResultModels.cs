using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Inquiry.TransactionById.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Inquiry.TransactionById.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public static Result Set(Message message)
        {
            if (message == null)
                return null;

            return new ResultOrginalTran
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
            };
        }
    }

    public class ResultTranList : Result
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTranList ResultData { get; set; }

        public static Result Set(Message message, List<object> response)
        {
            if (message == null)
                return null;

            return new ResultTranList
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataTranList.Set(response)
            };
        }
    }

    public class ResultOrginalTran : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataOriginalTran ResultData { get; set; }

        //public static Result Set(Message message, OriginalTransResponse response)
        //{
        //    if (message == null)
        //        return null;

        //    return new ResultOrginalTran
        //    {
        //        RsCode = message.RsCode,
        //        IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
        //        Message = message.FaMessage,
        //        ResultData = ResultDataOriginalTran.Set(response)
        //    };
        //}
        public static Result Set(Message message, List<OriginalTransResponse> response)
        {
            if (message == null)
                return null;

            return new ResultOrginalTran
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataOriginalTran.Set(response)
            };
        }
    }

    public class ResultSayahFollowCode : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataSayahFollowCode ResultData { get; set; }

        public static Result Set(Message message, List<SayahFollowCodeResponse> response)
        {
            if (message == null)
                return null;

            return new ResultSayahFollowCode
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataSayahFollowCode.Set(response)
            };
        }
    }

    public class ResultBillPayment : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataBillPayment ResultData { get; set; }

        public static Result Set(Message message, List<BillPaymentResponse> response)
        {
            if (message == null)
                return null;

            return new ResultBillPayment
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataBillPayment.Set(response)
            };
        }
    }

    public class ResultThirdPartyPayment : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataThirdPartyPayment ResultData { get; set; }

        public static Result Set(Message message, List<ThirdPartyPaymentResponse> response)
        {
            if (message == null)
                return null;

            return new ResultThirdPartyPayment
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataThirdPartyPayment.Set(response)
            };
        }
    }

    public class ResultChargeTopupPayment : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataChargeTopupPayment ResultData { get; set; }

        public static Result Set(Message message, List<ChargeTopupPaymentResponse> response)
        {
            if (message == null)
                return null;

            return new ResultChargeTopupPayment
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataChargeTopupPayment.Set(response)
            };
        }
    }

    public class ResultFinalizePromissory : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataFinalizePromissory ResultData { get; set; }

        public static Result Set(Message message, List<FinalizePromissoryResponse> response)
        {
            if (message == null)
                return null;

            return new ResultFinalizePromissory
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataFinalizePromissory.Set(response)
            };
        }
    }

    public class ResultCharging : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataCharging ResultData { get; set; }

        public static Result Set(Message message, List<ChargingResponse> response)
        {
            if (message == null)
                return null;

            return new ResultCharging
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataCharging.Set(response)
            };
        }
    }

    public class ResultBillCharge : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataBillCharge ResultData { get; set; }

        public static Result Set(Message message, List<BillChargeResponse> response)
        {
            if (message == null)
                return null;

            return new ResultBillCharge
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1 || message.RsCode == 1122,
                Message = message.FaMessage,
                ResultData = ResultDataBillCharge.Set(response)
            };
        }
    }
}
