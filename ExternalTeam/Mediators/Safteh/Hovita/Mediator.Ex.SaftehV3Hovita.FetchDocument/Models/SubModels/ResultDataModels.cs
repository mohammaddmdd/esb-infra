

namespace Mediator.Ex.SaftehV3Hovita.FetchDocument.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }
        public long? Count { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;
            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf,
                Count = info.Count,
            };
        }
    }
}
