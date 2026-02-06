namespace Mediator.In.Fraud.General.Helpers
{
    public static class StringHelper
    {
        public static bool IsDigit(string input)
        {
            return input.All(char.IsDigit);
        }
    }
}
