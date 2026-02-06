using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;
using System.Text;

namespace Mediator.CentralBankServices.InquiryIbanV1.Result.Models
{
    public class Result
    {
        public static string CreateVersion1List(InputRequest inputRequest, string iban, string refrenceNumber)
        {
            if (inputRequest is null) return null;

            var sb = new StringBuilder($"<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" >\r\n" +
                $"<soap:Body>\r\n" +
                $"<DepositIbanInquiryReceiveResponse xmlns=\"https://ibank.bankpasargad.com\">\r\n" +
                $"<DepositIbanInquiryReceiveResult>\r\n" +
                $"<RequestedIBan>{iban}</RequestedIBan>\r\n" +
                $"{(!string.IsNullOrWhiteSpace(refrenceNumber) ? $"<ReferenceNumber>{refrenceNumber}</ReferenceNumber>\r\n" : "<ReferenceNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.DepositNumber) ? $"<AccountNumber>{inputRequest.ResultData?.DepositNumber}</AccountNumber>\r\n" : "<AccountNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.AccountStatus) ? $"<AccountStatus>{inputRequest.ResultData?.AccountStatus}</AccountStatus>\r\n" : "<AccountStatus/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.PaymentCode) ? $"<PaymentCode>{inputRequest.ResultData?.PaymentCode}</PaymentCode>\r\n" : "<PaymentCode/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.PaymentCodeValid.ToString()) ? $"<PaymentCodeValid>{inputRequest.ResultData?.PaymentCodeValid}</PaymentCodeValid>\r\n" : "<PaymentCodeValid/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.AccountComment) ? $"<AccountComment>{inputRequest.ResultData?.AccountComment}</AccountComment>\r\n" : "<AccountComment/>\r\n")}" +
                $"<AccountOwners>\r\n");

            if (inputRequest.ResultData?.SharedCustomers != null && inputRequest.ResultData.SharedCustomers.Any())
            {
                foreach (var item in inputRequest.ResultData.SharedCustomers)
                {
                    if (string.IsNullOrWhiteSpace(item.FirstName) && string.IsNullOrWhiteSpace(item.LastName))
                        sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n" +
                            $"{(!string.IsNullOrWhiteSpace(item.Title) ? $"<LastName>{item.Title}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                    else
                        sb.Append($"<AccountOwner>\r\n" +
                            $"{(!string.IsNullOrWhiteSpace(item.FirstName) ? $"<FirstName>{item.FirstName}</FirstName>\r\n" : "<FirstName/>\r\n")}" +
                            $"{(!string.IsNullOrWhiteSpace(item.LastName) ? $"<LastName>{item.LastName}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                }
            }
            else
                sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n<LastName/>\r\n</AccountOwner>\r\n");

            sb.Append("</AccountOwners>\r\n </DepositIbanInquiryReceiveResult>\r\n </DepositIbanInquiryReceiveResponse>\r\n </soap:Body>\r\n </soap:Envelope>");
            return sb.ToString();
        }

        public static string CreateVersion2List(InputRequest inputRequest, string iban, string refrenceNumber)
        {
            if (inputRequest is null)
                return null;

            var sb = new StringBuilder($"<soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\">\r\n" +
                $"<soap12:Body>\r\n" +
                $"<DepositIbanInquiryReceiveResponse xmlns=\"https://ibank.bankpasargad.com\">\r\n" +
                $"<DepositIbanInquiryReceiveResult>\r\n" +
                $"<RequestedIBan>{iban}</RequestedIBan>\r\n" +
                $"{(!string.IsNullOrWhiteSpace(refrenceNumber) ? $"<ReferenceNumber>{refrenceNumber}</ReferenceNumber>\r\n" : "<ReferenceNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.DepositNumber) ? $"<AccountNumber>{inputRequest.ResultData?.DepositNumber}</AccountNumber>\r\n" : "<AccountNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.AccountStatus) ? $"<AccountStatus>{inputRequest.ResultData?.AccountStatus}</AccountStatus>\r\n" : "<AccountStatus/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.PaymentCode) ? $"<PaymentCode>{inputRequest.ResultData?.PaymentCode}</PaymentCode>\r\n" : "<PaymentCode/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.PaymentCodeValid.ToSafeString()) ? $"<PaymentCodeValid>{inputRequest.ResultData?.PaymentCodeValid}</PaymentCodeValid>\r\n" : "<PaymentCodeValid/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(inputRequest.ResultData?.AccountComment) ? $"<AccountComment>{inputRequest.ResultData?.AccountComment}</AccountComment>\r\n" : "<AccountComment/>\r\n")}" +
                $"<AccountOwners>\r\n");

            if (inputRequest.ResultData?.SharedCustomers != null && inputRequest.ResultData.SharedCustomers.Any())
            {
                foreach (var item in inputRequest.ResultData.SharedCustomers)
                {

                    if (string.IsNullOrWhiteSpace(item.FirstName) && string.IsNullOrWhiteSpace(item.LastName))
                        sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n" +
                            $"{(!string.IsNullOrWhiteSpace(item.Title) ? $"<LastName>{item.Title}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                    else
                        sb.Append($"<AccountOwner>\r\n" +
                            $"{(!string.IsNullOrWhiteSpace(item.FirstName) ? $"<FirstName>{item.FirstName}</FirstName>\r\n" : "<FirstName/>\r\n")}" +
                            $"{(!string.IsNullOrWhiteSpace(item.LastName) ? $"<LastName>{item.LastName}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                }
            }
            else
                sb = sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n<LastName/>\r\n</AccountOwner>\r\n");

            sb.Append("</AccountOwners>\r\n </DepositIbanInquiryReceiveResult>\r\n </DepositIbanInquiryReceiveResponse>\r\n </soap12:Body>\r\n </soap12:Envelope>");
            return sb.ToString();
        }
        public static string CreateFailedResponse(string iban, string refrenceNumber)
        {
            return $@"<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                        <soap:Body>
                           <DepositIbanInquiryReceiveResponse xmlns=""https://ibank.bankpasargad.com"">
                              <DepositIbanInquiryReceiveResult>
                                {$"<RequestedIBan>{iban}</RequestedIBan>"}
{(!string.IsNullOrWhiteSpace(refrenceNumber) ? $"<ReferenceNumber>{refrenceNumber}</ReferenceNumber>" : "<ReferenceNumber/>")}
                                 <AccountNumber/>
                                 <AccountStatus>06</AccountStatus>
                                 <PaymentCode/>
                                 <PaymentCodeValid/>
                                 <AccountComment>به علت بروز مشکل عملیات انجام نشد</AccountComment>
                                 <AccountOwners>
                                    <AccountOwner>
                                       <FirstName/>
                                       <LastName/>
                                    </AccountOwner>
                                 </AccountOwners>
                              </DepositIbanInquiryReceiveResult>
                           </DepositIbanInquiryReceiveResponse>
                        </soap:Body>
                        </soap:Envelope>";
        }


        public static string CreatePodResponseV12(PodInputRequest inputRequest, string iban, string referenceNumber)
        {
            var result = inputRequest?.ResultData?.Result;

            if (result is null)
                return null;

            var sb = new StringBuilder($"<soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\">\r\n" +
                $"<soap12:Body>\r\n" +
                $"<DepositIbanInquiryReceiveResponse xmlns=\"https://ibank.bankpasargad.com\">\r\n" +
                $"<DepositIbanInquiryReceiveResult>\r\n" +
                $"<RequestedIBan>{iban}</RequestedIBan>\r\n" +
                $"{(!string.IsNullOrWhiteSpace(referenceNumber) ? $"<ReferenceNumber>{referenceNumber}</ReferenceNumber>\r\n" : "<ReferenceNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountNumber) ? $"<AccountNumber>{result.AccountNumber}</AccountNumber>\r\n" : "<AccountNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountStatus) ? $"<AccountStatus>{result.AccountStatus}</AccountStatus>\r\n" : "<AccountStatus/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.PaymentCode) ? $"<PaymentCode>{result.PaymentCode}</PaymentCode>\r\n" : "<PaymentCode/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.PaymentCodeValid) ? $"<PaymentCodeValid>{result.PaymentCodeValid}</PaymentCodeValid>\r\n" : "<PaymentCodeValid/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountComment) ? $"<AccountComment>{result.AccountComment}</AccountComment>\r\n" : "<AccountComment/>\r\n")}" +
                $"<AccountOwners>\r\n");

            if (result.AccountOwners != null && result.AccountOwners.Any())
            {
                foreach (var item in result.AccountOwners)
                {
                    sb.Append($"<AccountOwner>\r\n" +
                        $"{(!string.IsNullOrWhiteSpace(item.FirstName) ? $"<FirstName>{item.FirstName}</FirstName>\r\n" : "<FirstName/>\r\n")}" +
                        $"{(!string.IsNullOrWhiteSpace(item.LastName) ? $"<LastName>{item.LastName}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                }
            }
            else
                sb = sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n<LastName/>\r\n</AccountOwner>\r\n");

            sb.Append("</AccountOwners>\r\n </DepositIbanInquiryReceiveResult>\r\n </DepositIbanInquiryReceiveResponse>\r\n </soap12:Body>\r\n </soap12:Envelope>");
            return sb.ToString();
        }

        public static string CreatePodResponse(PodInputRequest inputRequest, string iban, string referenceNumber)
        {
            var result = inputRequest?.ResultData?.Result;
            if (result is null)
                return null;

            var sb = new StringBuilder($"<soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" >\r\n" +
                $"<soap:Body>\r\n" +
                $"<DepositIbanInquiryReceiveResponse xmlns=\"https://ibank.bankpasargad.com\">\r\n" +
                $"<DepositIbanInquiryReceiveResult>\r\n" +
                $"<RequestedIBan>{iban}</RequestedIBan>\r\n" +
                $"{(!string.IsNullOrWhiteSpace(referenceNumber) ? $"<ReferenceNumber>{referenceNumber}</ReferenceNumber>\r\n" : "<ReferenceNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountNumber) ? $"<AccountNumber>{result.AccountNumber}</AccountNumber>\r\n" : "<AccountNumber/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountStatus) ? $"<AccountStatus>{result.AccountStatus}</AccountStatus>\r\n" : "<AccountStatus/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.PaymentCode) ? $"<PaymentCode>{result.PaymentCode}</PaymentCode>\r\n" : "<PaymentCode/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.PaymentCodeValid) ? $"<PaymentCodeValid>{result.PaymentCodeValid}</PaymentCodeValid>\r\n" : "<PaymentCodeValid/>\r\n")}" +
                $"{(!string.IsNullOrWhiteSpace(result.AccountComment) ? $"<AccountComment>{result.AccountComment}</AccountComment>\r\n" : "<AccountComment/>\r\n")}" +
                $"<AccountOwners>\r\n");

            if (result.AccountOwners != null && result.AccountOwners.Any())
            {
                foreach (var item in result.AccountOwners)
                {
                    sb.Append($"<AccountOwner>\r\n" +
                        $"{(!string.IsNullOrWhiteSpace(item.FirstName) ? $"<FirstName>{item.FirstName}</FirstName>\r\n" : "<FirstName/>\r\n")}" +
                        $"{(!string.IsNullOrWhiteSpace(item.LastName) ? $"<LastName>{item.LastName}</LastName>\r\n" : "<LastName/>\r\n")}" + "</AccountOwner>\r\n");
                }
            }
            else
                sb = sb.Append($"<AccountOwner>\r\n<FirstName/>\r\n<LastName/>\r\n</AccountOwner>\r\n");

            sb.Append("</AccountOwners>\r\n </DepositIbanInquiryReceiveResult>\r\n </DepositIbanInquiryReceiveResponse>\r\n </soap:Body>\r\n </soap:Envelope>");
            return sb.ToString();
        }
    }
}
