using Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using EsbResultData = Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels.ResultData;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models
{
    public class Result
    {
        public EndPointResult EndPointResponse { get; set; }
        public long RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public EsbResultData ResultData { get; set; }

        //public static Result Create(Response response, EndPointResult endPointResult)
        //{
        //    if (response is null)
        //        return null;

        //    return new Result
        //    {
        //        EndPointResponse = endPointResult,
        //        RsCode = response.RsCode,
        //        IsSuccess = response.IsSuccess,
        //        Message = response.Message,
        //        ResultData = EsbResultData.Create(response)
        //    };
        //}

        public static Result Create(Response response, EndPointResult endPointResult, long rsCode)
        {
            if (response is null) return null;
            return new Result
            {

                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = rsCode,
                ResultData = response.IsSuccess ? response?.ResultData?.Cheques is null ? new EsbResultData()  : EsbResultData.Create(response) : null,
                EndPointResponse = endPointResult
            };
        }
        public static Result CreateSuccess(EndPointResult endPointResult, Message message, EsbResultData resultData)
        {
            return new Result
            {

                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = resultData,
                EndPointResponse = endPointResult
            };
        }
    }
}
