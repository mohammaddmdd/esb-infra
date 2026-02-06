using Newtonsoft.Json;

namespace Mediator.In.Core.BlockAmountForBourse.Result.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BlockOrUnBlockLetterId { get; set; }

        public string TransactionDate { get; set; }


        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                BlockOrUnBlockLetterId = responseModel.BlockOrUnBlockLetterId,
                TransactionDate = responseModel.TransactionDate
            };
        }
    }
}
