
namespace Mediator.Ipg.BillPayment.Models
{
    public class OutputRequest
    {
        internal static string Create(BillPaymentRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                        <soap12:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap12=""http://www.w3.org/2003/05/soap-envelope"">
                          <soap12:Body>
                            <BillPaymentAction xmlns=""http://gateway.fanap.co.ir/"">
                              <cardnumber>{inputRequest.CardNumber}</cardnumber>
                              <pin2>{inputRequest.Pin2}</pin2>
                              <cvv2>{inputRequest.Cvv2}</cvv2>
                              <expireMonth>{(!string.IsNullOrEmpty(inputRequest.ExpireMonth) ? inputRequest.ExpireMonth : "0") }</expireMonth>
                              <expireYear>{(!string.IsNullOrEmpty(inputRequest.ExpireYear) ? inputRequest.ExpireYear : "0")}</expireYear>
                              <billIdentificationArg>{inputRequest.BillIdentificationArg}</billIdentificationArg>
                              <paymentIdentificationArg>{inputRequest.PaymentIdentificationArg}</paymentIdentificationArg>
                              <email>{inputRequest.Email ?? string.Empty}</email>
                              <mobile>{inputRequest.Mobile ?? string.Empty}</mobile>
                              <clientIP>{inputRequest.ClientIP ?? string.Empty}</clientIP>
                              <loadCard>0</loadCard>
                              <merchantID>{inputRequest.MerchantCode}</merchantID>
                              <terminalID>{inputRequest.TerminalCode}</terminalID>
                              <amount>{inputRequest.Amount}</amount>
                              <track2>{inputRequest.Track2 ?? string.Empty}</track2>
                              <pinBlock>{inputRequest.PinBlock ?? string.Empty}</pinBlock>
                              <invoiceUID>0</invoiceUID>
                              <isUndefinedBill>{inputRequest.IsUndefinedBill.ToString().ToLower()}</isUndefinedBill>
                              <terminal>{inputRequest.Terminal}</terminal>
                              <language>Fa</language>
                              <transactionId>{inputRequest.TransactionId}</transactionId>
                              <batchNumber xsi:nil=""true""></batchNumber>
                              <transactionDate>{inputRequest.TransactionDate ?? string.Empty}</transactionDate>
                              <seqCounter>0</seqCounter>
                              <destCommandID>{inputRequest.DestCommandID}</destCommandID>
                              <appName>{inputRequest.AppName ?? string.Empty}</appName>
                            </BillPaymentAction>
                          </soap12:Body>
                        </soap12:Envelope>";
        }
    }
}
