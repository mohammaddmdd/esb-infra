namespace Mediator.Ex.Samat.SendZemanatNew.Extensions
{
    public static class Extension
    {
        public static string ToNull(this string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
    }
}
