using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sayah.ChangeAccountState.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest requestModel)
        {
            if (requestModel == null || requestModel.Account == null)
                return null;

            var samatId = string.IsNullOrWhiteSpace(requestModel.Account.SamatId) ? "0" : requestModel.Account.SamatId;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:ChangeAccountState>
                                    <!--Optional:-->
                                    <tem:account>
                                    <!--Optional:-->
                                    <say:AccountCode>{requestModel.Account.AccountCode}</say:AccountCode>
                                    <!--Optional:-->
                                    <say:AccountNature>{requestModel.Account.AccountNature}</say:AccountNature>
                                    <!--Optional:-->
                                    <say:AccountState>{requestModel.Account.AccountState}</say:AccountState>
                                    <!--Optional:-->
                                    <say:AccountType>{requestModel.Account.AccountType}</say:AccountType >
                                    <!--Optional:-->
                                    <say:ArzCode>{requestModel.Account.ArzCode}</say:ArzCode>
                                    <!--Optional:-->
                                    <say:BankCode>{requestModel.Account.BankCode}</say:BankCode>
                                    <!--Optional:-->
                                    <say:ChangeDate>{requestModel.Account.ChangeDate}</say:ChangeDate>
                                    <!--Optional:-->
                                    <say:DepositType>{requestModel.Account.DepositType}</say:DepositType>
                                    <!--Optional:-->
                                    <say:FollowCode>{requestModel.Account.FollowCode}</say:FollowCode>
                                    <!--Optional:-->
                                    <say:OpenDate>{requestModel.Account.OpenDate}</say:OpenDate>
                                    <!--Optional:-->
                                    <say:SamatId>{samatId}</say:SamatId>
                                    <!--Optional:-->
                                    <say:ShebaId>{requestModel.Account.ShebaId}</say:ShebaId>
                                    <!--Optional:-->
                                    <say:ShobeCode>{requestModel.Account.ShobeCode}</say:ShobeCode>
                                    <!--Optional:-->
                                    <say:WithdrawalDeviceType>{requestModel.Account.WithdrawalDeviceType}</say:WithdrawalDeviceType>
                                    </tem:account>
                                </tem:ChangeAccountState>
                            </soapenv:Body>
                        </soapenv:Envelope>";
        }
    }
}
