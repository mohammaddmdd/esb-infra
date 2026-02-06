namespace Mediator.In.core.InquiryOfInnerBankCashingForElectronicCheque.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""inquiry-chakad-inner-bank-cashing-request"">
                                <parameter key=""sayadSerialNumber"" value=""{inputRequest.SayadId}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
