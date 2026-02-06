using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResponseModels;
namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResultModels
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
                Code = data.Code,
                Name = data.Name,
            };
        }
    }
}
