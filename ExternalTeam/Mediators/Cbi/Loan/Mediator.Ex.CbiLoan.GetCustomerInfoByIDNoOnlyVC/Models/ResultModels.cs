// ResultModels.cs
using Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models.SubModels.ResultData;


namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models
{
    public interface IResponseBody { }
    public class Result: IResponseBody
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public EsbResultData ResultData { get; set; }

        internal static Result Create(Message message, List<CustomerInfoVC> customerInfo)
        {
            if (message == null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult || message.RsCode == (int)RsCodeType.RecordNotFoundGeneral,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = EsbResultData.Create(customerInfo)
            };
        }
    }
}