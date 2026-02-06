using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.InnerBankCashingForElectronicCheque.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var holderShahabId = string.Empty;
            var holderIdCode = string.Empty;
            var holderIdentifierType = string.Empty;

            if (inputRequestModel.HolderShahabId != null)
            {
                holderShahabId = string.Join("#", inputRequestModel.HolderShahabId);
            }

            if (inputRequestModel.HolderIdCode != null)
            {
                holderIdCode = string.Join("#", inputRequestModel.HolderIdCode);
            }

            if (inputRequestModel.HolderIdentifierType != null)
            {
                holderIdentifierType = string.Join("#", inputRequestModel.HolderIdentifierType);
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""persist-chakad-inner-bank-cashing-request"">
                                    <parameter key=""sayadSerialNumber"" value=""{inputRequestModel.SayadId}"" type=""constant""/>
                                    <parameter key=""serialNumber"" value=""{inputRequestModel.SerialNo}"" type=""constant""/>
                                    <parameter key=""fromIban"" value=""{inputRequestModel.FromIban}"" type=""constant""/>
                                    <parameter key=""cashingAmount"" value=""{inputRequestModel.CashingAmount}"" type=""constant""/>
                                    <parameter key=""cashingDueDate"" value=""{inputRequestModel.CashingDueDate}"" type=""constant""/>
                                    <parameter key=""chequeType"" value=""{inputRequestModel.ChequeType}"" type=""constant""/>
                                    <parameter key=""chequeMedia"" value=""{inputRequestModel.ChequeMedia}"" type=""constant""/>
                                    <parameter key=""holderDepositNumber"" value=""{inputRequestModel.HolderDepositNumber}"" type=""constant""/>
                                    <parameter key=""bounceCheque"" value=""{inputRequestModel.BounceCheque}"" type=""constant""/>
                                    <parameter key=""carrierShahabId"" value=""{inputRequestModel.CarrierShahabId}"" type=""constant""/>
                                    <parameter key=""carrierIdCode"" value=""{inputRequestModel.CarrierIdCode}"" type=""constant""/>
                                    <parameter key=""carrierIdentifierType"" value=""{inputRequestModel.CarrierIdentifierType}"" type=""constant""/>
                                    <parameter key=""holderShahabId"" value=""{holderShahabId}"" type=""constant""/>
                                    <parameter key=""holderIdCode"" value=""{holderIdCode}"" type=""constant""/>
                                    <parameter key=""holderIdentifierType"" value=""{holderIdentifierType}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
