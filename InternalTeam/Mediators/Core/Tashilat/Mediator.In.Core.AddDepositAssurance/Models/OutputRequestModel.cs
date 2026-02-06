using Mediator.In.Core.AddDepositAssurance.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddDepositAssurance.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage,InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
            <list version=""2"">
                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                    <usecase name=""add-deposit-assurance"">
                        <parameter key=""customerNo"" value=""{inputRequestModel.CustomerNumber}""/>
                        <parameter key=""assuranceTypeCode"" value=""{inputRequestModel.AssuranceTypeCode}""/>
                        <parameter key=""price"" value=""{inputRequestModel.Price}""/>
                        <parameter key=""mortgageStartDate"" value=""{inputRequestModel.MortgageStartDate}""/>
                        <parameter key=""mortgageDuration"" value=""{inputRequestModel.MortgageDuration}""/>
                        <parameter key=""isSpecial"" value=""{inputRequestModel.IsSpecial.ToSafeString().ToLower()}""/>
                        <parameter key=""relatedFileNumber"" value=""{inputRequestModel.RelatedFileNumber}""/>
                        <parameter key=""assuranceCurrency"" value=""{inputRequestModel.AssuranceCurrency}""/>
                        <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber.GetCoreCollectionFormat()}""/>
                        <parameter key=""depositUsableAmount"" value=""{inputRequestModel.DepositUsableAmount.GetCoreCollectionFormat()}""/>
                        <parameter key=""attCode"" value=""{inputRequestModel.AttCode.GetCoreCollectionFormat()}""/>
                        <parameter key=""attValue"" value=""{inputRequestModel.AttValue.GetCoreCollectionFormat()}""/>
                        {GenerateUniqueTrackingCode(inputRequestModel.UniqueTrackingCode)}
                    </usecase>
                </usecases>
            </list>";
        }
        private static string GenerateUniqueTrackingCode(string UniqueTrackingCode)
        {
            if (string.IsNullOrEmpty(UniqueTrackingCode))
                return string.Empty;
            return $@"<parameter key=""uniqueTrackingCode"" value=""{UniqueTrackingCode}""/>";
        }
    }
}
