using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResultModels
{
    public class ResultBlockInfoMetadataServer
    {
        public string Content { get; set; }


        public static ResultBlockInfoMetadataServer Create(ResponseBlockInfoMetadataServer data)
        {
            if (data == null)
                return null;

            return new ResultBlockInfoMetadataServer()
            {
                Content = data.Content
            };
        }

    }
}
