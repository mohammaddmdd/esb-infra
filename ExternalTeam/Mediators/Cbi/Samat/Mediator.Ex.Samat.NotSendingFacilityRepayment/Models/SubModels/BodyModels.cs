
namespace Mediator.Ex.Samat.NotSendingFacilityRepayment.Models.SubModels
{
    public class Body
    {
        public int RequestType { get; set; }
        public string TraceNumber { get; set; }
        public static Body Create(InputRequest inputRequest, int requestType)
        {
            if (inputRequest is null)
                return null;

            return new Body
            {
                TraceNumber = inputRequest.TraceNumber,
                RequestType = inputRequest.RequestType is null ? requestType : inputRequest.RequestType.Value
            };
        }
    }
}
