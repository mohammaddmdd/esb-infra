using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Hamyari.RejectRequestLegalCustomer.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, ErrorResponseModel errorResponseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = CreateErrorList(errorResponseModel)
            }.ToJson();
        }

        private static List<ErrorItem> CreateErrorList(ErrorResponseModel errorResponseModel)
        {
            if (errorResponseModel == null || errorResponseModel.ModelStateErrors == null) return null;
            else
            {
                var errorList = new List<ErrorItem>();
                if (errorResponseModel.ModelStateErrors.RequestVersion!=null && errorResponseModel.ModelStateErrors.RequestVersion.AnyNotNull())
                    foreach (var item in errorResponseModel.ModelStateErrors.RequestVersion)
                    {
                        errorList.Add(new ErrorItem
                        {
                            Code = 1038,
                            Desc = item,
                            ParamPath = "RequestVersion",
                            ParamName = "RequestVersion"
                        });
                    }
                   

                if (errorResponseModel.ModelStateErrors.SerialNumber !=null && errorResponseModel.ModelStateErrors.SerialNumber.AnyNotNull())
                    foreach (var item in errorResponseModel.ModelStateErrors.SerialNumber)
                    {
                        errorList.Add(new ErrorItem
                        {
                            Code = 1038,
                            Desc = item,
                            ParamPath = "SerialNumber",
                            ParamName = "SerialNumber"
                        });
                    }
                   
                return errorList;
            }

        }
    }
}
