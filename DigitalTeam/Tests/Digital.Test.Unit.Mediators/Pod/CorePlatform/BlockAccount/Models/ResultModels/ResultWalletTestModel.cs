using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels
{
    public class ResultWalletTest
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public static ResultWalletTest Create(ResponseWalletTest data)
        {
            if (data == null)
                return null;

            return new ResultWalletTest()
            {
                Code = data.Code,
                Name = data.Name,
            };
        }
    }
}