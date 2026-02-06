using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.IO;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.BrGateWS.TransMgrWS.Reverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                //var isValid = await cacheService.ValidateTransactionId(dispatcherMessage.ClientId + ":" + xmlElement.GetXmlPropValue("rrn"), 3);

                if (string.IsNullOrWhiteSpace(xmlElement.GetXmlPropValue("rrn")))
                    throw new Exception("کد مرجع تراکنش صحیح نمی باشد");

                var requestJson = new
                {
                    TransactionId = xmlElement.GetXmlPropValue("rrn")
                }.ToJson();

                dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestJson);
                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.EndPointModel.EndPointUri.Trim('/') + "/Api/v1/PaymentServices/ReverseTransaction";
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("Mediator.BrGateWS.TransMgrWS.Reverse failed.", ex);
                dispatcherMessage.EndPointResponse = dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseItem = dispatcherMessage.EndPointResponse.JsonDeserialize<EndPointResponseType>();

                if (!responseItem.IsSuccess)
                    throw new Exception(responseItem.Message);

                dispatcherMessage.EndPointResponse =
                    @"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <S:Header>
                                 <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAGFABp3ZWJsb2dpYy5hcHAuUEdBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQAFXNoLjdfdjIuMTEuNV85ODA4MDhfMQAsd2VibG9naWMuYXBwLldlYlNlcnZpY2VCcmFuY2hHYXRlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDgyMC4zMTQAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk1MDcyNS42MwAnd2VibG9naWMuYXBwLlRyYW5zZmVyTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MjUuMjc3AAA=</WorkContext>
                             </S:Header>
                             <S:Body>
                                 <ns0:reverseTransferFromSepahCardToShetabCardResponse xmlns:ns0=""http://ws/"">
                                     <return>
                                         <errorCode>SUCCESSFUL</errorCode>
                                     </return>
                                 </ns0:reverseTransferFromSepahCardToShetabCardResponse>
                             </S:Body>
                      </S:Envelope>";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("Mediator.BrGateWS.TransMgrWS.Reverse failed.", ex);
                dispatcherMessage.EndPointResponse = GetBadResponseString(ex.Message);
            }
            dispatcherMessage.ContentType = "text/xml; charset=utf-8";
        }

        private static string GetBadResponseString(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHWABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAad2VibG9naWMuYXBwLlBHQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0ABVzaC43X3YyLjExLjVfOTgwODA4XzEAI3dlYmxvZ2ljLmFwcC5DYXJkTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTguMzA2ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODA4LjMxMAAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTUwNzI1LjYzAAA=</WorkContext>
                       </S:Header>
                       <S:Body>
            <ns0:reverseTransferFromSepahCardToShetabCardResponse xmlns:ns0=""http://ws/"">
                <return>
                  <description>{message}</description>
                  <errorCode>INVALID_PARAMETER_RRN_CODE</errorCode>
                </return>
            </ns0:reverseTransferFromSepahCardToShetabCardResponse>
           </S:Body>";
        }
    }
}
