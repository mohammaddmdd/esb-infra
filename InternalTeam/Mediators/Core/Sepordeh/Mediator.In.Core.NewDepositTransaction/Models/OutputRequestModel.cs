using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.NewDepositTransaction.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];

            var paramNames = inputRequestModel.Params.Select(p => p.ParamName);
            var paramName = string.Join("#", paramNames);

            var names = inputRequestModel.Params.Select(p => p.Name);
            var name = string.Join("#", names);

            var paramTypes = inputRequestModel.Params.Select(p => p.ParamType);
            var paramType = string.Join("#", paramTypes);

            var paramMultis = inputRequestModel.Params.Select(p => p.ParamMulti.ToString().ToLower());
            var paramMulti = string.Join("#", paramMultis);

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list>
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                <usecase name=""new-deposit-transaction"" usePattern=""true"" pattern=""new-deposit-transaction.txt"" subsystem=""deposit"">
                                    <request no=""1""/>
                                    <request no=""2"">
                                        <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}"" type=""constant""/>
                                        <parameter key=""fromDate"" value=""{inputRequestModel.FromDate}"" type=""constant""/>
                                        <parameter key=""toDate"" value=""{inputRequestModel.ToDate}"" type=""constant""/>
                                        <parameter key=""currency"" value=""select cr.id from Currency as cr where cr.swiftInfo.swiftCode = '{inputRequestModel.Currency}'"" type=""query""/>
                                        <parameter key=""branchGroupId"" value=""select br.id from BranchGroup as br where br.name = '{inputRequestModel.BranchGroupId}'"" type=""query""/>
                                        <parameter key=""firstIndex"" value=""{inputRequestModel.FirstIndex}"" type=""constant""/>
                                        <parameter key=""maxResult"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
                                        <parameter key=""includeConstraintDeposit"" value=""{inputRequestModel.IncludeConstraintDeposit}"" type=""constant""/>
                                        <parameter key=""paramName"" value=""{paramName}"" type=""constant""/>
                                        <parameter key=""name"" value=""{name}"" type=""constant""/>
                                        <parameter key=""paramType"" value=""{paramType}"" type=""constant""/>
                                        <parameter key=""paramMulti"" value=""{paramMulti}"" type=""constant""/>
                                        <parameter key=""depositNumber_paramName"" value=""{inputRequestModel.DepositNumberParamName}"" type=""constant""/>
                                        <parameter key=""fromDate_paramName"" value=""{inputRequestModel.FromDateParamName}"" type=""constant""/>
                                        <parameter key=""toDate_paramName"" value=""{inputRequestModel.ToDateParamName}"" type=""constant""/>
                                        <parameter key=""currency_paramName"" value=""{inputRequestModel.CurrencyParamName}"" type=""constant""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
