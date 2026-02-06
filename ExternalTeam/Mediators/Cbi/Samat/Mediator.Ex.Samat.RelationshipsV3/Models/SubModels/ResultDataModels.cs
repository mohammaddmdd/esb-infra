using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.RelationshipsV3.Models.SubModels
{
    public class ResultData
    {
        public List<LinkResult> Link { get; set; }

        public List<NodeResult> Node { get; set; }

        public static ResultData Set(ResponseResult response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Link = response.Links.AnyNotNull()
                ? response.Links.Select(LinkResult.Set).ToList()
                : new List<LinkResult> { },
                Node = response.Nodes.AnyNotNull()
                ? response.Nodes.Select(NodeResult.Set).ToList()
                : new List<NodeResult> { },
            };
        }
    }
}
