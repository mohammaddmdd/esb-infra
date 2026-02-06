using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ReleaseAssurance.Models
{
    public class ResultDataModel
    {
        public bool IsReleased { get; set; }
        public bool IsEscrowed { get; set; }
        public bool NeedEscrow { get; set; }
        public string Message { get; set; }

        public static ResultDataModel Create(ReleaseAssuranceServiceVO releaseAssuranceService)
        {
            if (releaseAssuranceService == null)
            {
                return null;
            }

            return new ResultDataModel()
            {
                IsReleased = releaseAssuranceService.IsReleased.ToSafeBool(),
                IsEscrowed = releaseAssuranceService.IsEscrowed.ToSafeBool(),
                NeedEscrow = releaseAssuranceService.NeedEscrow.ToSafeBool(),
                Message = releaseAssuranceService.Message,
            };
        }
    }
}