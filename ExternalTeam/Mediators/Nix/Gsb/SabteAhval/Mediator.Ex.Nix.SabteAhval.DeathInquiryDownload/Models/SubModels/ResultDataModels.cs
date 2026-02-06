using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public interface IResultData {}

    public class SuccessResultData : IResultData
    {
        public string Data { get; set; }

        public string Filename { get; set; }

        public long? Index { get; set; }

        public string TraceId { get; set; }

        public static SuccessResultData Create(DownloadResult model, string traceId)
        {
            if (model == null && string.IsNullOrWhiteSpace(traceId)) 
                return null;

            return new SuccessResultData
            {
                Data = model?.Data,
                Filename = model?.FileName,
                Index = model?.Index.ToSafeLong(),
                TraceId = traceId
            };
        }
    }

    public class FailedResultData : IResultData
    {
        public string TraceId { get; set; }

        public static FailedResultData Create(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new FailedResultData
            {
                TraceId = traceId
            };
        }
    }
}
