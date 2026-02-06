using Mediator.Shaparak.TransferCardToCard.End.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.TransferCardToCard.End.Models
{
    public class Response
    {
        public string trackingNumber { get; set; }
        public long registrationDate { get; set; }
        public long transactionDate { get; set; }
        public int stan { get; set; }
        public int amount { get; set; }
        public string rrn { get; set; }
        public string additionalResponseData { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }
        public static Response Create(long registrationDate, string trackingNumber, int status, List<Errors> errors)
        {
            return new Response
            {
                trackingNumber = trackingNumber,
                registrationDate = registrationDate,
                status = status,
                errors = errors
            };

        }
        public static Response Create(IPGResponse requestItem, string additionalResponseData, long registrationDate,long transactionDate,int status)
        {
            return new Response
            {
                additionalResponseData = additionalResponseData,
                amount = requestItem.Amount.ToSafeInt(),
                registrationDate = registrationDate,
                rrn = requestItem.RefNumber.ToString(),
                stan = requestItem.SeqNumber.ToSafeInt(),
                status = status,
                trackingNumber = requestItem.TrackingNumber,
                transactionDate = transactionDate,
            };
        }
    }

    public class Errors
    {
        public int errorCode { get; set; }
        public string errorDescription { get; set; }
        public string referenceName { get; set; }
        public string originalValue { get; set; }
        public string extraData { get; set; }
        public static Errors Create(int errorCode, string errorDesc, string extraData, string originalValue, string referenceName)
        {
            return new Errors
            {
                errorCode = errorCode,
                errorDescription = errorDesc,
                extraData = extraData,
                originalValue = originalValue,
                referenceName = referenceName
            };
        }
    }
    public class IPGResponse
    {
        public string TransDate { get; set; }
        public int RsCode { get; set; }
        public long? RefNumber { get; set; }
        public long? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TrackingNumber { get; set; }
        public string Amount { get; set; }

        public static IPGResponse Create(SwitchIpgResponse switchIpgResponse, string amount, string trackingNumber)
        {
            if (switchIpgResponse is null)
                return null;

            return new IPGResponse
            {
                TransDate = switchIpgResponse.ResultData?.TransDate,
                RsCode = switchIpgResponse.RsCode,
                RefNumber = switchIpgResponse.ResultData?.RefNumber,
                SeqNumber = switchIpgResponse.ResultData?.SeqNumber,
                IsSuccess = switchIpgResponse.IsSuccess,
                Message = switchIpgResponse.Message,
                TrackingNumber = trackingNumber,
                Amount = amount,
            };
        }
    }

    public class SwitchIpgResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public SwitchResultData ResultData { get; set; }
    }
}
