namespace Mediator.In.Core.CertifiedChequeIssuance.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            string xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""api-request-certified-cheque-issuance"" subsystem=""cheque"" pattern=""api-request-certified-cheque-issuance.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""amount"" value=""{inputRequest.Amount}""/>
                                        <parameter type=""constant"" key=""wePodRequestedBranchCode"" value=""{inputRequest.RequestedBranchCode}""/>
                                        <parameter type=""constant"" key=""wePodPayeeDepositNumber"" value=""{inputRequest.PayeeDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodPayeeDepositBillNumber"" value=""{inputRequest.PayeeDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""wePodIdentifier"" value=""{inputRequest.Identifier}""/>
                                        <parameter type=""constant"" key=""causeTypeCode"" value=""{inputRequest.CauseTypeCode}""/>
                                        <parameter type=""constant"" key=""darVajh"" value=""{inputRequest.DarVajh}""/>
                                        <parameter type=""constant"" key=""wePodAcquireDepositNumber"" value=""{inputRequest.AcquireDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodCommissionDepositNumber"" value=""{inputRequest.CommissionDepositNumber}""/>
                                        <parameter type=""constant"" key=""wePodCommissionDepositBillNumber"" value=""{inputRequest.CommissionDepositBillNumber}""/>
                                        <parameter type=""constant"" key=""acquireBankCode"" value=""{inputRequest.AcquireBankCode}""/>
                                        <parameter type=""constant"" key=""acquireBranchCode"" value=""{inputRequest.AcquireBranchCode}""/>
                                        <parameter type=""constant"" key=""wePodReturnPayeeDepositBillNumber"" value=""{inputRequest.ReturnPayeeDepositBillNumber}""/>
                                        ";


            xml += @"</request>
                                </usecase>
                            </usecases>
                        </list>";


            return xml;

        }
    }
}