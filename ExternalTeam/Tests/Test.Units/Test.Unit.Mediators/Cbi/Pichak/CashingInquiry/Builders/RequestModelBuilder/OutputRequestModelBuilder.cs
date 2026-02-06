using Mediator.Pichak.CashingInquiry;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static RequestModel Create(RequestModel request)
        {
            return new RequestModel()
            {
                SayadId = request.SayadId,
                SerialNo = request.SerialNo,
                FromIban = request.FromIban,
                CashingAmount = request.CashingAmount,
                ChequeType = request.ChequeType,
                ChequeMedia = request.ChequeMedia,
                CashierBranchCode = request.CashierBranchCode,
                CashierBankCode = request.CashierBankCode,
                CashingDueDate = request.CashingDueDate,
                RequestDate = request.RequestDate,
                Holders = request.Holders
            };
        }
    }
}
