using Mediator.Shaparak.ReverseTransaction.End.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Shaparak.ReverseTransaction.End.Models
{
    public class Response
    {
        public string trackingNumber { get; set; }
        public int amount { get; set; }
        public int status { get; set; }
        public List<Errors> errors { get; set; }

        public static Response Create(string trackingNumber, int status, List<Errors> err)
        {
            return new Response
            {
                trackingNumber = trackingNumber,
                status = status,
                errors = err
            };
        }

        public static Response Create(string trackingNumber, int status, int amount)
        {
            return new Response
            {
                amount = amount,
                status = status,
                trackingNumber = trackingNumber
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
        public int RsCode { get; set; }
        public object ResultData { get; set; }
        public long? RefNumber { get; set; }
        public string TransDate { get; set; }
        public string Message { get; set; }
        public long? SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Amount { get; set; }
        public string TrackingNumber { get; set; }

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
