using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.Sinap.InsertDailySituation.Models;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3268
namespace Mediator.Sinap.InsertDailySituation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            //if (IsBadRequest(requestModel))
            //    throw new MediatorException("اطلاعات ورودي اشتباه مي باشد.", 1038);

            string requestXml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:dail=""http://schemas.datacontract.org/2004/07/DailySituationServiceLibrary.Model"">
                                   <soapenv:Body>
                                      <tem:Insert>        
                                         <tem:dailySituation>          
                                            <dail:ATMBackupList>               
                                                {CreateAtmBackupList(requestModel)}
                                            </dail:ATMBackupList>           
                                            <dail:BankNoteTahtast>{requestModel?.BankNoteTahtast}</dail:BankNoteTahtast>           
                                            <dail:BranchCode>{requestModel?.BranchCode}</dail:BranchCode>           
                                            <dail:CashPayment>{requestModel?.CashPayment}</dail:CashPayment>           
                                            <dail:CashReception>{requestModel?.CashReception}</dail:CashReception>           
                                            <dail:CoinTahdast>{requestModel?.CoinTahdast}</dail:CoinTahdast>           
                                            <dail:DailySituationDetailsList>               
                                               {CreateDailySituationDetails(requestModel)}
                                            </dail:DailySituationDetailsList>           
                                            <dail:EndSituation>{requestModel?.EndSituation}</dail:EndSituation>           
                                            <dail:FirstSituation>{requestModel?.FirstSituation}</dail:FirstSituation>           
                                            <dail:FunctionDate>{requestModel?.FunctionDate}</dail:FunctionDate>           
                                            <dail:MoneyDispatcher_PayList>               
                                                {CreateMoneyPayList(requestModel)}
                                            </dail:MoneyDispatcher_PayList>           
                                            <dail:MoneyDispatcher_ReceivesList>               
                                                {CreateMoneyReceive(requestModel)}
                                            </dail:MoneyDispatcher_ReceivesList>
                                         </tem:dailySituation>
                                      </tem:Insert>
                                   </soapenv:Body>
                                </soapenv:Envelope>";
            var basicAuthPattern = SystemSettings.RequestManagerOptions.MediatorOptions["SinapUserName"] + ":" +
                                         SystemSettings.RequestManagerOptions.MediatorOptions["SinapUserPassword"];
            dispatcherMessage.RequestHeaders.Add("Authorization", new[] { "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(basicAuthPattern)) });
            dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { "http://tempuri.org/IDailySituationService/Insert" });

            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(requestXml);
            dispatcherMessage.ContentType = "text/xml;charset=utf-8";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {            
            try
            {
                Message message;
                Result result;

                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                {
                    message = await requestManager.GetResultMessageByRsCode(1066);
                    result = Result.Set(message);
                }
                else
                {
                    var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>();

                    if (response is Envelope castmodel)
                    {
                        if (!string.IsNullOrWhiteSpace(castmodel?.Body?.InsertResponse?.InsertResult))
                        {
                            message = await requestManager.GetResultMessageByRsCode(1);

                            result = Result.Set(message, response.Body.InsertResponse.InsertResult, null);                            
                        }
                        else
                        {                            
                            message = await requestManager.GetResultMessageByRsCode(1066);
                            result = Result.Set(message, null, response?.Body?.Fault?.detail?.SinapException);
                        }
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1066);
                        result = Result.Set(message);
                    }
                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Private Methods
                
        private bool IsBadRequest(RequestModel model)
        {
            if (model.BranchCode.Length != 7)
                return true;
            if (model.CashPayment.ToString().Length > 15)
                return true;
            if (model.CashReception.ToString().Length > 15)
                return true;
            if (model.FirstSituation.ToString().Length > 14)
                return true;
            if (model.EndSituation.ToString().Length > 14)
                return true;
            if (model.BankNoteTahtast.ToString().Length > 8)
                return true;
            if (model.CoinTahdast.ToString().Length > 14)
                return true;
            if (model.FunctionDate.Length != 10 || !model.FunctionDate.IsPersianDateValid())
                return true;

            var moneyUnitList = new[] { "B100r", "B200r", "B500r", "B1Kr", "B2kr", "B5kr", "B10Kr", "B20Kr", "B50Kr", "B100Kr", "B500Kr", "B1Mr", "CoinSum" };
            var moneyStatusList = new[] { "Usable", "Overused", "Useless", "Incomplete" };

            bool flag = false;
            if (model.DailySituationDetailsList != null && model.DailySituationDetailsList.Any())
                flag = model.DailySituationDetailsList.Any(m =>
                        m.Piece >= 100
                     || m.Packet.ToSafeString().Length > 6
                     || m.Amount.ToSafeString().Length > 8
                     || !moneyUnitList.Contains(m.MoneyUnit)
                     || !moneyStatusList.Contains(m.MoneyStatus)
                     || (m.MoneyStatus == "Incomplete" && m.Amount == 0)
                );

            if (!flag && model.ATMBackupList != null && model.ATMBackupList.Any())
                flag = model.ATMBackupList.Any(m => m.Piece.ToSafeString().Length > 6 || (!string.IsNullOrWhiteSpace(m.MoneyUnit) && !moneyUnitList.Contains(m.MoneyUnit)));

            if (!flag && model.MoneyDispatcherPayList != null && model.MoneyDispatcherPayList.Any())
                flag = model.MoneyDispatcherPayList.Any(m => m.Piece.ToSafeString().Length > 7 || (!string.IsNullOrWhiteSpace(m.MoneyUnit) && !moneyUnitList.Contains(m.MoneyUnit)));

            if (!flag && model.MoneyDispatcherReceivesList != null && model.MoneyDispatcherReceivesList.Any())
                flag = model.MoneyDispatcherReceivesList.Any(m => m.Piece.ToSafeString().Length > 7 || (!string.IsNullOrWhiteSpace(m.MoneyUnit) && !moneyUnitList.Contains(m.MoneyUnit)));

            return flag;
        }

        private string CreateAtmBackupList(RequestModel model)
        {
            var sb = new StringBuilder();
            model?.ATMBackupList?.ForEach(m => sb.Append(
                $@"<dail:ATMBackup>
                    <dail:MoneyUnit>{m?.MoneyUnit?.ToSafeString()}</dail:MoneyUnit>
                    <dail:Piece>{m?.Piece}</dail:Piece>
                  </dail:ATMBackup>"
                ));
            return sb.ToString();
        }

        private string CreateDailySituationDetails(RequestModel model)
        {
            var sb = new StringBuilder();
            model?.DailySituationDetailsList?.ForEach(m => sb.Append(
                    $@"<dail:DailySituationDetails>
                          <dail:Amount>{m?.Amount}</dail:Amount>
                          <dail:MoneyStatus>{m?.MoneyStatus?.ToSafeString()}</dail:MoneyStatus>
                          <dail:MoneyUnit>{m?.MoneyUnit?.ToSafeString()}</dail:MoneyUnit>
                          <dail:Packet>{m?.Packet}</dail:Packet>
                          <dail:Piece>{m?.Piece}</dail:Piece>    
                      </dail:DailySituationDetails>"
                ));
            return sb.ToString();
        }

        private string CreateMoneyPayList(RequestModel model)
        {
            var sb = new StringBuilder();
            model?.MoneyDispatcherPayList?.ForEach(m => sb.Append(
                $@"<dail:MoneyDispatcher_Pay>
                     <dail:MoneyUnit>{m?.MoneyUnit?.ToSafeString()}</dail:MoneyUnit>
                     <dail:Piece>{m?.Piece}</dail:Piece>
                   </dail:MoneyDispatcher_Pay>"
            ));
            return sb.ToString();
        }

        private string CreateMoneyReceive(RequestModel model)
        {
            var sb = new StringBuilder();
            model?.MoneyDispatcherReceivesList?.ForEach(m => sb.Append(
                $@"<dail:MoneyDispatcher_Receive>
                     <dail:MoneyUnit>{m?.MoneyUnit?.ToSafeString()}</dail:MoneyUnit>
                     <dail:Piece>{m?.Piece}</dail:Piece>
                   </dail:MoneyDispatcher_Receive>"
            ));
            return sb.ToString();
        }

        #endregion
    }
}
