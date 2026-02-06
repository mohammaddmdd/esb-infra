using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchChequeState.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            var ascension = inputRequestModel.Ascension.HasValue ? $@"<parameter type=""constant"" key=""ascension"" value=""{inputRequestModel.Ascension}""/>" : "";

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                                      basedir=""/resources/service_patterns"">
                                <usecase name=""api-search-cheque-deposit-by-sayad-serial-number"" subsystem=""cheque""
                                         pattern=""api-search-cheque-deposit-by-sayad-serial-number.txt"">
                                    <request no=""1"">
                                        <parameter type=""constant"" key=""sayadSerialNumber"" value=""{inputRequestModel.SayadId}""/>
                                        <parameter type=""constant"" key=""nationalCode"" value=""{inputRequestModel.NationalCode}""/>
                                        <parameter type=""constant"" key=""firstIndex"" value=""{inputRequestModel.FirstIndex}""/>
                                        <parameter type=""constant"" key=""requestCount"" value=""{inputRequestModel.RequestCount}""/>
                                        {ascension}
                                        <parameter type=""constant"" key=""bankCode"" value=""{inputRequestModel.BankCode}""/>
                                        <parameter type=""constant"" key=""chequeNumber"" value=""{inputRequestModel.ChequeNumber}""/>
                                        <parameter type=""constant"" key=""chequeDate"" value=""{inputRequestModel.ChequeDate}""/>
                                        <parameter type=""constant"" key=""chequeAmount"" value=""{inputRequestModel.ChequeAmount}""/>
                                        <parameter type=""constant"" key=""chequeState"" value=""{inputRequestModel.ChequeState}""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
