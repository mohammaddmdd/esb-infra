namespace Mediator.In.Core.SearchChequeIssuance.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""api-search-request-cheque-issuance"" subsystem=""cheque"" pattern=""api-search-request-cheque-issuance.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""wePodRequestedBranchCode"" value=""{inputRequest.RequestedBranchCode}""/>
                                        <parameter type=""constant"" key=""wePodIdentifier"" value=""{inputRequest.Identifier}""/>
                                        <parameter type=""constant"" key=""requestDateFrom"" value=""{inputRequest.DateFrom}""/>
                                        <parameter type=""constant"" key=""requestDateTo"" value=""{inputRequest.DateTo}""/>
                                        <parameter type=""constant"" key=""certified"" value=""{inputRequest.Certified}""/>
                                        <parameter type=""constant"" key=""requestStatus"" value=""{inputRequest.Status}""/>
                                        <parameter type=""constant"" key=""acquireBankCode"" value=""{inputRequest.AcquireBankCode}""/>
                                        <parameter type=""constant"" key=""acquireBranchCode"" value=""{inputRequest.AcquireBranchCode}""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
