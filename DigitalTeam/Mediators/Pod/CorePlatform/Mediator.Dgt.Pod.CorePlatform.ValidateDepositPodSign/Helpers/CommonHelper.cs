namespace Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Helpers
{
    public static class CommonHelper
    {
        public static bool IsValidCustomerNumber(List<string> customerNumbers)
        {
            if (customerNumbers.Count == 0) return false;

            return customerNumbers.Any(cm => !string.IsNullOrWhiteSpace(cm));
        }
    }
}
