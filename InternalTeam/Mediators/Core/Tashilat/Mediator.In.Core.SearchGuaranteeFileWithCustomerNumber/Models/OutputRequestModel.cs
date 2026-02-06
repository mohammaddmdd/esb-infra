namespace Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch, string serviceName)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""{serviceName}"">
                                    <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
