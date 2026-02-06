using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.DeleteAccountOwner.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestModel)
        {
            if (requestModel == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                        <soapenv:Header/> 
                        <soapenv:Body>  
                            <tem:DeleteAccountOwner>   
                                <!--Optional:-->    
                                <tem:bankCode>{requestModel.BankCode}</tem:bankCode>     
                                <!--Optional:-->      
                                <tem:followCode>{requestModel.FollowCode}</tem:followCode>       
                                <!--Optional:-->        
                                <tem:accountOwnerType>{requestModel.AccountOwnerType}</tem:accountOwnerType>         
                                <!--Optional:-->          
                                <tem:nationalId>{(!string.IsNullOrWhiteSpace(requestModel.NationalId) ? requestModel.NationalId : "0")}</tem:nationalId>           
                                <!--Optional:-->            
                                <tem:legalId>{(!string.IsNullOrWhiteSpace(requestModel.LegalId) ? requestModel.LegalId : "0")}</tem:legalId>             
                                <!--Optional:-->              
                                <tem:deleteDate>{requestModel.DeleteDate}</tem:deleteDate>               
                            </tem:DeleteAccountOwner>                
                        </soapenv:Body>
                 </soapenv:Envelope>";
        }
    }
}
