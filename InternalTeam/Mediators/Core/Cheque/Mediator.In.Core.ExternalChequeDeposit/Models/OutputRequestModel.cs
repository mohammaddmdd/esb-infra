using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ExternalChequeDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                                                <usecase name=""api-external-cheque-deposit"" subsystem=""cheque"" pattern=""api-external-cheque-deposit.txt"">
                                               <request no=""1"">
                                                       <parameter key=""sayadSerialNumber"" value=""{requestModel.SayadId}"" type=""constant""/>
                                                       <parameter key=""chequeNumber"" value=""{requestModel.ChequeNumber}"" type=""constant""/>
                                                       <parameter key=""chequeAmount"" value=""{requestModel.Amount}"" type=""constant""/>
                                                       <parameter key=""chequeDate"" value=""{requestModel.ChequeDate}"" type=""constant""/>
                                                       <parameter key=""chequeTypeCode"" value=""{requestModel.ChequeType}"" type=""constant""/>
                                                       <parameter key=""chequeMediaTypeCode"" value=""{requestModel.ChequeMedia}"" type=""constant""/>
                                                       <parameter key=""canBouncedCheque"" value=""{requestModel.CanBouncedCheque}"" type=""constant""/>
                                                       <parameter key=""isChequeSigned"" value=""{requestModel.IsChequeSigned}"" type=""constant""/>
                                                       <parameter key=""isCreditInstitutionCheque"" value=""{requestModel.IsCreditInstitutionCheque}"" type=""constant""/>
                                                       <parameter key=""isSingleCheque"" value=""{requestModel.IsSingleCheque}"" type=""constant""/>
                                                       <parameter key=""transactionCauseTypeCode"" value=""{requestModel.TransactionCauseTypeCode}"" type=""constant""/>
                                                       <parameter key=""ownerTypeCode"" value=""{requestModel.OwnerTypeCode}"" type=""constant""/>
                                                       <parameter key=""ownerNationalityCode"" value=""{requestModel.OwnerNationalityCode}"" type=""constant""/>
                                                       <parameter key=""ownerName"" value=""{requestModel.OwnerName}"" type=""constant""/>
                                                       <parameter key=""ownerIban"" value=""{requestModel.OwnerIban}"" type=""constant""/>
                                                       <parameter key=""ownerBranchCode"" value=""{requestModel.OwnerBranchCode}"" type=""constant""/>
                                                       <parameter key=""ownerBranchCounterCode"" value=""{requestModel.OwnerBranchCounterCode}"" type=""constant""/>
                                                       <parameter key=""ownerBankCode"" value=""{requestModel.OwnerBankCode}"" type=""constant""/>
                                                       <parameter key=""ownerIdentifierCode"" value=""{requestModel.OwnerIdentifierCode}"" type=""constant""/>
                                                       <parameter key=""ownerShahabCode"" value=""{requestModel.OwnerShahabCode}"" type=""constant""/>
                                                       <parameter key=""isGovernmentChequeAcquire"" value=""{requestModel.IsGovernmentChequeAcquire}"" type=""constant""/>
                                                       <parameter key=""acquireIban"" value=""{requestModel.AcquireIban}"" type=""constant""/>
                                                       <parameter key=""acquireDepositNumber"" value=""{requestModel.AcquireDepositNumber}"" type=""constant""/>
                                                       <parameter key=""acquireTransferMoneyBillNo"" value=""{requestModel.AcquireTransferMoney}"" type=""constant""/>
                                                       <parameter key=""acquirePaymentCode"" value=""{requestModel.AcquirePaymentCode}"" type=""constant""/>
                                                        <parameter key=""carrierNationalCode"" value=""{requestModel.CarrierNationalCode}"" type=""constant""/>
                                                       <parameter key=""carrierNationalityCode"" value=""{requestModel.CarrierNationality}"" type=""constant""/>
                                                       <parameter key=""carrierLastName"" value=""{requestModel.CarrierLastName}"" type=""constant""/>
                                                       <parameter key=""carrierName"" value=""{requestModel.CarrierName}"" type=""constant""/>
                                                       <parameter key=""rearImage"" value=""{requestModel.RearImage}"" type=""constant""/>
                                                       <parameter key=""frontImage"" value=""{requestModel.FrontImage}"" type=""constant""/>
                                                       <parameter key=""acquireInfos"" value=""{MakeAcquireInfos(requestModel.Acquires)}"" type=""constant""/>
                                                       <parameter key=""acquireBranchCode"" value=""{requestModel.AcquireBranchCode}"" type=""constant""/>
                                                       <parameter key=""acquireDigitalIban"" value=""{requestModel.AcquireDigitalIban}"" type=""constant""/>
                                                       <parameter key=""withCommission"" value=""{requestModel.WithCommission}"" type=""constant""/>
                                                       <parameter key=""acquireTMBNoWithdrawal"" value=""{requestModel.AcquireTMBNoWithdrawal}"" type=""constant""/>
                                                </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

        private static string MakeAcquireInfos(List<Acquire> acquires)
        {
            return acquires.Select(x => new
            {
                real = x?.RealCustomer,
                title = string.IsNullOrEmpty(x?.Name) ? string.Empty : x?.Name,
                nationalityCode = x?.NationalityCode,
                identifier = x?.NationalCode,
                shahabServiceCode =string.IsNullOrEmpty(x?.ShahabCode)?string.Empty: x?.ShahabCode
            }).ToList().ToJson().Replace('"', '\'');
        }
    }
}


