using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class ResultData
    {
        public string Data { get; set; }
        public string Filename { get; set; }
        public long Index { get; set; }

        public static ResultData Create(DownloadResult model)
        {
            if (model == null) return null;

            return new ResultData
            {
                Data = model.Data,
                Filename = model.FileName,
                Index = model.Index.ToSafeLong()
            };

        }
    }
}
