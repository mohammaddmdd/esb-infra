using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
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
