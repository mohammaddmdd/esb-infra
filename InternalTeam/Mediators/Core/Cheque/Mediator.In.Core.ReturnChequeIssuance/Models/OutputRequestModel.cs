namespace Mediator.In.Core.ReturnChequeIssuance.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            string xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""api-request-return-cheque-issuance"" subsystem=""cheque"" pattern=""api-request-return-cheque-issuance.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""wePodIdentifier"" value=""{inputRequest.Identifier}""/>
                                        ";

         

            xml += @"</request>
                                </usecase>
                            </usecases>
                        </list>";


            return xml;
        }
    }
}

