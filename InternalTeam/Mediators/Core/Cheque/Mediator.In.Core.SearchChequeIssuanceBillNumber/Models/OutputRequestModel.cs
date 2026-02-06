namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""api-search-deposit-bill-number-for-request-cheque-issuance"" subsystem=""cheque"" pattern=""api-search-deposit-bill-number-for-request-cheque-issuance.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""certified"" value=""{inputRequest.Certified}""/>
                                        <parameter type=""constant"" key=""chequeNumber"" value=""{inputRequest.ChequeNumber}""/>
                                        <parameter type=""constant"" key=""wePodRequestedBankCode"" value=""{inputRequest.RequestedBankCode}""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}