using Mediator.In.Core.TransferSayadCheque.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.In.Core.TransferSayadCheque.Models
{
    public class OutputRequestModel
    {
        public static string GenerateXmlRequest(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            if (dispatcherMessage.ApiOptions["BankName"].ToLower() == "pasargad" && Validators.IsPodIban(requestModel.AcquireIban, dispatcherMessage.ApiOptions["PodIbanPattern"]))
                requestModel.AcquireDepositNumber = dispatcherMessage.ApiOptions["AcquireDepositNumber"];


            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list>
                                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                                <usecase name=""api-our-cheque-deposit"" subsystem=""cheque"" pattern=""api-our-cheque-deposit.txt"">
                                               <request no=""1"">
                                                       <parameter key=""sayadSerialNumber"" value=""{requestModel.SayadId}"" type=""constant""/>
                                                       <parameter key=""chequeNumber"" value=""{requestModel.ChequeNumber}"" type=""constant""/>
                                                       <parameter key=""chequeAmount"" value=""{requestModel.Amount}"" type=""constant""/>
                                                       <parameter key=""chequeDate"" value=""{requestModel.ChequeDate}"" type=""constant""/>
                                                       <parameter key=""chequeTypeCode"" value=""{requestModel.ChequeType}"" type=""constant""/>
                                                       <parameter key=""chequeMediaTypeCode"" value=""{requestModel.ChequeMedia}"" type=""constant""/>
                                                       <parameter key=""acquireDigitalIban"" value=""{requestModel.AcquireIban}"" type=""constant""/>
                                                       <parameter key=""acquireDepositNumber"" value=""{requestModel.AcquireDepositNumber}"" type=""constant""/>
                                                       <parameter key=""acquireTransferMoneyBillNo"" value=""{requestModel.AcquireTransferMoney}"" type=""constant""/>
                                                       <parameter key=""carrierNationalCode"" value=""{requestModel.CarrierNationalCode}"" type=""constant""/>
                                                       <parameter key=""carrierNationalityCode"" value=""{requestModel.CarrierNationality}"" type=""constant""/>
                                                       <parameter key=""carrierLastName"" value=""{requestModel.CarrierLastName}"" type=""constant""/>
                                                       <parameter key=""carrierName"" value=""{requestModel.CarrierName}"" type=""constant""/>
                                                       <parameter key=""rearImage"" value=""{requestModel.RearImage}"" type=""constant""/>
                                                       <parameter key=""frontImage"" value=""{requestModel.FrontImage}"" type=""constant""/>
                                                       <parameter key=""acquireInfos"" value=""{Validators.MakeAcquireInfos(requestModel.Acquires)}"" type=""constant""/>
                                                       <parameter key=""acquireBranchCode"" value=""{requestModel.AcquireBranchCode}"" type=""constant""/>
                                                       <parameter key=""canBouncedCheque"" value=""{requestModel.CanBouncedCheque}"" type=""constant""/>
                                                       <parameter key=""isChequeSigned"" value=""{requestModel.IsChequeSigned}"" type=""constant""/>
                                                       <parameter key=""transactionCauseTypeCode"" value=""{requestModel.TransactionCauseTypeCode}"" type=""constant""/>
                                                </request>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

    }
}
