namespace Mediator.Ex.Samat.GetEstelamVasighe.Extensions
{
    public static class Extension
    {
        public static string ToNull(this string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
    }
}
