
namespace Digital.Test.Unit.Shared.Enums
{
    public static class ValidationAttributeType
    {
        public const string PDate = "PDateTime(yyyy/MM/dd)";

        public const string PDateTime = "PDateTime(yyyy/MM/dd HH:mm)";

        public const string PDateTimeWithSecond = "PDateTime(yyyy/MM/dd HH:mm:ss)";

        public const string PDateTimeWithMillisecond = "PDateTime(yyyy/MM/dd HH:mm:ss.fff)";

        public const string Date = "DateTime(yyyy/MM/dd)";

        public const string DateTime = "DateTime(yyyy/MM/dd HH:mm)";

        public const string DateTimeWithSecond = "DateTime(yyyy/MM/dd HH:mm:ss)";

        public const string DateTimeWithMillisecond = "DateTime(yyyy/MM/dd HH:mm:ss.fff)";

        public const string NumericString = "NumericString";

        public const string WhiteList = "WhiteList";

        public const string Length = "Length";

        public const string NonEmptyString = "NonEmptyString";

        public const string Range = "Range";

        public const string IsIBAN = "IsIBAN";

        public const string Regex = "Regex";

        public const string NonEmptyNumericString = "NonEmptyNumericString";
    }
}