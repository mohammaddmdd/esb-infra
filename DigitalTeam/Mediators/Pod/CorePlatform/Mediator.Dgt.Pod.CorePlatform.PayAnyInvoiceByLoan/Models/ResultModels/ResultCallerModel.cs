using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultCaller : ResultBaseInfo
    {
        public static ResultCaller Create(ResponseCaller data)
        {
            if (data == null)
                return null;

            return new ResultCaller()
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
