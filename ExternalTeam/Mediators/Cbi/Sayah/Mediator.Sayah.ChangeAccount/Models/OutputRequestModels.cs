
namespace Mediator.Sayah.ChangeAccount.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:ChangeAccount>        
                             <tem:account>           
                                <say:AccountCode>{inputRequest.AccountCode}</say:AccountCode>          
                                <say:AccountNature>{inputRequest.AccountNature}</say:AccountNature>         
                                <say:AccountState>{inputRequest.AccountState}</say:AccountState>           
                                <say:AccountType>{inputRequest.AccountType}</say:AccountType>            
                                <say:ArzCode>{inputRequest.ArzCode}</say:ArzCode>            
                                <say:BankCode>{inputRequest.BankCode}</say:BankCode>           
                                <say:ChangeDate>{inputRequest.ChangeDate}</say:ChangeDate>           
                                <say:DepositType>{inputRequest.DepositType}</say:DepositType>            
                                <say:FollowCode>{inputRequest.FollowCode}</say:FollowCode>          
                                <say:OpenDate>{inputRequest.OpenDate}</say:OpenDate>            
                                <say:SamatId>{(!string.IsNullOrEmpty(inputRequest.SamatId) ? inputRequest.SamatId : "0")}</say:SamatId>           
                                <say:ShebaId>{(!string.IsNullOrEmpty(inputRequest.ShebaId) ? inputRequest.ShebaId : "0")}</say:ShebaId>           
                                <say:ShobeCode>{inputRequest.ShobeCode}</say:ShobeCode>          
                                <say:WithdrawalDeviceType>{inputRequest.WithdrawalDeviceType}</say:WithdrawalDeviceType>
                             </tem:account>
                          </tem:ChangeAccount>
                       </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
