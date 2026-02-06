
namespace Mediator.Ipg.GetVoucher.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestItem)
        {
            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                      <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                      <soap12:Body>
                        <GetVoucher  xmlns=""http://gateway.fanap.co.ir/"">
                        <merchantCode>{requestItem.MerchantCode}</merchantCode>
                        <terminalCode>{requestItem.TerminalCode}</terminalCode>
                        <invoiceUID>0</invoiceUID>
                        <voucherType>{requestItem.VoucherType}</voucherType>
                        <cardnumber>{requestItem.CardNumber}</cardnumber>
                        <pin2>{requestItem.Pin2}</pin2>
                        <cvv2>{requestItem.Cvv2}</cvv2>
                        <expireMonth>{requestItem.ExpireMonth}</expireMonth>
                        <clientIP>{requestItem.ClientIP}</clientIP>
                        <expireYear>{requestItem.ExpireYear}</expireYear>
                        <cardAmount>{requestItem.CardAmount}</cardAmount>
                        <count>1</count>
                        <terminal>{requestItem.Terminal}</terminal>
                        <transactionId>{requestItem.TransactionId}</transactionId>
                        <transactionDate></transactionDate>
                        <seqCounter>0</seqCounter>
                        <destCommandID>0</destCommandID>
                        <appName>0</appName>
                        <email>{requestItem.Email}</email>
                        <mobile>{requestItem.Mobile}</mobile>
                        <loadCard>0</loadCard>
                        </GetVoucher>
                      </soap12:Body>
                      </soap12:Envelope>";
        }
    }
}
