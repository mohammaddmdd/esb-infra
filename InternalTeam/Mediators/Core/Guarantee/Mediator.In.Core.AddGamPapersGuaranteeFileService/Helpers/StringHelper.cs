namespace Mediator.In.Core.AddGamPapersGuaranteeFileService.Helpers
{
    internal static class StringHelper
    {
        internal static bool IsDigit(string input)
        {
            return input.All(char.IsDigit);
        }
    }
}
