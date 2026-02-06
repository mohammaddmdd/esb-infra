using Mediator.Ex.DaneshRefah.CreditInquiryAccount.Helpers;

namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, decimal uniqueNumber, string channelCode, string sessionKey)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(channelCode) || uniqueNumber == 0 )
                return null;

            string xml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:wsc=""http://wsc.cm.dpi.ir/"">
                           <soapenv:Header/>
                           <soapenv:Body>
                              <wsc:creditInquiryAccount>
                                 <creditInquiryAccountRequestMessage>
                                    <signonRequest>
                                       <transactionLocalDateTime>{CommonHelper.GetCurrentDateTimeWithTimeZone()}</transactionLocalDateTime>
                                       {(!string.IsNullOrWhiteSpace(sessionKey) ? $@"<sessionKey>{sessionKey}</sessionKey>" : $"<sessionKey/>")}
                                       <signonToken>
                                          <username>{username}</username>
                                          <credential>{password}</credential>
                                       </signonToken>
                                       <channelCode>{channelCode}</channelCode>
                                    </signonRequest>
                                    <creditInquiryAccountRequestService>
                                       <requestUUID>{uniqueNumber}</requestUUID>
                                       <refNumber>{inputRequest.RefNumber}</refNumber>
                                       <userIdBranch>{inputRequest.UserIdBranch}</userIdBranch>
                                       <branchId>{inputRequest.BranchId}</branchId>
                                       <accountOrIban>{inputRequest.AccountOrIban}</accountOrIban>
                                       <customerId>{inputRequest.CustomerId}</customerId>
                                       <amount>{inputRequest.Amount}</amount>
                                    </creditInquiryAccountRequestService>
                                 </creditInquiryAccountRequestMessage>
                              </wsc:creditInquiryAccount>
                           </soapenv:Body>
                        </soapenv:Envelope>";

            return xml;
        }
    }
}
