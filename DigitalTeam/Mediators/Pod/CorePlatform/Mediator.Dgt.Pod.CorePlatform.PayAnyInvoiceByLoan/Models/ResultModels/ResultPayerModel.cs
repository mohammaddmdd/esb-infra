using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultPayer : ResultBaseInfo
    {
        public static ResultPayer Create(ResponsePayer data)
        {
            if (data == null)
                return null;

            return new ResultPayer()
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
