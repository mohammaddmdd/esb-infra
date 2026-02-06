using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.SamaCheque.DeleteCustomer.Models
{
    public  class OutputRequest
    {
        public static string Create(InputRequest inputRequestModel)
        {
            if (inputRequestModel == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"">
                 <soapenv:Header/>
                 <soapenv:Body>
                 <tem:DeleteCustomer>                 
                 <tem:requestInfo>{inputRequestModel.RequestInfo}</tem:requestInfo>                 
                     <tem:customer>                         
                         <cbi:Gender>{inputRequestModel.Customer.Gender}</cbi:Gender>                         
                         <cbi:NationalId>{inputRequestModel.Customer.NationalId}</cbi:NationalId>                         
                         <cbi:PersonType>{inputRequestModel.Customer.PersonType}</cbi:PersonType>                         
                         <cbi:ShahabId>{inputRequestModel.Customer.ShahabId}</cbi:ShahabId>                         
                         <cbi:CustomerType>{inputRequestModel.Customer.CustomerType}</cbi:CustomerType>                         
                         <cbi:IdCheque>{inputRequestModel.Customer.IdCheque}</cbi:IdCheque>
                     </tem:customer>
                 </tem:DeleteCustomer>
                 </soapenv:Body>
            </soapenv:Envelope>";
        }
    }
}
