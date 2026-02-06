using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResultModels
{
    public class ResultInnerResultTest
    {
        public string Type { get; set; }

        public string QRCde { get; set; }

        public static ResultInnerResultTest Create(ResponseInnerResultTest data)
        {
            if (data == null)
                return null;

            return new ResultInnerResultTest()
            {
                Type = data.Type,
                QRCde = data.Base64
            };
        }
    }
}