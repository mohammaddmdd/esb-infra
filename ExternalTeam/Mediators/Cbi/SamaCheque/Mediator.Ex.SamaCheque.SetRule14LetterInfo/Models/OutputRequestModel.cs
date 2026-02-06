using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models
{
    public class OutputRequest
    {
        internal static string Create(InputRequest inputRequest)
        {
			return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"">
									<soapenv:Header/>
									<soapenv:Body>
										<tem:SetRule14LetterInfo>
											<tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
											<tem:letterInfo>
												<cbi:IdCheque>{inputRequest.LetterInfo.IdCheque}</cbi:IdCheque>
												<cbi:LetterDate>{inputRequest.LetterInfo.LetterDate}</cbi:LetterDate>
												<cbi:LetterNumber>{inputRequest.LetterInfo.LetterNumber}</cbi:LetterNumber>
											</tem:letterInfo>
										</tem:SetRule14LetterInfo>
									</soapenv:Body>
						        </soapenv:Envelope>";
        }
    }
}
