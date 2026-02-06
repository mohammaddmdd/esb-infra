namespace Mediator.In.SSO.SearchDigitalSignature.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string RequestId { get; set; }
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string ClientId { get; set; }
        public string SignState { get; set; }
        public string Provider { get; set; }
        public int? Take { get; set; }
        public int? Skip { get; set; }
    }
}