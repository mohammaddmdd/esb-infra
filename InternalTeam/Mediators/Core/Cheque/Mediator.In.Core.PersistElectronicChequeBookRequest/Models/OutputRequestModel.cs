namespace Mediator.In.Core.PersistElectronicChequeBookRequest.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""persist-electronic-cheque-book-request"">
            <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
            <parameter key=""pageCount"" value=""{inputRequest.PageCount}"" type=""constant""/>
            <parameter key=""chequeBookTypeCode"" value=""{inputRequest.ChequeBookTypeCode}"" type=""constant""/>
            <parameter key=""bankCode"" value=""{inputRequest.BankCode}"" type=""constant""/>
            <parameter key=""branchCode"" value=""{inputRequest.BranchCode}"" type=""constant""/>
            <parameter key=""currencySwiftCode"" value=""{inputRequest.CurrencySwiftCode}"" type=""constant""/>
            <parameter key=""mainCustomerPostalCode"" value=""{inputRequest.MainCustomerPostalCode}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
