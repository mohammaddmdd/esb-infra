using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.AddAccountOwner.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestModel)
        {
            if (requestModel == null || requestModel.Customer == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                    <soapenv:Header/>
                        <soapenv:Body>
                            <tem:AddAccountOwner>   
                                <tem:bankCode>{requestModel.BankCode}</tem:bankCode>     
                                <tem:followCode>{requestModel.FollowCode}</tem:followCode>       
                                <tem:customer>
                                    <say:CustomerType>{requestModel.Customer.CustomerType}</say:CustomerType>          
                                    <say:LegalId>{(!string.IsNullOrWhiteSpace(requestModel.Customer.LegalId) ? requestModel.Customer.LegalId : "0")}</say:LegalId>             
                                    <say:NationalCd>{(!string.IsNullOrWhiteSpace(requestModel.Customer.NationalCd) ? requestModel.Customer.NationalCd : "0")}</say:NationalCd>               
                                    <say:Sex>{(!string.IsNullOrWhiteSpace(requestModel.Customer.Sex) ? requestModel.Customer.Sex : "0")}</say:Sex>                 
                                    <say:ShahabCd>{requestModel.Customer.ShahabCd}</say:ShahabCd>                   
                                    <say:SpecialCases>{(!string.IsNullOrWhiteSpace(requestModel.Customer.SpecialCases) ? requestModel.Customer.SpecialCases : "0")}</say:SpecialCases>                     
                                </tem:customer>                      
                            </tem:AddAccountOwner>                       
                        </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
