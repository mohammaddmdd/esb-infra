using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ResultData
    {
        public long ClientRowID { get; set; }

        public string PostCode { get; set; }

        [JsonProperty("Succ")]
        public bool IsSuccess { get; set; }

        public SubResult Result { get; set; }

        public List<ErrorModel> Errors { get; set; } 

        public static ResultData Set(ResponseData responseData)
        {
            if (responseData == null) return null;

            return new ResultData
            {
                ClientRowID = responseData.ClientRowID,
                PostCode = responseData.Postcode,
                IsSuccess = responseData.IsSuccess,
                Result = SubResult.Set(responseData.Result),
                Errors = responseData.Errors.AnyNotNull() ? responseData.Errors.Select(ErrorModel.Create).ToList() : null
            };
        }

    }
}
