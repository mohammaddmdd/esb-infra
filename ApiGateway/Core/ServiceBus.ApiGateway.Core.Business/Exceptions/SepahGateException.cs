using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class SepahGateException : ClientException
    {

        public SepahGateException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode statusCode = HttpStatusCode.BadRequest, params object[] data) :
            base(new ExceptionMessage("SEPAH_GATEEXCEPTION_" + errorCode, logMessage, userMessage, userMessageName), statusCode, data)
        {
        }

        public static SepahGateException InputParametersGateException(string userMessage, string userMessageName, params object[] data)
        {
            var exceptionObject = new SepahGateException("100", "XML_PARSE_ERROR", userMessage, userMessageName, HttpStatusCode.BadRequest, data);
            exceptionObject.Data.Add("ErrorMessage",
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                          <S:Header>
                                                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk3MTAwNS4xMDAwAAA=</WorkContext>
                                                          </S:Header>
                                                          <S:Body>
                                                            <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                              <faultcode>ns0:Server</faultcode>
                                                              <faultstring>com.sepah.entities.model.GateException</faultstring>
                                                              <detail>
                                                                <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                                                  <description>پارامترهای ورودی نا معتبر می باشند...</description>
                                                                  <errorCode>XML_PARSE_ERROR</errorCode>
                                                                </ns0:GateException>
                                                              </detail>
                                                            </ns0:Fault>
                                                          </S:Body>
                                                        </S:Envelope>");
            return exceptionObject;
        }

        public static SepahGateException TimeOutGateException(string userMessage, string userMessageName, params object[] data)
        {
            var exceptionObject = new SepahGateException("408", "TIME_OUT_EXCEPTION", userMessage, userMessageName, HttpStatusCode.RequestTimeout, data);
            exceptionObject.HttpStatusCode = System.Net.HttpStatusCode.RequestTimeout;
            exceptionObject.Data.Add("ErrorMessage",
                           $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                          <S:Header>
                                                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk3MTAwNS4xMDAwAAA=</WorkContext>
                                                          </S:Header>
                                                          <S:Body>
                                                            <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                              <faultcode>ns0:Server</faultcode>
                                                              <faultstring>com.sepah.entities.model.GateException</faultstring>
                                                              <detail>
                                                                <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                                                  <description>مدت زمان پردازش پیام منقضی شده است</description>
                                                                  <errorCode>TIME_OUT_ERROR</errorCode>
                                                                </ns0:GateException>
                                                              </detail>
                                                            </ns0:Fault>
                                                          </S:Body>
                                                        </S:Envelope>");
            return exceptionObject;
        }
        public static SepahGateException SepahCIFClientNotFound(string userMessage, string userMessageName, params object[] data) =>
            new SepahGateException("101", "SEPAH_CLIENT_NOTFOUND", userMessage, userMessageName, HttpStatusCode.NotFound, data);

        public static SepahGateException SepahCIFClientWrongPassword(string userMessage, string userMessageName, params object[] data) =>
            new SepahGateException("102", "SEPAH_WRONG_PASSWORD", userMessage, userMessageName, HttpStatusCode.Unauthorized, data);

        public static SepahGateException NotLoggedinException(string userMessage, string userMessageName, params object[] data)
        {
            var exceptionObject = new SepahGateException("103", "NOT_LOGIN_ERROR", userMessage, userMessageName, HttpStatusCode.Unauthorized, data);
            exceptionObject.Data.Add("ErrorMessage",
                $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                      <S:Header>
                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk3MTAwNS4xMDAwAAA=</WorkContext>
                      </S:Header>
                      <S:Body>
                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                          <faultcode>ns0:Server</faultcode>
                          <faultstring>com.sepah.entities.model.GateException</faultstring>
                          <detail>
                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                              <description>لاگین به درگاه صورت نگرفته است</description>
                              <errorCode>NOT_LOGIN_ERROR</errorCode>
                            </ns0:GateException>
                          </detail>
                        </ns0:Fault>
                      </S:Body>
                    </S:Envelope>");
            return exceptionObject;
        }
    }
}
