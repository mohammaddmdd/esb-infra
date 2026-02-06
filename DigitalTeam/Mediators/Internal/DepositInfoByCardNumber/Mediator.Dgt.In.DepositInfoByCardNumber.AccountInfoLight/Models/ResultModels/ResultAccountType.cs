using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models.ResponseModels;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models.ResultModels
{
    public class ResultAccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
        public string Name { get; set; }

        public static ResultAccountType Create(ResponseAccountType response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultAccountType
            {
                Code = response.Code,
                Description = response.Description,
                TreeRoot = response.TreeRoot,
                Name = response.Name,
            };
        }
    }
}
