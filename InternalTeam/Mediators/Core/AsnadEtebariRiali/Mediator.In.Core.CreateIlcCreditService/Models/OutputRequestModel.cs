using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Core.CreateIlcCreditService.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


            var transportDays = string.IsNullOrEmpty(inputRequestModel.TransportDays) ? null : @$"<parameter key=""transportDays"" value=""{inputRequestModel.TransportDays}""/>";

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""create-ilc-credit-service"">
            <parameter key=""receiverBranchCode"" value=""{inputRequestModel.ReceiverBranchCode}""/>
            <parameter key=""advisingAdvisorCode"" value=""{inputRequestModel.AdvisingAdvisorCode}""/>
            <parameter key=""openerAdvisorCode"" value=""{inputRequestModel.OpenerAdvisorCode}""/>
            <parameter key=""destinationCity"" value=""{inputRequestModel.DestinationCity}""/>
            <parameter key=""startingCity"" value=""{inputRequestModel.StartingCity}""/>
            <parameter key=""totalDestinationPlace"" value=""{inputRequestModel.TotalDestinationPlace}""/>
            <parameter key=""productReceivePlace"" value=""{inputRequestModel.ProductReceivePlace}""/>
            <parameter key=""performaEndDate"" value=""{inputRequestModel.PerformaEndDate}""/>
            <parameter key=""performaStartDate"" value=""{inputRequestModel.PerformaStartDate}""/>
            <parameter key=""performaNumber"" value=""{inputRequestModel.PerformaNumber}""/>
            <parameter key=""depositNumberInEmployerBank"" value=""{inputRequestModel.DepositNumberInEmployerBank}""/>
            <parameter key=""lcProductWorth"" value=""{inputRequestModel.LcProductWorth}""/>
            <parameter key=""InsuranceExpireDate"" value=""{inputRequestModel.InsuranceExpireDate}""/>
            <parameter key=""insuranceNumber"" value=""{inputRequestModel.InsuranceNumber}""/>
            <parameter key=""economicalCode"" value=""{inputRequestModel.EconomicalCode}""/>
            <parameter key=""ISICCode"" value=""{inputRequestModel.ISICCode}""/>
            <parameter key=""interPaymentPercent"" value=""{inputRequestModel.InterPaymentPercent}""/>
            <parameter key=""prePaymentPercent"" value=""{inputRequestModel.PrePaymentPercent}""/>
            <parameter key=""endDate"" value=""{inputRequestModel.EndDate}""/>
            <parameter key=""startDate"" value=""{inputRequestModel.StartDate}""/>
            <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}""/>
            <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}""/>
            <parameter key=""branchCode"" value=""{inputRequestModel.BranchCode}""/>
            <parameter key=""operationalBranchCode"" value=""{inputRequestModel.OperationalBranchCode}""/>
            <parameter key=""creditTypeCode"" value=""{inputRequestModel.CreditTypeCode}""/>
            <parameter key=""availableWithId"" value=""{inputRequestModel.AvailableWithId}""/>
            <parameter key=""lastTransportDate"" value=""{inputRequestModel.LastTransportDate}""/>
            <parameter key=""beneficiaryType"" value=""{inputRequestModel.BeneficiaryType}""/>
            <parameter key=""beneficiaryName"" value=""{inputRequestModel.BeneficiaryName}""/>
            <parameter key=""beneficiaryLastName"" value=""{inputRequestModel.BeneficiaryLastName}""/>
            <parameter key=""nationalCode"" value=""{inputRequestModel.NationalCode}""/>
            <parameter key=""ibanNumber"" value=""{inputRequestModel.IbanNumber}""/>
            <parameter key=""beneficiaryAddress"" value=""{inputRequestModel.BeneficiaryAddress}""/>
            <parameter key=""producerInfo"" value=""{inputRequestModel.ProducerInfo}""/>
            <parameter key=""comment"" value=""{inputRequestModel.Comment}""/>
            <parameter key=""durablePaymentDetails"" value=""{inputRequestModel.DurablePaymentDetails}""/>
            <parameter key=""costsDetail"" value=""{inputRequestModel.CostsDetail}""/>
            <parameter key=""productDescription"" value=""{inputRequestModel.ProductDescription}""/>
            <parameter key=""multipleTransportable"" value=""{inputRequestModel.MultipleTransportable}""/>
            <parameter key=""guaranteePercent"" value=""{inputRequestModel.GuaranteePercent}""/>
            <parameter key=""guarantorCustomerNumber"" value=""{inputRequestModel.GuarantorCustomerNumber}""/>{transportDays}
        </usecase>
    </usecases>
</list>";
        }


    }
}
