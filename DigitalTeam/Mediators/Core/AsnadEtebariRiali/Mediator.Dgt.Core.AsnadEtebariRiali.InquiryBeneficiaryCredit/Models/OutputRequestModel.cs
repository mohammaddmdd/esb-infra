namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest,
            string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-active-ilc-credit-for-beneficiary-service"">
                                    <parameter key=""centralBankCode"" value=""{inputRequest.CentralBankCode}""/>
                                    <parameter key=""beneficiaryNationalCode"" value=""{inputRequest.BeneficiaryNationalCode}""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}