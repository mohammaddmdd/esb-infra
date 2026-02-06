using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.AddCheque.Models
{
    public class OutputRequest
    {
        internal static string GenerateXMLRequest(InputRequest requestModel)
        {
            if (requestModel == null)
                return null;

            var samaReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:arr=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                          <soapenv:Header/>
                          <soapenv:Body>
                              <tem:AddCheque>
                                  <tem:requestInfo>{requestModel.RequestInfo}</tem:requestInfo>
                                  <tem:newCheque>
                                      {(requestModel.NewCheque.Beneficiery != null ? $@"<cbi:Beneficiery>
                                          <cbi:Gender>{requestModel.NewCheque.Beneficiery.Gender}</cbi:Gender>
                                          <cbi:NationalId>{requestModel.NewCheque.Beneficiery.NationalId}</cbi:NationalId>
                                          <cbi:PersonType>{requestModel.NewCheque.Beneficiery.PersonType}</cbi:PersonType>
                                          <cbi:ShahabId>{requestModel.NewCheque.Beneficiery.ShahabId}</cbi:ShahabId>
                                      </cbi:Beneficiery>" : string.Empty)}
                                      <cbi:Cheque>
                                          <cbi:Amount>{requestModel.NewCheque.Cheque.Amount}</cbi:Amount>
                                          <cbi:BankCode>{requestModel.NewCheque.Cheque.BankCode}</cbi:BankCode>
                                          <cbi:BouncedAmount>{requestModel.NewCheque.Cheque.BouncedAmount}</cbi:BouncedAmount>
                                          <cbi:BouncedDate>{requestModel.NewCheque.Cheque.BouncedDate}</cbi:BouncedDate>
                                          <cbi:BouncedReason>{CreateBouncedReason(requestModel)}</cbi:BouncedReason>
                                          <cbi:BranchBounced>{requestModel.NewCheque.Cheque.BranchBounced}</cbi:BranchBounced>
                                          <cbi:BranchOrigin>{requestModel.NewCheque.Cheque.BranchOrigin}</cbi:BranchOrigin>
                                          <cbi:ChannelKind>{requestModel.NewCheque.Cheque.ChannelKind}</cbi:ChannelKind>
                                          <cbi:CurrencyCode>{requestModel.NewCheque.Cheque.CurrencyCode}</cbi:CurrencyCode>
                                          <cbi:CurrencyRate>{requestModel.NewCheque.Cheque.CurrencyRate}</cbi:CurrencyRate>
                                          <cbi:DeadlineDate>{requestModel.NewCheque.Cheque.DeadlineDate}</cbi:DeadlineDate>
                                          <cbi:IBAN>{requestModel.NewCheque.Cheque.Iban}</cbi:IBAN>
                                          <cbi:Serial>{requestModel.NewCheque.Cheque.Serial}</cbi:Serial>
                                          <cbi:LetterDate>{requestModel.NewCheque.Cheque.LetterDate}</cbi:LetterDate>
                                          <cbi:LetterNumber>{requestModel.NewCheque.Cheque.LetterNumber}</cbi:LetterNumber>
                                      </cbi:Cheque>
                                      <cbi:Owner>
                                          <cbi:Gender>{requestModel.NewCheque.Owner.Gender}</cbi:Gender>
                                          <cbi:NationalId>{requestModel.NewCheque.Owner.NationalId}</cbi:NationalId>
                                          <cbi:PersonType>{requestModel.NewCheque.Owner.PersonType}</cbi:PersonType>
                                          <cbi:ShahabId>{requestModel.NewCheque.Owner.ShahabId}</cbi:ShahabId>
                                      </cbi:Owner>
                                  </tem:newCheque>
                              </tem:AddCheque>
                          </soapenv:Body>
                      </soapenv:Envelope>";

            return samaReq;
        }

        private static string CreateBouncedReason(InputRequest requestModel)
        {
            var bouncedReason = requestModel.NewCheque.Cheque.BouncedReason;

            var bouncedReasonString = new StringBuilder();
            foreach (var item in bouncedReason)
                bouncedReasonString.AppendLine($@"<arr:int>{item}</arr:int>");

            return bouncedReasonString.ToString();
        }
    }
}
