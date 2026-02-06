
namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineBasicMediator
    {
        string SpecialError { get; set; }
        string GeneralError { get; set; }
        int? ErrorStatusCode { get; set; }
    }
}
