using System;
using System.Linq;
using System.Xml;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net.NetworkInformation;

namespace IPG.Gateway.SwitchMessages
{
    public abstract class RequestMessage
    {
        #region LocalProps

        protected static string _myTerminalID;
        protected static string _myMerchantID;
        protected int _code;
        protected string _referenceNumber;
        protected string _transactionDate;
        protected long _seqCounter;
        protected string _merchantCode;
        protected string _terminalCode;
        protected string _cardNumber;
        protected string _track2;
        protected string _pin1;
        protected string _ip;
        protected string _email;
        protected ModernTerminal _modernTerminalType;
        protected bool _isReversible;
        protected int _destCommandID;
        protected string _cardHolderMobileNo;
        protected ILogger logger;
        protected DispatcherMessage dispatcherMessage;
        protected IRequestManager requestManager;
        protected IBackendCacheService cacheServic;
        protected string _transactionId;
        protected string _appName;        

        private static readonly object _lock = new object();
        private static readonly Random _rand = new Random();
        private static int _currentValue;
        private const int MaxValue = 999999;

        #endregion

        protected RequestMessage(DispatcherMessage _dispatcherMessage, ILogger _logger)
        {
            _currentValue = _rand.Next(10000, 999999);
            _referenceNumber = GetNextReferenceNumber().ToSafeString();
            _seqCounter = GetNextSeqNumber();
            _isReversible = true;
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            _myTerminalID = dispatcherMessage.ApiOptions[SettingConst.MyTerminalID];
            _myMerchantID = dispatcherMessage.ApiOptions[SettingConst.MyMerchantID];
        }

        #region Props

        public MessageCode Code
        {
            get { return (MessageCode)_code; }
            protected set { _code = (int)value; }
        }

        public string ReferenceNumber
        {
            get { return _referenceNumber; }
        }

        protected void setDate()
        {
            TransactionDate = UtilityManagments.ToFormatedString(DateTime.Now);
        }

        public string TransactionDate
        {
            get { return _transactionDate; }
            internal set { _transactionDate = value; }
        }

        private static long GetNextReferenceNumber()
        {
            var buf = new byte[8];
            new Random().NextBytes(buf);
            long longRand = BitConverter.ToInt64(buf, 0);
            return (SystemSettings.RequestManagerOptions.RefNumberPrefix + (Math.Abs(longRand % (99999999 - 10000)) + 10000).ToSafeString()).ToSafeLong();
        }

        protected static int GetNextSeqNumber()
        {
            int newValue = Interlocked.Increment(ref _currentValue);

            if (newValue > MaxValue)
            {
                lock (_lock)
                {
                    if (_currentValue > MaxValue)
                    {
                        _currentValue = _rand.Next(10000, 999999);
                        newValue = _currentValue;
                    }
                }
            }

            return newValue;           
        }

        public long SeqCounter
        {
            get { return _seqCounter; }
            internal set { _seqCounter = value; }
        }

        public string MerchantCode
        {
            get { return _merchantCode; }
            set { _merchantCode = value; }
        }

        public string TerminalCode
        {
            get { return _terminalCode; }
            set { _terminalCode = value; }
        }

        public int DestCommandID
        {
            get { return _destCommandID; }
            set { _destCommandID = value; }
        }

        public string Track2
        {
            get { return _track2; }
            set { _track2 = value; }
        }

        public string Pin1
        {
            get { return _pin1; }
            set { _pin1 = value; }
        }

        public string IP
        {
            get { return _ip; }
            set { _ip = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public long TerminalType
        {
            get
            {
                return Utility.GetSwitchTerminalType(_modernTerminalType);
            }
        }
        public string AppName
        {
            get { return _appName; }
            set { _appName = value; }
        }

        public string CardNumber
        {
            get { return _cardNumber; }
            set { _cardNumber = value; }
        }

        public ModernTerminal ModernTerminalType
        {
            get { return _modernTerminalType; }
            set { _modernTerminalType = value; }
        }

        public bool IsReversible
        {
            get { return _isReversible; }
            protected set { _isReversible = value; }
        }

        public string CardHolderMobileNo
        {
            get { return _cardHolderMobileNo; }
            set { _cardHolderMobileNo = value; }
        }

        public string TransactionId
        {
            get { return _transactionId; }
            set { _transactionId = value; }
        }

        #endregion

        #region AbstractMethods

        public abstract string ToXML(bool isForSend);
        public abstract string ToISO(bool isForSend);
        public abstract string ToIFX(bool isForSend);
        public string ToXML() { return ToXML(false); }
        public string ToISO() { return ToISO(false); }
        public string ToIFX() { return ToISO(false); }

        #endregion

        protected void RefineXML(ref string xml)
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
    }
}
