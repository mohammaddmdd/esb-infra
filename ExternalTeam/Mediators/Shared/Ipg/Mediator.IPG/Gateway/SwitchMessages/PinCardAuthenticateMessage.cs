using System.Text;
using IPG.Gateway;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.InputModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IPG.Gateway.SwitchMessages
{
    public class PinCardAuthenticateMessage : FinancialMessage
    {
        protected string _pin1;
        protected new string _terminalCode;

        public PinCardAuthenticateMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
            Code = MessageCode.CardAuthenticate;
            MerchantCode = _myMerchantID;
            TerminalCode = dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
        }

        public override string ToXML(bool isForSend)
        {
            if (isForSend)
                setDate();

            var strXml = @$"<?xml version=""1.0""?>
                       <command>
                            <commandID>{_code}</commandID>
                            <referenceNumber>{_referenceNumber}</referenceNumber>
                            <seqCounter>{_seqCounter}</seqCounter>
                            <merchantCode>{_merchantCode}</merchantCode>
                            <terminalCode>{_terminalCode}</terminalCode>
                            <cardNumber>{_cardNumber}</cardNumber>
                            <pin1>{_pin1}</pin1>
                            <origTerminalType>{Utility.GetOriginalTerminalType(ModernTerminalType)}</origTerminalType>
                            <transactionDate>{_transactionDate}</transactionDate>
                            <IP>{_ip}</IP>
                            <eMail>{_email}</eMail>
                            <terminalType>{TerminalType}</terminalType>
                            <appName>{AppName}</appName>
                            <trk2>{Track2}</trk2>
                      </command>";
            return strXml;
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

        public string Pin1
        {
            get { return _pin1; }
            set { _pin1 = value; }
        }

        public new string TerminalCode
        {
            get { return _terminalCode; }
            set { _terminalCode = value; }
        }
        public static PinCardAuthenticateMessage Create(DispatcherMessage dispatcherMessage, ILogger logger, InputRequestPinCardAuthenticate inputRequest)
        {
            if (inputRequest is null)
                return null;

            var pinCardAuthenticateMsg = new PinCardAuthenticateMessage(dispatcherMessage, logger)
            {
                CardNumber = inputRequest.CardNumber,
                IP = inputRequest.ClientIP,
                Email = inputRequest.ClientEmail,
                ModernTerminalType = (dispatcherMessage.ApiOptions[SettingConst.ChangeMobileGPRSInPayOrder].ToSafeBool() && ((inputRequest.Terminal == ModernTerminal.MobileGPRS) || (inputRequest.Terminal == ModernTerminal.MobileBankGPRS))) ? ModernTerminal.Mobile : inputRequest.Terminal,
                AppName = inputRequest.AppName,
                TransactionDate = inputRequest.TransactionDate.ToString(),
                Pin1 = inputRequest.Pin1,
                Track2 = inputRequest.Track2
            };

            return pinCardAuthenticateMsg;
        }
    }
}
