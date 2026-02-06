using System.Globalization;

namespace Mediator.In.CI.IntlAccMoneyXferReq.Start.Helpers
{
    public static class Helper
    {
        public static string ErrorMessage(string errorMessage)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var coreDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var coreTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                            <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAI1ABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwOTIwLjYyMwAdd2VibG9naWMuYXBwLkhvc3RzQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDQxNy41MjIAJndlYmxvZ2ljLmFwcC5BY2NvdW50TWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjkuOTgzACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgxMDAyLjMyOQAid2VibG9naWMuYXBwLkxvZ1NlcnZpY2VBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQACzEzOTcxMDAyLjc3ACd3ZWJsb2dpYy5hcHAuVHJhbnNmZXJNYW5hZ2VyQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIxMC40ODMAAA==</WorkContext>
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
                                       <exceptionDate>{coreDate}</exceptionDate>
                                       <exceptionTime>{coreTime}</exceptionTime>
                                       <refId/>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }
    }
}
