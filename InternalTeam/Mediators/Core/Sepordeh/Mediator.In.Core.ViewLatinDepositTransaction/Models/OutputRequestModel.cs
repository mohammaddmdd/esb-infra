namespace Mediator.In.Core.ViewLatinDepositTransaction.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""view-latin-deposit-transactions"">
                                    <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                    <parameter key=""currencyIsoCode"" value=""{inputRequest.CurrencyIsoCode}"" type=""constant""/>
                                    <parameter key=""fromDate"" value=""{inputRequest.FromDate}"" type=""constant""/>
                                    <parameter key=""toDate"" value=""{inputRequest.ToDate}"" type=""constant""/>
                                    <parameter key=""fromTime"" value=""{inputRequest.FromTime}"" type=""constant""/>
                                    <parameter key=""toTime"" value=""{inputRequest.ToTime}"" type=""constant""/>
                                    <parameter key=""amountFrom"" value=""{inputRequest.AmountFrom}"" type=""constant""/>
                                    <parameter key=""amountTo"" value=""{inputRequest.AmountTo}"" type=""constant""/>
                                    <parameter key=""showDebtorTransactions"" value=""{inputRequest.ShowDebtorTransactions}"" type=""constant""/>
                                    <parameter key=""showCreditorTransactions"" value=""{inputRequest.ShowCreditorTransactions}"" type=""constant""/>
                                    <parameter key=""transactionCount"" value=""{inputRequest.TransactionCount}"" type=""constant""/>
                                </usecase>
                            </usecases>
                            </list>";
        }
    }
}
