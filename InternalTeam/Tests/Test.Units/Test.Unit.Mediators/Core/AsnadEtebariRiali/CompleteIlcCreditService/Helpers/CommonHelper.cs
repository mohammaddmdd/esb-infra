using System.Text;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNull(StringBuilder stringBuilder, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                stringBuilder.Append($@"<parameter key=""{propertyName}"" value=""{data}""/>");
        }

        public static void AddOnNotNull(StringBuilder stringBuilder, string propertyName, long? data)
        {
            if (data != null)
                stringBuilder.Append($@"<parameter key=""{propertyName}"" value=""{data}""/>");
        }
    }
}