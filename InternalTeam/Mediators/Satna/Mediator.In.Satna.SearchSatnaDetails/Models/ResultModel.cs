using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Satna.SearchSatnaDetails.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public int? Count { get; set; }
        public List<ResponseDetails> ResultData { get; set; }

        public static string Create(ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                Count = 1,
                ResultData = ResponseDetails.Create(responseModel),
            }.ToJson();
        }
    }
}
