using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.SearchCheque.Models
{
    public class OutputRequestModel
    {
        public static string CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;
            var userName = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
            var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
            var branch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
                             <list>
                             <usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                             <usecase usePattern=""true"" pattern=""search-cheque.txt"" subsystem=""deposit"" name=""CHEQUE-STATUS"">
                              <request no=""1""> 
                             <parameter key=""issuableCheque"" value=""{requestItem.IssuableCheque}"" type=""constant""/>
                            </request>
                             <request no=""2""> 
                             <parameter key=""chequeBookId"" value=""{requestItem.ChequeBookId}"" type=""constant""/>
                             <parameter key=""issuableCheque"" value=""{requestItem.IssuableCheque}"" type=""constant""/>
                             <parameter key=""fromChequeDepositDate"" value=""{requestItem.FromChequeDepositDate}"" type=""constant""/> 
                             <parameter key=""toChequeDepositDate"" value=""{requestItem.ToChequeDepositDate}"" type=""constant""/> 
                             <parameter key=""fromChequeDate"" value=""{requestItem.FromChequeDepositDate}"" type=""constant""/> 
                             <parameter key=""toChequeDate"" value=""{requestItem.ToChequeDate}"" type=""constant""/>
                             <parameter key=""issuerBankId"" value=""{requestItem.IssuerBankId}"" type=""constant""/> 
                             <parameter key=""minChequeAmount"" value=""{requestItem.MinChequeAmount}"" type=""constant""/>
                             <parameter key=""maxChequeAmount"" value=""{requestItem.MaxChequeAmount}"" type=""constant""/> 
                             <parameter key=""chequeNumber"" value=""{requestItem.ChequeNumber}"" type=""constant""/>  
                             <parameter key=""firstResult"" value=""{requestItem.FirstResult}"" type=""constant""/>      
                             <parameter key=""maxResult"" value=""{requestItem.MaxResult}"" type=""constant""/>   
                             <parameter key=""committedDepositNumber"" value=""{requestItem.CommittedDepositNumber}"" type=""constant""/>   
                             <parameter key=""payeeDepositNumber"" value=""{requestItem.PayeeDepositNumber}"" type=""constant""/>    
                             <parameter key=""chequeStateId"" value=""{requestItem.ChequeStateId}"" type=""constant""/>   
                             <parameter key=""currencyId"" value=""{requestItem.CurrencyId}"" type=""constant""/>
                             <parameter key=""sayadSerialNumber"" value=""{requestItem.SayadSerialNumber.ToSafeString()}"" type=""constant""/> 
                             <parameter key=""issuerBranchCode"" value=""{requestItem.IssuerBranchCode.ToSafeString()}"" type=""constant""/>
                             <parameter key=""blocked"" value=""{requestItem.Blocked.ToSafeString() ?? ""}"" type=""constant""/>
                             <parameter key=""issuableMICR"" value=""{requestItem.IssuableMICR.ToSafeString() ?? ""}"" type=""constant""/>
                             <parameter key=""availableInCurrentBranch"" value=""{requestItem.AvailableInCurrentBranch.ToSafeString() ?? ""}"" type=""constant""/>
                             <parameter key=""resolvedNegative"" value=""{requestItem.ResolvedNegative}"" type=""constant""/>
                             <parameter key=""chequeType"" value=""{requestItem.ChequeType}"" type=""constant""/>
                             </request>   
                             </usecase> 
                             </usecases>
                             </list>";
        }

    }
}
