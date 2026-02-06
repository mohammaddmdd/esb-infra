using Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.End.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.CIF.TransferInternalSepahAccountsWithDubbing.End.Helpers
{
    public class CommonHelper
    {
        public static async Task<string> CreateResult(IRequestManager requestManager, string jsonDataFromAnotherMediator)
        {
            ResponseModel model = jsonDataFromAnotherMediator.JsonDeserialize<ResponseModel>();

            var coreDate = model.ResponseDateTime.Substring(0, model.ResponseDateTime.IndexOf('-')).Replace("/", "");
            var coreTime = model.ResponseDateTime.Substring(model.ResponseDateTime.LastIndexOf('-') + 1, 8).Replace(":", "").Replace(".", "");
            var refNumber = await requestManager.GetRefNumber();

            var currentAmount = model?.ActualAmount.ToString();
            var currentWithdrawableAmount = model?.AvailableAmount.ToString();
            var coreDateTime = model?.ResponseDateTime?.Split('-');
            if (coreDateTime?.Length >= 2)
            {
                coreDate = coreDateTime[0].Replace("/", "").Substring(0, 8);
                coreTime = coreDateTime[1].Replace(":", "").Replace(".", "").Substring(0, 8);
            }

            var sepahResult = $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAJ3ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAGndlYmxvZ2ljLmFwcC5HTEFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEyMTguODcAG3dlYmxvZ2ljLmFwcC5DSUZBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODEzLjU4OQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTgxMDE4LjMwMDAAAA==</WorkContext>
                                   </S:Header>
                                   <S:Body>
                                      <ns0:transferInternalSepahAccountsWithDubbingResponse xmlns:ns0=""http://ws.sepah.com/"">
                                          <return>
                                            <actualAmount>{currentAmount}</actualAmount>
                                            <availableAmount>{currentWithdrawableAmount}</availableAmount>
                                            <coreDate>{coreDate}</coreDate>
                                            <coreTime>{coreTime}</coreTime>
                                            <traceNumber>{refNumber}</traceNumber>
                                          </return> 
                                      </ns0:transferInternalSepahAccountsWithDubbingResponse>
                                   </S:Body>
                                </S:Envelope>";
            return sepahResult;
        }

        public static string GetBadResponseString(string errorMessage, string rsCode)
        {

            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                       <S:Header>
                          <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                       </S:Header>
                       <S:Body>
                          <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                             <faultcode>ns0:Server</faultcode>
                             <faultstring>com.sepah.entities.model.GateException</faultstring>
                             <detail>
                                <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                   <description>{errorMessage}</description>
                                   <errorCode>{rsCode}</errorCode>
                                </ns0:GateException>
                             </detail>
                          </ns0:Fault>
                       </S:Body>
                    </S:Envelope>";
        }
    }
}