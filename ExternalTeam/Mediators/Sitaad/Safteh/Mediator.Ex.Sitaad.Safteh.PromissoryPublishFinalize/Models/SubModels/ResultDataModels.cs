using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models.SubModels
{
    public class ResultData
    {
        public string PromissoryId { get; set; }
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null) return null;

            return new ResultData
            {
                PromissoryId = info.PromissoryId,
                MultiSignedPdf = info.MultiSignedPdf
            };
        }
    }
}