namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Helpers
{
    public static class CommonHelper
    {
        public static bool IsAccountNumber(string iban)
        {
            if (string.IsNullOrWhiteSpace(iban)) return false;

            return iban.Contains("IRR", StringComparison.OrdinalIgnoreCase);
        }
    }
}
