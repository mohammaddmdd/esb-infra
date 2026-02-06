namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models
{
    internal class OutputRequestTest
    {
        public static string Create(InputRequestTest request)
        {
            if (request == null || request.Customer == null || request.Account == null)
                return null;

            return $@"                    
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                       <soapenv:Header/>
                       <soapenv:Body>           
                            <tem:GetFollowCD>                 
                                <tem:customer>         
                                    <say:CustomerType>{request.Customer.CustomerType}</say:CustomerType>   
                                    <say:LegalId>{(!string.IsNullOrWhiteSpace(request.Customer.LegalId) ? request.Customer.LegalId : "0")}</say:LegalId>       
                                    <say:NationalCd>{(!string.IsNullOrWhiteSpace(request.Customer.NationalCd) ? request.Customer.NationalCd : "0")}</say:NationalCd>
                                    <say:Sex>{(!string.IsNullOrWhiteSpace(request.Customer.Sex) ? request.Customer.Sex : "0")}</say:Sex>
                                    <say:ShahabCd>{request.Customer.ShahabCd}</say:ShahabCd>
                                    <say:SpecialCases>{(!string.IsNullOrWhiteSpace(request.Customer.SpecialCases) ? request.Customer.SpecialCases : "0")}</say:SpecialCases>                          
                                </tem:customer>                               
                                <tem:account>                                       
                                    <say:AccountCode>{request.Account.AccountCode}</say:AccountCode>     
                                    <say:AccountNature>{request.Account.AccountNature}</say:AccountNature>   
                                    <say:AccountState>{request.Account.AccountState}</say:AccountState>    
                                    <say:AccountType>{request.Account.AccountType}</say:AccountType>    
                                    <say:ArzCode>{request.Account.ArzCode}</say:ArzCode>         
                                    <say:BankCode>{request.Account.BankCode}</say:BankCode>     
                                    <say:ChangeDate>{request.Account.ChangeDate}</say:ChangeDate>   
                                    <say:DepositType>{request.Account.DepositType}</say:DepositType>                                 
                                    <say:FollowCode>{request.Account.FollowCode}</say:FollowCode>                      
                                    <say:OpenDate>{request.Account.OpenDate}</say:OpenDate>                                     
                                    <say:SamatId>{request.Account.SamatId}</say:SamatId>                          
                                    <say:ShebaId>{request.Account.ShebaId}</say:ShebaId>                            
                                    <say:ShobeCode>{request.Account.ShobeCode}</say:ShobeCode>                            
                                    <say:WithdrawalDeviceType>{request.Account.WithdrawalDeviceType}</say:WithdrawalDeviceType> 
                                </tem:account>                                                          
                            </tem:GetFollowCD>
                       </soapenv:Body>
                       </soapenv:Envelope>";
        }
    }
}
