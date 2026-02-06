namespace Mediator.Dgt.Core.Guarantee.ChangeStakeholder.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                                <usecase name=""change-guarantee-file-gam-papers-stake-holder-service"">
                                        <parameter value=""{inputRequest.GuaranteeFileCode}"" key=""guaranteeFileCode""/>
                                        <parameter value=""{inputRequest.PractitionerTypeCode}"" key=""stakeholderPractitionerTypeCode""/>
                                        <parameter value=""{inputRequest.IsReal}"" key=""stakeholderIsReal""/>
                                        <parameter value=""{inputRequest.Name}"" key=""stakeholderName""/>
                                        <parameter value=""{inputRequest.LastName}"" key=""stakeholderLastName""/>
                                        <parameter value=""{inputRequest.NationalCode}"" key=""stakeholderNationalCode""/>
                                        <parameter value=""{inputRequest.CertificationNumber}"" key=""stakeholderCertificationNumber""/>
                                        <parameter value=""{inputRequest.Address}"" key=""stakeholderAddress""/>
                                        <parameter value=""{inputRequest.PostalCode}"" key=""stakeholderPostalCode""/>
                                        <parameter value=""{inputRequest.PhoneNumber}"" key=""stakeholderPhoneNumber""/>
                                        <parameter value=""{inputRequest.IsForeign}"" key=""stakeholderIsForeign""/>
                                        <parameter value=""{inputRequest.CustomerNumber}"" key=""stakeholderCustomerNumber""/>
                                        <parameter value=""{inputRequest.IsStateOwned}"" key=""stakeholderIsStateOwned""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}