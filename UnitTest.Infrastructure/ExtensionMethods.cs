namespace UnitTest.Infrastructure
{
    public static class ExtensionMethods
    {
        public static string ToSafeString(this object obj)
        {
            // returns the left-hand operand if the operand is not null; otherwise it returns string.Empty.
            return (obj ?? string.Empty).ToString();
        }
    }
}
