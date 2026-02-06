namespace Mediator.Shaparak.ReverseTransaction.End.Helpers
{
    public static class CommonHelper
    {
        public static void AddToShaparakMapping(Dictionary<int, List<(int rsCode, string parameter)>> shaparakMapping, int esbRsCode, int ipgRsCode, string parameter)
        {
            shaparakMapping.Add(esbRsCode, new List<(int, string)> { (ipgRsCode, parameter) });
        }
    }
}
