using Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models.ResultModels
{
    internal class ResultInnerResult
    {
        public string Type { get; set; }

        public string QRCde { get; set; }

        public static ResultInnerResult Create(ResponseInnerResult data)
        {
            if (data == null)
                return null;

            return new ResultInnerResult()
            {
                Type = data.Type,
                QRCde = data.Base64
            };
        }
    }
}