using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.SendAccountNew.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestItem)
        {
            if (requestItem == null || requestItem.Account == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:SendAccountNew>
                             <!--Optional:-->
                             <tem:account>
                                <!--Optional:-->
                                <say:AccountCode>{requestItem.Account.AccountCode}</say:AccountCode>
                                <!--Optional:-->
                                <say:AccountNature>{requestItem.Account.AccountNature}</say:AccountNature>
                                <!--Optional:-->
                                <say:AccountState>{requestItem.Account.AccountState}</say:AccountState>
                                <!--Optional:-->
                                <say:AccountType>{requestItem.Account.AccountType}</say:AccountType>
                                <!--Optional:-->
                                <say:ArzCode>{requestItem.Account.ArzCode}</say:ArzCode>
                                <!--Optional:-->
                                <say:BankCode>{requestItem.Account.BankCode}</say:BankCode>
                                <!--Optional:-->
                                <say:ChangeDate>{requestItem.Account.ChangeDate}</say:ChangeDate>
                                <!--Optional:-->
                                <say:DepositType>{requestItem.Account.DepositType}</say:DepositType>
                                <!--Optional:-->
                                <say:FollowCode>{requestItem.Account.FollowCode}</say:FollowCode>
                                <!--Optional:-->
                                <say:OpenDate>{requestItem.Account.OpenDate}</say:OpenDate>
                                <!--Optional:-->
                                <say:SamatId>{requestItem.Account.SamatId}</say:SamatId>
                                <!--Optional:-->
                                <say:ShebaId>{requestItem.Account.ShebaId}</say:ShebaId>
                                <!--Optional:-->
                                <say:ShobeCode>{requestItem.Account.ShobeCode}</say:ShobeCode>
                                <!--Optional:-->
                                <say:WithdrawalDeviceType>{requestItem.Account.WithdrawalDeviceType}</say:WithdrawalDeviceType>
                             </tem:account>
                          </tem:SendAccountNew>
                       </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
