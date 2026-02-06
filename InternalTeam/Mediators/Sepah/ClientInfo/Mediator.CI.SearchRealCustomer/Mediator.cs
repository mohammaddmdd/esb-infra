using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;

namespace Mediator.CI.SearchRealCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
            var customerId = xmlElement.GetXmlPropValue("nationalCode");

            var mediatorOptions = dispatcherMessage.ApiOptions;
            var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            dispatcherMessage.X_Www_Form_Urlencoded_Content =
            $@"<list>
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                    <usecase pattern=""get-customer-number-by-national-code.txt"" subsystem=""customer"" name=""get-customer-number-by-national-code"">
                        <request no=""1"">
                            <parameter key=""nationalCode"" value=""{customerId.PadLeft(10, '0')}"" type=""constant""/>
                        </request>
                    </usecase>
                </usecases>
            </list>";
            dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var customerResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
            if (customerResult.rsCode == "CU_01")
            {
                dispatcherMessage.SetExtraValue("Mediator.CI.SearchCustomerByNumber".ToUpperInvariant(), $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ws=""http://ws/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <ws:searchCustomerWithCustomerId>
                             <customerId>{customerResult.otherValues.GetValue("customerNumber")}</customerId>
                          </ws:searchCustomerWithCustomerId>
                       </soapenv:Body>
                    </soapenv:Envelope>");
            }
            else
            {
                dispatcherMessage.EndPointResponse = GenerateErrorMessage(customerResult.errorMessage);
                dispatcherMessage.FlowState = false;
            }
            dispatcherMessage.ContentType = "text/xml";
        }

        private string GenerateErrorMessage(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                    <S:Header>
                    <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHNABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAid2VibG9naWMuYXBwLkNJRk1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNTAxLjQyMwAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MTAwMi4zMjkAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3AAA=</WorkContext>
                    </S:Header>
                       <S:Body>
                          <ns0:searchRealCustomerResponse xmlns:ns0=""http://ws/"">
                             <return>
                                <errorMessageList>
                                   <description>{errorMessage}</description>
                                   <errorCode>INVALID_PARAMETER_NATIONAL_CODE</errorCode>
                                </errorMessageList>
                             </return>
                          </ns0:searchRealCustomerResponse>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}
