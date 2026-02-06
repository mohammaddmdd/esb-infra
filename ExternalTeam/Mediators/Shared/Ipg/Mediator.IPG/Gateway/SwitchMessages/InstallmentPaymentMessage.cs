using Fanap.IPG.Common;
using Mediator.IPG.Models.InputModels.InstallmentPayment;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class InstallmentPaymentMessage : FinancialMessage
    {
        private decimal _installmentAmount;
        private string _installationNumber;

        public InstallmentPaymentMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.InstallmentPayment;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
                setDate();
            string result = "";
            result += "<?xml version=\"1.0\"?>";
            result += "<command>";
            result += "     <commandID>" + _code + "</commandID>";
            result += "     <referenceNumber>" + _referenceNumber + "</referenceNumber>";
            result += "     <seqCounter>" + _seqCounter + "</seqCounter>";
            result += "     <merchantCode>" + _merchantCode + "</merchantCode>";
            result += "     <terminalCode>" + _terminalCode + "</terminalCode>";
            result += "     <cardNumber>" + _cardNumber + "</cardNumber>";
            result += "     <pin2>" + _pin2 + "</pin2>";
            result += "     <cvv2>" + _cvv2 + "</cvv2>";
            result += "     <expireYear>" + _expireYear + "</expireYear>";
            result += "     <expireMonth>" + _expireMonth + "</expireMonth>";
            result += "     <transactionDate>" + _transactionDate + "</transactionDate>";
            result += "     <IP>" + _ip + "</IP>";
            result += "     <eMail>" + _email + "</eMail>";
            result += "     <terminalType>" + TerminalType + "</terminalType>";
            result += "     <origTerminalType>" + Utility.GetOriginalTerminalType(ModernTerminalType) + "</origTerminalType>";
            result += "     <installationNumber>" + InstallationNumber + "</installationNumber>";
            result += "     <amount>" + InstallmentAmount + "</amount>";
            result += "     <appName>" + AppName + "</appName>";
            result += "     <cardHolderMobileNo>" + CardHolderMobileNo + "</cardHolderMobileNo>";

            result += "</command>";
            base.RefineXML(ref result);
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
            InstallmentPaymentReverse result = new InstallmentPaymentReverse(dispatcherMessage, logger)
            {
                ReferenceNumber = ReferenceNumber,
                OMTransactionDate = TransactionDate,
                OMReferenceNumber = ReferenceNumber,
                OMSeqCounter = SeqCounter,
                CardNumber = CardNumber,
                Track2 = Track2,
                TerminalCode = TerminalCode,
                MerchantCode = MerchantCode,
                ModernTerminalType = ModernTerminalType,

            };
            return result;
        }

        public decimal InstallmentAmount
        {
            get { return _installmentAmount; }
            set { _installmentAmount = value; }
        }
        public string InstallationNumber
        {
            get { return _installationNumber; }
            set { _installationNumber = value; }
        }

        public new string ReferenceNumber
        {
            get { return _referenceNumber; }
            set { _referenceNumber = value; }
        }

        public static InstallmentPaymentMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestInstallmentPayment input)
        {
            var installmentPaymentMsg = new InstallmentPaymentMessage(dispatcherMessage, logger);

            installmentPaymentMsg.CardNumber = input.CardNumber;
            installmentPaymentMsg.IP = input.ClientIP;
            installmentPaymentMsg.Email = input.ClientEmail;
            installmentPaymentMsg.ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((input.Terminal == ModernTerminal.MobileGPRS) || (input.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : input.Terminal;
            installmentPaymentMsg.AppName = input.AppName;
            installmentPaymentMsg.CardHolderMobileNo = input.ClientMobileNumber;
            installmentPaymentMsg.ExpireMonth = input.ExpireMonth;
            installmentPaymentMsg.ExpireYear = input.ExpireYear;
            installmentPaymentMsg.Cvv2 = input.Cvv2;
            installmentPaymentMsg.InstallationNumber = input.InstallationNumber;
            installmentPaymentMsg.InstallmentAmount = input.Amount;
            installmentPaymentMsg.Pin2 = input.Pin2;
            //installmentPaymentMsg.MerchantCode = input.MerchantCode;
            //installmentPaymentMsg.DestCommandID = (int)CommandIdType.InstallmentPayment;
            //installmentPaymentMsg.TerminalCode = input.TerminalCode;
            installmentPaymentMsg.TransactionDate = input.TransactionDate.ToString();
            installmentPaymentMsg.TransactionId = input.TransactionId;
            installmentPaymentMsg.ReferenceNumber = input.ReferenceNumber.ToSafeString();

            return installmentPaymentMsg;
        }

    }
}
