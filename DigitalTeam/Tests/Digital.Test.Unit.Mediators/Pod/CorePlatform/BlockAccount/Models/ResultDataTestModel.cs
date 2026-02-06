using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultInnerResultTest Result { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResultTest.Create(response.Result)
            };
        }
    }
}