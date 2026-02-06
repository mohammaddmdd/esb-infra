using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.IPG.Models.Interfaces;
using Mediator.IPG.Models.SubModels;
using IPG.Gateway.SwitchMessages;
using Mediator.IPG.Shareds;
using Newtonsoft.Json;

namespace Mediator.IPG.Models
{
    public class Result : IResponseBody
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BaseResultData ResultData { get; set; }

        public static Result CreateBase(Message message, RequestMessage outputRequest, ReturnMessage response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = BaseResultData.Set(outputRequest, response)
            };
        }
    }

    public class ResultCardInfo : Result
    {             
        public static Result Create(Message message, RequestMessage outputRequest, CardInformationRM response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataGetCardInfo.Set(outputRequest, response)
            };
        }
    }

    public class ResultTransferCard : Result
    {
        public static Result Create(Message message, RequestMessage outputRequest, PayOrderRM response)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataCardTransfer.Set(outputRequest, response)
            };
        }
    }

    public class ResultReverse : Result
    {
        public static Result Create(Message message, RequestMessage outputRequest, ReturnMessage response)
        {
            return CreateBase(message, outputRequest, response);
        }
    }

    //public class ResultInstallmentPayment : Result
    //{
    //    public ResultDataInstallmentPayment ResultData { get; set; }
    //    public static ResultInstallmentPayment Create(Message message, RequestMessage outputRequest, ReturnMessage response)
    //    {
    //        var result = CreateBase(message, outputRequest, response);
    //        return result as ResultInstallmentPayment;
    //    }
    //}

    public class ResultInstallmentPayment : Result
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataInstallmentPayment ResultData { get; set; }
       
        public static ResultInstallmentPayment CreateDetail(Message message, InstallmentPaymentConfirmationMessage outputRequest, InstallmentCheckAccountRM response)
        {
            if (message == null)
                return null;

            return new ResultInstallmentPayment()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataInstallmentPayment.Set(outputRequest, response)
            };
        }
        public static ResultInstallmentPayment CreateInstallmentPayment(Message message, InstallmentPaymentMessage outputRequest, InstallmentRM response)
        {
            if (message == null)
                return null;

            return new ResultInstallmentPayment()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataInstallmentPayment.Set(outputRequest, response)
            };

        }
    }

    public class ResultPinCardAuthenticate : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataPinCardAuthenticate ResultData { get; set; }

        public static ResultPinCardAuthenticate Create(Message message, CardAuthenticateRM response)
        {
            if (message is null)
                return null;

            return new ResultPinCardAuthenticate
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataPinCardAuthenticate.Create(response)
            };
        }
    }

    public class ResultBillPayment : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataBillPayment ResultData { get; set; }
        
        public static ResultBillPayment Create(Message message, BillPaymentMessage outputRequest, BillPaymentRM response)
        {
            if (message is null)
                return null;

            return new ResultBillPayment()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataBillPayment.Set(outputRequest, response)
            };

        }
    }

    public class ResultGetBalance : Result
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataGetBalance ResultData { get; set; }

        public static ResultGetBalance CreateDetail(Message message, GetBalanceMessage outputRequest, GetBalanceRM response)
        {
            if (message == null)
                return null;

            return new ResultGetBalance()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataGetBalance.Set(outputRequest, response)
            };
        }
    }

    public class ResultGetAccountInformation : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataGetAccountInformation ResultData { get; set; }

        public static ResultGetAccountInformation CreateDetail(Message message, AccountInformationMessage outputRequest, AccountInformationRM response)
        {
            if (message == null)
                return null;

            return new ResultGetAccountInformation()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataGetAccountInformation.Set(outputRequest, response)
            };
        }
    }

    public class ResultGetStatement : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataGetStatement ResultData { get; set; }

        public static ResultGetStatement CreateDetail(Message message, GetStatementMessage outputRequest, GetStatementRM response)
        {
            if (message == null)
                return null;

            return new ResultGetStatement()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataGetStatement.Set(outputRequest, response)
            };
        }
    }

    public class ResultTransferFromCardToAccount : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataTransferFromCardToAccount ResultData { get; set; }
        
        public static ResultTransferFromCardToAccount Create(Message message, TransferToAccountMessage outputRequest, TransferToAccountRM response)
        {
            if (message is null)
                return null;

            return new ResultTransferFromCardToAccount()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTransferFromCardToAccount.Set(outputRequest, response)
            };

        }
    }

    public class ResultChargeCard : Result
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataChargeCard ResultData { get; set; }

        public static ResultChargeCard CreateDetail(Message message, ChargeCardMessage outputRequest, ChargeCardRM response)
        {
            if (message == null)
                return null;

            return new ResultChargeCard()
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataChargeCard.Set(outputRequest, response)
            };
        }        
    }

    public class ResultCardAuthenticate : Result
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public new ResultDataCardAuthenticate ResultData { get; set; }

        public static ResultCardAuthenticate Create(Message message, RequestMessage outputRequest, CardAuthenticateRM response)
        {
            if (message is null)
                return null;

            return new ResultCardAuthenticate
            {
                IsSuccess = message.RsCode == (int)RsCodeType.Success,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataCardAuthenticate.Create(outputRequest, response)
            };
        }
    }
}
