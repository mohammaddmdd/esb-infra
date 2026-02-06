using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class TransferToAccountMessage : FinancialMessage
    {
        private string _destinationCardNum;
        private decimal _payAmount;
        private string _transferFromDesc;
        private string _transferToDesc;

        public TransferToAccountMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.TransferToAccount;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public static TransferToAccountMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestTransferFromCardToAccount inputRequest)
        {
            return new TransferToAccountMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                Cvv2 = inputRequest.Cvv2,
                Pin2 = inputRequest.Pin2,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                Email = inputRequest.ClientEmail,
                IP = inputRequest.ClientIP,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInGetBalance].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                TransactionId = inputRequest.TransactionId,
                PayAmount = inputRequest.Amount,
                TransferFromDesc = inputRequest.TransferFromDesc,
                TransferToDesc = inputRequest.TransferToDesc,
                DestinationCardNum = inputRequest.DesDepositNumber,
            };
        }

        public override string ToXML(bool isForSend)
        {
            var result = string.Empty;

            result += GetCardXMLTags();

            result += "     <destinationCardNum>" + _destinationCardNum + "</destinationCardNum>";
            result += "     <payAmount>" + _payAmount + "</payAmount>";

            if (!(string.IsNullOrEmpty(_transferFromDesc) && string.IsNullOrEmpty(_transferToDesc)))
            {
                result += "     <transferFromDesc>" + _transferFromDesc + "</transferFromDesc>";
                result += "     <transferToDesc>" + _transferToDesc + "</transferToDesc>";
            }

            return ToXMLBase(isForSend, result);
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
            TransferToAccountReverse result = new TransferToAccountReverse(dispatcherMessage, logger)
            {
                ReferenceNumber = ReferenceNumber,
                OMTransactionDate = TransactionDate,
                OMReferenceNumber = ReferenceNumber,
                OMSeqCounter = SeqCounter,
                CardNumber = CardNumber,
                TerminalCode = TerminalCode,
                MerchantCode = MerchantCode,
                ModernTerminalType = ModernTerminalType
            };
            return result;
        }

        public string DestinationCardNum
        {
            get { return _destinationCardNum; }
            set { _destinationCardNum = value; }
        }

        public decimal PayAmount
        {
            get { return _payAmount; }
            set { _payAmount = value; }
        }

        public string TransferFromDesc
        {
            get { return _transferFromDesc; }
            set { _transferFromDesc = value; }
        }

        public string TransferToDesc
        {
            get { return _transferToDesc; }
            set { _transferToDesc = value; }
        }

        public new string ReferenceNumber
        {
            get { return _referenceNumber; }
            set { _referenceNumber = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
