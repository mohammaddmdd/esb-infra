using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder
{
    public class ResultShareClientTest
    {
        public string ClientId { get; set; }

        public string Name { get; set; }

        public string Icon { get; set; }

        public static ResultShareClientTest Create(ResponseShareClient data)
        {
            return new ResultShareClientTest
            {
                ClientId = data.ClientId,
                Name = data.Name,
                Icon = data.Icon
            };
        }
    }
}