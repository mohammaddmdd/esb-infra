using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.IPG.Models.InputModels.InstallmentPayment;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentPaymentConfirmationMessage : FinancialMessage
    {
        private decimal _installmentPaymentAmount;
        private string _installationNumber;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">Confirmation Or  Installment</param>
        public InstallmentPaymentConfirmationMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.InstallmentConfirmation;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public static InstallmentPaymentConfirmationMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestInstallmentPaymentConfirmation inputRequest)
        {
            return new InstallmentPaymentConfirmationMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                Amount = inputRequest.Amount,
                InstallationNumber = inputRequest.InstallationNumber,
                //MerchantCode = inputRequest.MerchantCode,
               // TerminalCode = inputRequest.TerminalCode,
                //DestCommandID = (int)TransactionKind.InstallmentPaymentConfirmation,
                TransactionId = inputRequest.TransactionId,
                TransactionDate = inputRequest.TransactionDate.ToString(),
            };
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
            {
                setDate();
                //_seqCounter = CacheManagerSeqCounter.Next();//GetNextSeqNumber();//Redis Change
            }
            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <IP>" + _ip + "</IP>";
            result += "     <eMail>" + _email + "</eMail>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <installationNumber>" + InstallationNumber + "</installationNumber>";
            result += "     <amount>" + Amount + "</amount>";
            result += "     <appName>" + AppName + "</appName>";
            result += "     <cardHolderMobileNo>" + CardHolderMobileNo + "</cardHolderMobileNo>";

            result += "</command>";

            return result;
        }

        public override string ToISO(bool isForSend)
        {
            throw new System.NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new System.NotImplementedException();
        }

        public override ReverseMessage ToReverseMSG()
        {
            throw new System.NotImplementedException();
        }

        public decimal Amount
        {
            get { return _installmentPaymentAmount; }
            set { _installmentPaymentAmount = value; }
        }

        public string InstallationNumber
        {
            get { return _installationNumber; }
            set { _installationNumber = value; }
        }
    }
}