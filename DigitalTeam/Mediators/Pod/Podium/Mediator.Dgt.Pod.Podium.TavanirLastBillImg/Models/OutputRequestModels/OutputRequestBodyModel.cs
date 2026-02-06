using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirLastBillImage.Models.OutputRequestModels
{
    public class OutputRequestBody
    {
        [JsonProperty("BILL_IDENTIFIER")]
        public string BillIdentifier  { get; set; }

        public string MobileNo { get; set; }

        public static OutputRequestBody Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequestBody()
            {
                BillIdentifier = inputRequest.BillIdentifier,
                MobileNo = inputRequest.MobileNumber
               
            };
        }

    }
}
