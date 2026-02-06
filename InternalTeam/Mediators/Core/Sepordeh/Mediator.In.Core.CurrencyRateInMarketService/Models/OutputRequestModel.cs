namespace Mediator.In.Core.CurrencyRateInMarketService.Models
{
    public class OutputRequestModel
    {
        public static string Create( string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name= ""currency-rate-in-market-service""/>
    </usecases>
</list>";
        }
    }
}
