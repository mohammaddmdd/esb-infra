namespace Mediator.In.Core.InquiryUsableElectronicCheque.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""get-list-of-usable-elec-cheques"">
                                    <parameter key=""deposit"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
