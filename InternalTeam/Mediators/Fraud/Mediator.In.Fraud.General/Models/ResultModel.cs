using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Mediator.In.Fraud.General.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public object ResultData { get; set; }

        internal ResultModel(Message message)
        {
            IsSuccess = message.RsCode == 1;
            Message = message.FaMessage;
            RsCode = message.RsCode;
        }

        internal static string Create(Message message)
        {
            var resultModel = new ResultModel(message);
            return resultModel.ToSafeJson();
        }

        internal static string CreateWithArrayResult(Message message, ResponseModel responseModel = null)
        {
            var resultModel = new ResultModel(message)
            {
                ResultData = ResultDataModel.Create(responseModel)
            };

            return resultModel.ToJsonWithSafeTime("yyyy-MM-ddTHH:mm:ss.fffffff");
        }

        internal static string CreateWithSingleResult(Message message, ResponseModel responseModel = null)
        {
            var resultModel = new ResultModel(message)
            {
                ResultData = responseModel.Result
            };

            return resultModel.ToJsonWithSafeTime("yyyy-MM-ddTHH:mm:ss.fffffff");
        }

        internal static async Task<string> CreateWithErrors(IRequestManager requestManager, ResponseModel responseModel)
        {
            var message = await requestManager.GetThirdPartyResultMessages("Fraud", responseModel.RsCode.ToString());

            if (responseModel.Errors == null)
            {
                return null;
            }

            List<ErrorItem> errorList = [];
            foreach (var error in responseModel.Errors)
            {
                var innerMessage = await requestManager.GetThirdPartyResultMessages("Fraud", $"{responseModel.RsCode}-{error.Code}");
                if (!string.IsNullOrWhiteSpace(error.Description))
                {
                    innerMessage.FaMessage = error.Description;
                }
                errorList.Add(new ErrorItem { Code = innerMessage.RsCode, ParamName = error.ParamName, Desc = error.Description });
            }

            var resultModel = new ResultModel(message)
            {
                ErrorList = errorList
            };

            return resultModel.ToSafeJson();
        }
    }
}
