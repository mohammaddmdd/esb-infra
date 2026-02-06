using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResultModels
{
    public class ResultSrcGuild
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }

        internal static ResultSrcGuild Create(ResponseSrcGuild data)
        {
            if (data == null)
                return null;

            return new ResultSrcGuild()
            {
                Id = data.Id,
                Name = data.Name,
                Code = data.Code,
                ImageInfo = ResultImageInfo.Create(data.ImageInfo),
                Selected = data.Selected
            };
        }
    }
}
