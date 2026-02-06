using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResultModels
{
    public class ResultShareClient
    {
        public string ClientId { get; set; }

        public string Name { get; set; }

        public string Icon { get; set; }

        public static ResultShareClient Create(ResponseShareClient data)
        {
            if (data == null)
                return null;

            return new ResultShareClient
            {
                ClientId = data.ClientId,
                Name = data.Name,
                Icon = data.Icon
            };
        }
    }
}
