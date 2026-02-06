using Newtonsoft.Json;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.End.Models
{
    public class ResultDataModel
    {
        public string RequestId { get; set; }

        public static ResultDataModel Set(ResponseModelTest response)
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
