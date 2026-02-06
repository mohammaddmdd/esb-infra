namespace Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest,
        string userName, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""exchange-currencies"">
                                    <parameter key=""fromAmount"" value=""{inputRequest.FromAmount}"" type=""constant""/>
                                    <parameter key=""fromSwiftCode"" value=""{inputRequest.FromSwiftCode}"" type=""constant""/>
                                    <parameter key=""toSwiftCode"" value=""{inputRequest.ToSwiftCode}"" type=""constant""/>
                                    <parameter key=""fromExchangeRate"" value=""{inputRequest.FromExchangeRate}"" type=""constant""/>
                                    <parameter key=""toExchangeRate"" value=""{inputRequest.ToExchangeRate}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}