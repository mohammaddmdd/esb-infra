
namespace Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
              basedir=""/resources/service_patterns/v1"">
        <usecase name=""search-chequeBook-request-by-deposit-number"" subsystem=""cheque""
                 pattern=""search-chequeBook-request-by-deposit-number.txt"">
            <request no=""1"">
                <parameter type=""constant"" key=""committedDepositNumber"" value=""{inputRequest.CommittedDepositNumber}""/>
                <parameter type=""constant"" key=""requestCode"" value=""{inputRequest.RequestCode}""/>
                <parameter type=""constant"" key=""chequeBookMediaTypeInteger"" value=""{inputRequest.ChequeBookMediaTypeInteger}""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
