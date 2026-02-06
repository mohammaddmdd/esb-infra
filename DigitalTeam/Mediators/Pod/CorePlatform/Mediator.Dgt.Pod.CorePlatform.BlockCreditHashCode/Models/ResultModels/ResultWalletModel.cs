using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultWallet
    {

        public string Code { get; set; }

        public string Name { get; set; }

        public static ResultWallet Create(ResponseWallet data)
        {
            if (data == null)
                return null;

            return new ResultWallet()
            {

                Name = data.Name,
                Code = data.Code

            };
        }
    }
}
