using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResultTest Result { get; set; }

        public static ResultDataTest Create(ResponseTest response, ResponseInnerResultTest responseInnerResult)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResultTest.Create(responseInnerResult)
            };
        }
    }
}