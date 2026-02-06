using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiryLightDocument.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(Message message, LightDocumentVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
    public class ResultDataModel
    {
        public List<InnerResultModel> Result { get; set; }

        public static ResultDataModel Create(LightDocumentVO lightDocument)
        {

            if (lightDocument == null
                || lightDocument?.LightDocumentRequestResponseVOs == null
                || lightDocument?.LightDocumentRequestResponseVOs?.LightDocumentRequestResponseVO == null)
                return null;

            return new ResultDataModel
            {
                Result = InnerResultModel.Create(lightDocument)
            };
        }
    }

    public class InnerResultModel
    {
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionId { get; set; }

        public static List<InnerResultModel> Create(LightDocumentVO lightDocument)
        {
            return lightDocument.LightDocumentRequestResponseVOs.LightDocumentRequestResponseVO.Select(s => new InnerResultModel
            {
                TransactionId = s.TransactionId,
                DocumentNumber = s.DocumentNumber,
                TransactionCode = s.TransactionCode,

            }).ToList();
        }

    }

}
