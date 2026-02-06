using System;
using System.Text;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace IPG.Gateway.SwitchMessages
{
    public class BillPaymentMessage : FinancialMessage
    {
        private string _paymentIdentification;
        private string _billIdentification;
        private decimal? _amount;
        private string _bankId;

        public BillPaymentMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.BillPayment;
            MerchantCode = _myMerchantID;
            TerminalCode = _myTerminalID;
        }

        public static BillPaymentMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestBillPayment inputRequest, string changeMobileGPRSInPayOrder)
        {
            var billPayment = new BillPaymentMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (changeMobileGPRSInPayOrder.ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                CardHolderMobileNo = inputRequest.ClientMobileNumber,
                ExpireMonth = inputRequest.ExpireMonth,
                ExpireYear = inputRequest.ExpireYear,
                Cvv2 = inputRequest.Cvv2,
                Amount = inputRequest.Amount,
                Pin2 = inputRequest.Pin2,
                TransactionDate = inputRequest.TransactionDate.ToString("yyyy/MM/dd HH:mm:ss"),
                TransactionId = inputRequest.TransactionId,
                BillIdentification = inputRequest.BillIdentification,
                PaymentIdentification = inputRequest.PaymentIdentification,
                Track2 = inputRequest.Track2,
                PinBlock = inputRequest.PinBlock
            };

            return billPayment;
        }

        public override string ToXML(bool isForSend)
        {
            var result = new StringBuilder();

            if (!string.IsNullOrEmpty(_track2) && !string.IsNullOrEmpty(_pinBlock))
            {
                result.Append("     <pin1>" + _pinBlock + "</pin1>");
                result.Append("     <trk2>" + _track2 + "</trk2>");
            }
            else
                result.Append(GetCardXMLTags());

            result.Append("     <billIdentificationNum>" + _billIdentification + "</billIdentificationNum>");
            result.Append("     <paymentIdentificationNum>" + _paymentIdentification + "</paymentIdentificationNum>");
            result.Append("     <amount>" + _amount + "</amount>");

            if (dispatcherMessage.ApiOptions[SettingConst.SendDestCommandIDToSW].ToSafeBool() && _destCommandID.ToSafeInt() != 0)
                result.Append("     <destCommandID>" + _destCommandID + "</destCommandID>");

            bool wasSetManually = !string.IsNullOrEmpty(TransactionDate) && SeqCounter != 0;
            return ToXMLBase(isForSend, result.ToString(), wasSetManually);
        }

        public override string ToISO(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override string ToIFX(bool isForSend)
        {
            throw new NotImplementedException();
        }

        public override ReverseMessage ToReverseMSG()
        {
            BillPaymentReverse result = new BillPaymentReverse(dispatcherMessage, logger)
            {
                ReferenceNumber = ReferenceNumber,
                OMTransactionDate = TransactionDate,
                OMReferenceNumber = ReferenceNumber,
                OMSeqCounter = SeqCounter,
                CardNumber = CardNumber,
                TerminalCode = TerminalCode,
                MerchantCode = MerchantCode,
                ModernTerminalType = ModernTerminalType,
                DestCommandID = DestCommandID
            };
            return result;
        }

        public string PaymentIdentification
        {
            get { return _paymentIdentification; }
            set { _paymentIdentification = value; }
        }

        public string BillIdentification
        {
            get { return _billIdentification; }
            set { _billIdentification = value; }
        }

        public decimal? Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public string BankId
        {
            get { return _bankId; }
            set { _bankId = value; }
        }

        public override string ToString()
        {
            return ToXML();
        }
    }
}
