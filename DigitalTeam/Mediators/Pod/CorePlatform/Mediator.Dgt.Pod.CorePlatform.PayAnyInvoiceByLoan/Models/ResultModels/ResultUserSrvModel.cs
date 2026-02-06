using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultUserSrv : ResultBaseInfo
    {
        public static ResultUserSrv Create(ResponseUserSrv data)
        {
            if (data == null)
                return null;

            return new ResultUserSrv()
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
