

using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Nix.TosanSabteAhval.Download.Models.SubModels
{
    public class ResultData
    {
        public string Data { get; set; }

        public string FileName { get; set; }

        public int Index { get; set; }

        public static ResultData Create(result result)
        {
            return new ResultData
            {
                Data = result.data,
                FileName = result.filename,
                Index = result.index.ToSafeInt(),
            };
        }
    }
}
