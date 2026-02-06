using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.IPG.Models.InputModels;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Shareds;
using SharedLibrary_Temp;
using Fanap.IPG.Common;
using System.Text;

namespace IPG.Gateway.SwitchMessages
{
    public class PayOrderMessage : FinancialMessage
    {
        private string _destinationCardNum;
        private string _authorizeRefNumber;
        private decimal _payAmount;
        private string _transferFromDesc;
        private string _transferToDesc;
        private string _subAccFrom;
        private string _shetabData;

        public PayOrderMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.PayOrder;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public PayOrderMessage(MessageCode code, DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = code;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;

        }

        public static PayOrderMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestTransferCardToCard inputRequest)
        {
            return new PayOrderMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.SourceCardNumber,
                Cvv2 = inputRequest.Cvv2,
                Pin2 = inputRequest.Pin2,
                ExpireMonth = inputRequest.ExpireMonth.ToSafeString(),
                ExpireYear = inputRequest.ExpireYear.ToSafeString(),
                DestinationCardNum = inputRequest.DestinationCardNumber,
                PayAmount = inputRequest.Amount,
                TransferFromDesc = inputRequest.TransferFromDesc,
                TransferToDesc = inputRequest.TransferToDesc,
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                SubAccFrom = inputRequest.SubAccFrom,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                Track2 = inputRequest.Track2,
                Pin1 = inputRequest.Pin1,
                ReferenceNumber = inputRequest.AuthorizeRefNumber,
            };
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(_track2) && !string.IsNullOrWhiteSpace(_pin1))
            {
                result.Append($"     <pin1>{_pin1}</pin1>");
                result.Append($"     <trk2>{_track2}</trk2>");
                result.Append($"     <cardNumber>{_cardNumber}</cardNumber>");
            }
            else
                result.Append(GetCardXMLTags());

            result.Append($"     <destinationCardNum>{_destinationCardNum}</destinationCardNum>");
            result.Append($"     <payAmount>{_payAmount}</payAmount>");
            result.Append($"     <referenceNumber>{_authorizeRefNumber}</referenceNumber>");

            if (!(string.IsNullOrWhiteSpace(_transferFromDesc) && string.IsNullOrWhiteSpace(_transferToDesc)))
            {
                result.Append($"     <transferFromDesc>{_transferFromDesc}</transferFromDesc>");
                result.Append($"     <transferToDesc>{_transferToDesc}</transferToDesc>");
            }

            if (!string.IsNullOrWhiteSpace(_subAccFrom))
                result.Append($"     <subAccFrom>{_subAccFrom}</subAccFrom>");

            if (!string.IsNullOrWhiteSpace(_shetabData))
                result.Append($"     <shetabData>{_shetabData}</shetabData>");

            return ToXMLBase(isForSend, result.ToString(), !string.IsNullOrWhiteSpace(TransactionDate) && SeqCounter != 0);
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
            PayOrderReverse result = new PayOrderReverse(dispatcherMessage, logger)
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

        public new string ReferenceNumber
        {
            get { return _authorizeRefNumber; }
            set { _authorizeRefNumber = value; }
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

        public string SubAccFrom
        {
            get { return _subAccFrom; }
            set { _subAccFrom = value; }
        }
        
        public string ShetabData
        {
            get { return _shetabData; }
            set { _shetabData = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
