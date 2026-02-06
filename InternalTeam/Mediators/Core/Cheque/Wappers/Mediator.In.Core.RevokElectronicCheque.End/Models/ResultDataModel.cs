using Newtonsoft.Json;

namespace Mediator.In.Core.RevokElectronicCheque.End.Models
{
    public class ResultDataModel
    {
        public string RequestId { get; set; }

        public static ResultDataModel Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                RequestId = response.RequestId
            };
        }
    }
}
