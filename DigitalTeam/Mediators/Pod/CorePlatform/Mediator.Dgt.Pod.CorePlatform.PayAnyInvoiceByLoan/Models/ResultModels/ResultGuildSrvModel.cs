using Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayAnyInvoiceByLoan.Models.ResultModels
{
    public class ResultGuildSrv : ResultBaseInfo
    {
        public static ResultGuildSrv Create(ResponseGuildSrv data)
        {
            if (data == null)
                return null;

            return new ResultGuildSrv()
            {
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
