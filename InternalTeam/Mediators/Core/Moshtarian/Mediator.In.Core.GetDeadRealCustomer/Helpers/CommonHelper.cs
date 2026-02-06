namespace Mediator.In.Core.GetDeadRealCustomer.Helpers
{
    public class CommonHelper
    {
        public static void CheckPropHasValue(string input, ref int propCount)
        {
            if (!string.IsNullOrWhiteSpace(input))
                propCount++;
        }
    }
}
