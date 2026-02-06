using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Globalization;

namespace Mediator.In.CIF.TransferSepahAccount.Start.Helpers
{
    public static class Helper
    {
        public static string GetBadResponseString(GeneralVO item)
        {
            var datetime = DateTime.Now;
            var pc = new PersianCalendar();
            var exceptionDate = $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
            var exceptionTime = $"{pc.GetHour(datetime).ToString().PadLeft(2, '0')}{pc.GetMinute(datetime).ToString().PadLeft(2, '0')}{pc.GetSecond(datetime).ToString().PadLeft(2, '0')}";
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAImACF3ZWJsb2dpYy5hcHAuU3RhdGVtZW50QXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk3MDQyNy4xNTcAGndlYmxvZ2ljLmFwcC5BU0FwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MjUuNjIwACZ3ZWJsb2dpYy5hcHAuQWNjb3VudE1hbmFnZXJBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODI5Ljk4MwAbd2VibG9naWMuYXBwLkNJRkFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5ODA4MTMuNTg5ACJ3ZWJsb2dpYy5hcHAuTG9nU2VydmljZUFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAALMTM5NzEwMDIuNzYAI3dlYmxvZ2ljLmFwcC5NZXJjaGFudFdlYlNlcnZpY2VfZWFyAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAOVjEzOTcxMDA1LjEwMDAAAA==</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>general.exceptions.GlobalException</faultstring>
                                 <detail>
                                    <ns0:GlobalException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{item?.errorMessage}</description>
                                       <errorCode>{item?.rsCode}</errorCode>
                                       <exceptionDate>{exceptionDate}</exceptionDate>
                                       <exceptionTime>{exceptionTime}</exceptionTime>
                                       <exceptionType/>
                                       <refId/>
                                    </ns0:GlobalException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }

        public static void InputValidation(DispatcherMessage dispatcherMessage, string confirmPassword, string sourceAccType, string sourceAccNum, string destAccType, string destAccNum, string actDate, string actTime, long amount)
        {
            if (string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(sourceAccType) || string.IsNullOrEmpty(sourceAccNum) ||
                                string.IsNullOrEmpty(destAccType) || string.IsNullOrEmpty(destAccNum) || string.IsNullOrEmpty(actDate) ||
                                string.IsNullOrEmpty(actTime) || amount == 0)
                throw new MediatorException("Invalid Input", 1038);

            var sourceAccTypeCode = (int)(AccountTypeEnum)Enum.Parse(typeof(AccountTypeEnum), sourceAccType);
            var destAccTypeCode = (int)(AccountTypeEnum)Enum.Parse(typeof(AccountTypeEnum), destAccType);

            if (sourceAccType != "OTHER" && sourceAccTypeCode == 0)
                throw new MediatorException("Invalid AccountType", 1038);

            if (destAccType != "OTHER" && destAccTypeCode == 0)
                throw new MediatorException("Invalid AccountType", 1038);

            var validAccountResult = dispatcherMessage.GetExtraValue<string>("IsValidAccountNumber").ToSafeBool();
            if (!validAccountResult)
                throw new MediatorException("Invalid AccountNumber", 1038);

            var validAuthenticateResult = dispatcherMessage.GetExtraValue<string>("IsValidAuthenticate").ToSafeBool();
            if (!validAuthenticateResult)
                throw new MediatorException("Invalid Authenticate", 1038);
        }
    }
}
