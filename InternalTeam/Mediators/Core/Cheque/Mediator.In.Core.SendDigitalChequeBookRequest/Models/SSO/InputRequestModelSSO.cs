
namespace Mediator.In.Core.SendDigitalChequeBookRequest.Models.SSO
{
    public interface IRequestBody { }

    public class InputRequestModelSSO : IRequestBody
    {
        public string RequestId { get; set; }
        public string TrackingCode { get; set; }
    }
}
