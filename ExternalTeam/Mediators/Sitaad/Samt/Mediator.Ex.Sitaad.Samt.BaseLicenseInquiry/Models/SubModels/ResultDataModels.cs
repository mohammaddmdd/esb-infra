using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class ResultData
    {
        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public long? DataCount { get; set; }

        public List<ResultInnerData> Data { get; set; }

        public static ResultData Set(Data data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                ErrorCode = data.ErrorCode,
                Message = data.Message,
                DataCount = data.DataCount,
                Data = data.InnerData.AnyNotNull() ? data.InnerData.Select(ResultInnerData.Create).ToList() : null
            };
        }
    }
}
