using ResultData = Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models.SubModels.ResultData;
using TourismResultData = Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models.SubModels.TourismResultData;

namespace Mediator.Proxy.SabteAhval.InquiryPersonByNidBirthDate.Models
{
    public class BaseResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public object Exceptions { get; set; }
        public static BaseResult Create(Response response)
        {
            if (response == null) return null;

            return new BaseResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                Exceptions = string.Empty
            };
        }

    }

    public class Result : BaseResult
    {
        public ResultData ResultData { get; set; }

        public static Result Create(Response response)
        {
            if (response == null) return null;

            return new Result
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = ResultData.Create(response.ResultData),
                Exceptions = response.ResultData.Exceptions == null ? string.Empty : response.ResultData.Exceptions

            };
        }
    }

    public class TourismResult : BaseResult
    {
        public TourismResultData ResultData { get; set; }

        public static TourismResult Create(Response response)
        {
            if (response == null) return null;

            return new TourismResult
            {
                RsCode = response.RsCode,
                Message = response.Message,
                IsSuccess = response.IsSuccess,
                ResultData = TourismResultData.Create(response.ResultData),
                Exceptions = response.ResultData.Exceptions == null ? string.Empty : response.ResultData.Exceptions
            };
        }
    }
}
