using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchChequeV2.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                              <usecase name=""search-cheque-v2"" subsystem=""cheque"" pattern=""search-cheque-v2.txt"">
                                <request no=""1"">
                                    <parameter type=""constant"" key=""committedDepositNumber"" value=""{inputRequestModel.CommittedDepositNumber}""/>
                                    <parameter type=""constant"" key=""acquireDepositNumber"" value=""{inputRequestModel.AcquireDepositNumber}""/>
                                    <parameter type=""constant"" key=""sayadRequestCode"" value=""{inputRequestModel.SayadRequestCode}""/>
                                    <parameter type=""constant"" key=""sayadSerialNumber"" value=""{inputRequestModel.SayadSerialNumber}""/>
                                    <parameter type=""constant"" key=""chequeNumber"" value=""{inputRequestModel.ChequeNumber}""/>
                                    <parameter type=""constant"" key=""chequeMediaTypeCode"" value=""{inputRequestModel.ChequeMediaTypeCode}""/>
                                    <parameter type=""constant"" key=""chequeStateCode"" value=""{inputRequestModel.ChequeStateCode}""/>
                                    <parameter type=""constant"" key=""pageNumber"" value=""{inputRequestModel.PageNumber}""/>
                                    <parameter type=""constant"" key=""maxResult"" value=""{inputRequestModel.MaxResult}""/>
                                    <parameter type=""constant"" key=""isBlocked"" value=""{inputRequestModel.IsBlocked?.ToLower()}""/>
                                    <parameter type=""constant"" key=""isResolvedNegativeEffect"" value=""{inputRequestModel.IsResolvedNegativeEffect?.ToLower()}""/>
                                </request>
                        </usecase>
                    </usecases>
                </list>";
        }
    }
}
