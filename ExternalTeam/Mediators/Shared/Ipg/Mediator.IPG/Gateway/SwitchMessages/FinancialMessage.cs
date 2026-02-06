using System;
using System.Linq;
using System.Text;
using System.Xml;
using Fanap.IPG.Common;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace IPG.Gateway.SwitchMessages
{
    public abstract class FinancialMessage : RequestMessage
    {
        protected string _pin2;
        protected string _cvv2;
        protected string _expireMonth;
        protected string _expireYear;
        protected string _pinBlock;
        protected string _appName;

        public FinancialMessage(DispatcherMessage _dispatcherMessage, ILogger _logger) : base(_dispatcherMessage, _logger)
        {
        }
              
        #region Props
       
        public string PinBlock
        {
            get { return _pinBlock; }
            set { _pinBlock = value; }
        }

        public string Pin2
        {
            get { return _pin2; }
            set { _pin2 = value; }
        }

        public string Cvv2
        {
            get { return _cvv2; }
            set { _cvv2 = value; }
        }

        public string ExpireMonth
        {
            get { return _expireMonth; }
            set { _expireMonth = value; }
        }

        public string ExpireYear
        {
            get { return _expireYear; }
            set { _expireYear = value; }
        }

        public string AppName
        {
            get { return _appName; }
            set { _appName = value; }
        }

        #endregion

        #region Methods

        public abstract ReverseMessage ToReverseMSG();

        public new string ToXML()
        {
            return ToCorrectString(a => ToXML(false));
        }

        public new string ToISO()
        {
            return ToCorrectString(a => ToISO(false));
        }

        public new string ToIFX()
        {
            return ToCorrectString(a => ToISO(false));
        }

        private string ToCorrectString(Func<bool, string> baseMethod)
        {
            string pinBlockTemp = "";
            string track2Temp = "";
            string pin2Temp = _pin2;
            string cvv2Temp = _cvv2;
            string expYearTemp = _expireYear;
            string expMonthTemp = _expireMonth;
            string cardNumberTemp = _cardNumber;
            string destinationCardNumTemp = "";
            string newPinTemp = (this as Pin1ChangeWithPhysicalCardMessage)?.NewPin; ;
            destinationCardNumTemp = SetDestinationCardNumTemp();

            _pin2 = "?";
            _cvv2 = "?";
            _expireYear = "?";
            _expireMonth = "?";
            _cardNumber = _cardNumber.ToCardNumDisplayFormat();

            if (this is Pin1ChangeWithPhysicalCardMessage)
                ((Pin1ChangeWithPhysicalCardMessage)this).NewPin = "?";

            if (!string.IsNullOrEmpty(_pinBlock) && !string.IsNullOrEmpty(_track2))
            {
                pinBlockTemp = _pinBlock;
                _pinBlock = "?";
                track2Temp = _track2;
                _track2 = "?";
            }

            string result = baseMethod(false);

            _pin2 = pin2Temp;
            _cvv2 = cvv2Temp;
            _expireYear = expYearTemp;
            _expireMonth = expMonthTemp;
            _cardNumber = cardNumberTemp;

            if (this is CardInformationMessage)
                ((CardInformationMessage)this).DestinationCardNum = destinationCardNumTemp;
            else if (this is AccountInformationMessage)
                ((AccountInformationMessage)this).DestinationAccNum = destinationCardNumTemp;
            else if (this is PayOrderMessage)
                ((PayOrderMessage)this).DestinationCardNum = destinationCardNumTemp;
            else if (this is TransferToAccountMessage)
                ((TransferToAccountMessage)this).DestinationCardNum = destinationCardNumTemp;
            else if (this is Pin1ChangeWithPhysicalCardMessage)
                ((Pin1ChangeWithPhysicalCardMessage)this).NewPin = newPinTemp;

            if (!string.IsNullOrEmpty(_pinBlock) && !string.IsNullOrEmpty(_track2))
            {
                _pinBlock = pinBlockTemp;
                _track2 = track2Temp;
            }
            return result;
        }

        private string SetDestinationCardNumTemp()
        {
            string destinationCardNumTemp = "";
            if (this is CardInformationMessage message)
            {
                destinationCardNumTemp = (this as CardInformationMessage)?.DestinationCardNum;
                message.DestinationCardNum = destinationCardNumTemp.ToCardNumDisplayFormat();
            }
            else if (this is AccountInformationMessage)
            {
                destinationCardNumTemp = (this as AccountInformationMessage)?.DestinationAccNum;
                ((AccountInformationMessage)this).DestinationAccNum = destinationCardNumTemp.ToAccountNumDisplayFormat();
            }
            else if (this is PayOrderMessage)
            {
                destinationCardNumTemp = (this as PayOrderMessage)?.DestinationCardNum;
                ((PayOrderMessage)this).DestinationCardNum = destinationCardNumTemp.ToCardNumDisplayFormat();
            }
            else if (this is TransferToAccountMessage)
            {
                destinationCardNumTemp = (this as TransferToAccountMessage)?.DestinationCardNum;
                ((TransferToAccountMessage)this).DestinationCardNum = destinationCardNumTemp.ToAccountNumDisplayFormat();
            }

            return destinationCardNumTemp;
        }

        protected new void RefineXML(ref string xml)
        {
            if (dispatcherMessage.ApiOptions[SettingConst.DontSendCardDetailSwTerminals]
                .ToSafeString()
                .SplitString(",")
                .All(a => !string.Equals(a, ((SwitchTerminalType)TerminalType).ToString(), StringComparison.CurrentCultureIgnoreCase)))
                return;

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);
            var node = xmlDoc.GetElementsByTagName("cvv2")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            node = xmlDoc.GetElementsByTagName("expireYear")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            node = xmlDoc.GetElementsByTagName("expireMonth")[0];
            if (node != null)
                node.ParentNode.RemoveChild(node);
            xml = xmlDoc.InnerXml;
        }

        public string ToXMLBase(bool isForSend, string extraFields = "", bool wasSetManually = false)
        {
            if (isForSend && !wasSetManually)
                setDate();

            var sb = new StringBuilder();
            sb.Append($"<?xml version=\"1.0\"?>");
            sb.Append("<command>");
            sb.Append($"<commandID>{_code}</commandID>");
            sb.Append($"<seqCounter>{_seqCounter}</seqCounter>");
            sb.Append($"<merchantCode>{_merchantCode}</merchantCode>");
            sb.Append($"<terminalCode>{_terminalCode}</terminalCode>");
            sb.Append($"<transactionDate>{_transactionDate}</transactionDate>");
            sb.Append($"<IP>{_ip}</IP>");
            sb.Append($"<eMail>{_email}</eMail>");
            sb.Append($"<terminalType>{TerminalType}</terminalType>");
            sb.Append($"<origTerminalType>{Utility.GetOriginalTerminalType(ModernTerminalType)}</origTerminalType>");

            if (!string.IsNullOrWhiteSpace(extraFields))
            {
                if (!extraFields.Contains("<referenceNumber>", StringComparison.OrdinalIgnoreCase))
                    sb.Append($"<referenceNumber>{_referenceNumber}</referenceNumber>");
            }
            else
                sb.Append($"<referenceNumber>{_referenceNumber}</referenceNumber>");


            if (dispatcherMessage.ApiOptions[SettingConst.AppNameEnabled].ToSafeBool() && !string.IsNullOrWhiteSpace(_appName))
                sb.Append($"<appName>{_appName}</appName>");

            // even if it is empty we will pass its empty tag and note that even a number with 10 zero is also accepted and passed
            if (dispatcherMessage.ApiOptions[SettingConst.PhoneNumberForMessagesEnabled].ToSafeBool())
            {
                if (string.IsNullOrWhiteSpace(_cardHolderMobileNo))
                    sb.Append("<cardHolderMobileNo></cardHolderMobileNo>");
                else
                {
                    _cardHolderMobileNo = _cardHolderMobileNo.CorrectMobileNumberFormat();
                    if (!_cardHolderMobileNo.IsPhoneNumberValid())
                        sb.Append("<cardHolderMobileNo></cardHolderMobileNo>");
                    else
                        sb.Append($"<cardHolderMobileNo>{_cardHolderMobileNo}</cardHolderMobileNo>");
                }
            }
            sb.Append(extraFields);
            sb.Append("</command>");

            var result = sb.ToString();
            base.RefineXML(ref result);
            
            return result;
        }

        public string GetCardXMLTags()
        {
            var result = new StringBuilder();
            result.Append($"<cardNumber>{_cardNumber}</cardNumber>");
            result.Append($"<pin2>{_pin2}</pin2>");
            result.Append($"<cvv2>{_cvv2}</cvv2>");
            result.Append($"<expireYear>{_expireYear}</expireYear>");
            result.Append($"<expireMonth>{_expireMonth}</expireMonth>");
            return result.ToString();
        }

        #endregion
    }
}
