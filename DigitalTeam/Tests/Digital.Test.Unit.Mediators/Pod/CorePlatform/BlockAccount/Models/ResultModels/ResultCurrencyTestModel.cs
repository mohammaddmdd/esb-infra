using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels
{
    public class ResultCurrencyTest
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultCurrencyTest Create(ResponseCurrencyTest data)
        {
            if (data == null)
                return null;

            return new ResultCurrencyTest()
            {
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}