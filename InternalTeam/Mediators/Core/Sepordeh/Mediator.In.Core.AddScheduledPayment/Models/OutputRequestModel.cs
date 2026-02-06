using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.AddScheduledPayment.Models
{
    internal class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <list version=""2"">
                                <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                    <usecase name=""add-scheduled-payment-service"">
                                        <parameter key=""srcDepositNumber"" value=""{inputRequestModel.SourceDepositNumber}"" type=""constant""/>
                                        <parameter key=""destDepositNumber"" value=""{inputRequestModel.DestDepositNumber}"" type=""constant""/>
                                        <parameter key=""srcDescription"" value=""{inputRequestModel.SourceDescription}"" type=""constant""/>
                                        <parameter key=""destDescription"" value=""{inputRequestModel.DestDescription}"" type=""constant""/>
                                        <parameter key=""startDate"" value=""{inputRequestModel.StartDate}"" type=""constant""/>
                                        <parameter key=""endDate"" value=""{inputRequestModel.EndDate}"" type=""constant""/>
                                        <parameter key=""repeatTypeCode"" value=""{inputRequestModel.RepeatTypeCode}"" type=""constant""/>
                                        <parameter key=""lastDayInMonth"" value=""{inputRequestModel.LastDayInMonth}"" type=""constant""/>
                                        <parameter key=""dayInPeriod"" value=""{inputRequestModel.DayInPeriod}"" type=""constant""/>
                                        <parameter key=""transferTypeCode"" value=""{inputRequestModel.TransferTypeCode}"" type=""constant""/>
                                        <parameter key=""transferAmount"" value=""{inputRequestModel.TransferAmount}"" type=""constant""/>
                                        <parameter key=""currencyId"" value=""select cr.id from Currency as cr where cr.swiftInfo.swiftCode = '{inputRequestModel.Currency}'"" type=""query""/>
                                        <parameter key=""minAmount"" value=""{inputRequestModel.MinAmount}"" type=""constant""/>
                                        <parameter key=""mandatoryTransfer"" value=""{inputRequestModel.MandatoryTransfer}"" type=""constant""/>
                                    </usecase>
                                </usecases>
                            </list>";
        }
    }
}