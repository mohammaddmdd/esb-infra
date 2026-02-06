using Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Helper
{
    internal class CommonHelper
    {
        public static bool IsInputValid(InputRequestModel inputRequestModel)
        {
            return
                !string.IsNullOrWhiteSpace(inputRequestModel.SourceAccountNumber) &&
                !string.IsNullOrWhiteSpace(inputRequestModel.TotalAmount) &&
                !string.IsNullOrWhiteSpace(inputRequestModel.TransactionDate) &&
                !string.IsNullOrWhiteSpace(inputRequestModel.GateIndex) &&
                !string.IsNullOrWhiteSpace(inputRequestModel.GateType) &&
                inputRequestModel.DestinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.DestinationAccountNumber)) &&
                inputRequestModel.DestinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.DestinationAccountType)) &&
                inputRequestModel.DestinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.TransactionAmount)) &&
                inputRequestModel.DestinationTransferInfoList.All(d => !string.IsNullOrWhiteSpace(d.GateSequence));
        }

        public static string SetErrorResponse(string errorMessage)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                     <S:Header>
                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALfABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAA</WorkContext>
                     </S:Header>
                     <S:Body>
                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <faultcode>ns0:Server</faultcode>
                           <faultstring>entities.GateException</faultstring>
                           <detail>
                              <ns0:GateException xmlns:ns0=""http://ws/"">
                                 <description>{errorMessage}</description>
                                 <errorCode>12012</errorCode>
                                 <errorMessage>{errorMessage}</errorMessage>
                                 <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                 <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                 <refId/>
                              </ns0:GateException>
                           </detail>
                        </ns0:Fault>
                     </S:Body>
                     </S:Envelope>";
        }
    }
}
