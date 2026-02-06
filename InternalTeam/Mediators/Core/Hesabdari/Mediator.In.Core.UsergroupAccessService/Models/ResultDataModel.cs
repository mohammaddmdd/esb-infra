using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.UsergroupAccessService.Models
{
    public class ResultDataModel
    {
        public bool HasAccess { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                HasAccess = responseModel.HasAccess.ToSafeBool()
            };
        }
    }
}
