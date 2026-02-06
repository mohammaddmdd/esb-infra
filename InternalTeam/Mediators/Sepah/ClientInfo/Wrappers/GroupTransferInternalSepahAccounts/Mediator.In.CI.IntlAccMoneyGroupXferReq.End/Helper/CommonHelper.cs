using Mediator.In.CI.IntlAccMoneyGroupXferReq.End.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Text;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.End.Helper
{
    internal class CommonHelper
    {
        internal static string SetErrorResponse(string errorMessage)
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

        internal static string GenerateTypedResponse(BillPaymentResult billPaymentResult, BaseResultModel baseResultModel, List<IssuDocOtherInfoModel> issuDocOtherInfo, InputRequestModel requestItems, string sequenceNumber)
        {
            if (baseResultModel.RsCode == 1)
            {
                var resultBuilder = new StringBuilder();
                var responseDate = billPaymentResult?.ResponseDateTime?.Replace("/", "")?.Substring(0, 8);
                var responseTime = billPaymentResult?.ResponseDateTime?.Substring(11)?.Replace(":", "")?.Replace(".", "");
                var detailItem = issuDocOtherInfo.Skip(1);


                resultBuilder.Append($@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                      <S:Header>
                                      <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAALfABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzABp3ZWJsb2dpYy5hcHAuR0xBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMjE4Ljg3ACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzcAJ3dlYmxvZ2ljLmFwcC5UcmFuc2Zlck1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwMjEwLjQ4MwAA</WorkContext>
                                      </S:Header>
                                      <S:Body>
                                      <ns0:groupTransferInternalSepahAccountsResponse xmlns:ns0=""http://ws/"">
                                      <return>
                                      <actualAmount>{requestItems.TotalAmount}</actualAmount>
                                      <availableAmount>{billPaymentResult.AvailableAmount}</availableAmount>
                                      <coreDate>{responseDate}</coreDate>
                                      <coreTime>{responseTime}</coreTime>
                                      <resultMap>");

                foreach (var item in detailItem)
                {
                    var requestItem = requestItems.DestinationTransferInfoList.Where(r => r.DestinationAccountNumber == item.DepositIBAN || r.DestinationAccountNumber == item.DepositNumber).FirstOrDefault();
                    resultBuilder.Append($@"
                                          <entry>
                                          <key>
                                          <destinationAccountNumber>{item.DepositIBAN}</destinationAccountNumber>
                                          <destinationAccountType>{requestItem?.DestinationAccountType}</destinationAccountType>
                                          <gateSequence>{requestItem?.GateSequence}</gateSequence>
                                          <optionalDescription>{requestItem?.OptionalDescription}</optionalDescription>
                                          <specialNumber>{requestItem?.SpecialNumber}</specialNumber>
                                          <transactionAmount>{requestItem?.TransactionAmount}</transactionAmount>
                                          </key>
                                          <value>{sequenceNumber}</value>
                                          </entry>");
                }

                resultBuilder.Append($@"
                                      </resultMap>
                                      </return>
                                      </ns0:groupTransferInternalSepahAccountsResponse>
                                      </S:Body>
                                      </S:Envelope>");

                return resultBuilder.ToString();
            }
            else
            {
                return SetErrorResponse(issuDocOtherInfo?.FirstOrDefault().ErrorMessage);
            }
        }
    }
}
