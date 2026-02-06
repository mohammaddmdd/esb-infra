using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultBusiness : ResultBaseInfo
    {
        public static ResultBusiness Create(ResponseBusiness data)
        {
            if (data == null)
                return null;

            return new ResultBusiness()
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
