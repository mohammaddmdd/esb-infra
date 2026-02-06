namespace Mediator.In.Core.InquiaryFinalTrxStatus.Request.Shared
{
    public class Consts
    {
        public const string ContentType = "application/json";
        public const string LastStepMediator = "Mediator.In.Core.InquiaryFinalTrxStatus.End";
        public const string SatnaStep = "Mediator.In.Core.SearchSatnaDetails";
        public const string PayaStep = "Mediator.In.Core.SearchPayaDetails";
        public const string IssueDocumentStep = "Mediator.Core.GetTransactionCodeFromTransactionId";
        public const string CompleteSettlementStep = "Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement";
        public const string TransactionInformation = "RESPONSE-MEDIATOR.IN.CORE.GETTRANSACTIONINFORMATION";
        public const string ValidClient = "ValidClientForTransactionInquiry";
        public const string InquiryTransactionStep = "Mediator.In.Core.InquiryTransaction";

    }
}
