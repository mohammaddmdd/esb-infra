using System;
using Fanap.IPG.Common;
using Fanap.IPG.Common.IPGApplication;
using Mediator.IPG.Shareds;

namespace IPG.Gateway.SwitchMessages
{
    public abstract class ReturnMessage
    {
        #region LocalProps

        protected int _code;
        protected string _referenceNumber;
        protected RsCodeType _result;
        protected string _message;
        protected string _messageEN;
        protected string _transactionDate;
        protected string _unqReferenceNumber;
        protected string _appliedPinValidationType;
        private string _shivaCode;

        #endregion

        public static ReturnMessage FromXML(string value)
        {
            ReturnMessage result = null;
            int position = value.IndexOf("<Code>");
            int endPosition = value.IndexOf("</Code>");
            if (endPosition - position - 6 <= 0)
                return null;

            MessageCode code = (MessageCode)int.Parse(value.Substring(position + 6, endPosition - position - 6).Trim());
            switch (code)
            {
                case MessageCode.BillPayment:
                case MessageCode.BillPaymentReverse:
                    result = BillPaymentRM.FromXML(value);
                    break;
                case MessageCode.ChargeCard:
                case MessageCode.ChargeCardReverse:
                    result = ChargeCardRM.FromXML(value);
                    break;
                case MessageCode.EPayment:
                case MessageCode.EPaymentReverse:
                    result = EPaymentRM.FromXML(value);
                    break;
                case MessageCode.Refund:
                case MessageCode.RefundReverse:
                    result = RefundRM.FromXML(value);
                    break;
                case MessageCode.PayOrder:
                case MessageCode.PayOrderReverse:
                case MessageCode.TransferCardToIban:
                case MessageCode.TransferCardToIbanReverse:
                    result = PayOrderRM.FromXML(value);
                    break;
                case MessageCode.ChangePin:
                case MessageCode.ChangePinReverse:
                    result = PINChangeRM.FromXML(value);
                    break;
                case MessageCode.GetBalance:
                case MessageCode.GetBalanceReverse:
                    result = GetBalanceRM.FromXML(value);
                    break;
                case MessageCode.CardInformation:
                case MessageCode.CardInformationReverse:
                    result = CardInformationRM.FromXML(value);
                    break;
                case MessageCode.GetStatement:
                case MessageCode.GetStatementReverse:
                    result = GetStatementRM.FromXML(value);
                    break;
                case MessageCode.MCITopup:
                case MessageCode.MCITopupReverse:
                    result = MCITopupRM.FromXML(value);
                    break;
                case MessageCode.OnlineBillPayment:
                case MessageCode.OnlineBillReverse:
                    result = OnlineBillRM.FromXML(value);
                    break;
                case MessageCode.PrepareOnlineBill:
                case MessageCode.PrepareOnlineBillReverse:
                    result = PrepareOnlineBillRM.FromXML(value);
                    break;
                case MessageCode.OnlineBillTracking:
                case MessageCode.OnlineBillTrackingReverse:
                    result = OnlineBillTrackingRM.FromXML(value);
                    break;
                case MessageCode.TransferToAccount:
                case MessageCode.TransferToAccountReverse:
                    result = TransferToAccountRM.FromXML(value);
                    break;
                case MessageCode.GetIbanInfo:
                case MessageCode.AccountInformation:
                case MessageCode.AccountInformationReverse:
                    result = AccountInformationRM.FromXML(value);
                    break;
                case MessageCode.ThirdPartyPayment:
                case MessageCode.ThirdPartyPaymentReverse:
                    result = ThirdPartyPaymentRM.FromXML(value);
                    break;
                case MessageCode.GetSubAccount:
                case MessageCode.GetSubAccountReverse:
                    result = GetSubAccountRM.FromXML(value);
                    break;
                case MessageCode.CardAuthenticate:
                case MessageCode.CardAuthenticateReverse:
                    result = CardAuthenticateRM.FromXML(value);
                    break;
                case MessageCode.DeactivatePin2:
                case MessageCode.DeactivatePin2Reverse:
                    result = DeactivatePin2RM.FromXML(value);
                    break;
                case MessageCode.HotCard:
                case MessageCode.HotCardReverse:
                    result = HotCardRM.FromXML(value);
                    break;
                case MessageCode.PreferredAccount:
                case MessageCode.PreferredAccountReverse:
                    result = PreferredAccountRM.FromXML(value);
                    break;
                case MessageCode.GetPreferableAccount:
                case MessageCode.GetPreferableAccountReverse:
                    result = GetPreferableAccountRM.FromXML(value);
                    break;
                case MessageCode.Confirmation:
                case MessageCode.ConfirmationReverse:
                    result = ConfirmationRM.FromXML(value);
                    break;
                case MessageCode.VerifyTopup:
                case MessageCode.VerifyTopupReverse:
                    result = VerifyTopupRM.FromXML(value);
                    break;
                case MessageCode.CardAuthorize:
                    result = CardAuthorizeRM.FromXML(value);
                    break;
                case MessageCode.Pin1ChangeWithPhysicalCard:
                case MessageCode.Pin1ChangeWithPhysicalCardReverse:
                    result = Pin1ChangeWithPhysicalCardRM.FromXML(value);
                    break;
                case MessageCode.InstallmentConfirmation:
                    result = InstallmentCheckAccountRM.FromXML(value);
                    break;
                case MessageCode.InstallmentPayment:
                    result = InstallmentRM.FromXML(value);
                    break;
                case MessageCode.InstallmentReverse:
                    result = InstallmentRM.FromXML(value);
                    break;                
                default:                 
                    break;
            }
            return result;
        }
        
        public static ReturnMessage FromISO(string value) { return null; }
       
        public static ReturnMessage FromIFX(string value) { return null; }

        #region Props

        public int Code
        {
            get { return _code; }
            set { _code = value; }
        }

        public string ReferenceNumber
        {
            get { return _referenceNumber; }
            set { _referenceNumber = value; }
        }

        public int Result
        {
            get { return (int)_result; }
            set
            {

                _result = (RsCodeType)value;
                _result = _result == RsCodeType.NotSend || _result == RsCodeType.Null
                    ? RsCodeType.NoResponse
                    : _result;
            }
        }

        public RsCodeType MainResult
        {
            get { return _result; }
        }

        public string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        public string MessageEN
        {
            get { return _messageEN; }
            set { _messageEN = value; }
        }

        public string ResultMessage
        {
            get
            {
                try
                {
                    return Messages.GetIPGMessageByRsCode(Result).Message;
                }
                catch (Exception ex)
                {
                    ex.Data.Add("ResultCode", Result);
                    return Messages.GetIPGMessageByRsCode(0).Message;
                }
            }
        }

        public string TransactionDate
        {
            get { return _transactionDate; }
            set { _transactionDate = value; }
        }

        public string UnqReferenceNumber
        {
            get { return _unqReferenceNumber; }
            set
            {
                try
                {
                    //if (!string.IsNullOrEmpty(value))
                    //    value = value.ToSafeLong().ToString();

                    _unqReferenceNumber = value.ToString();
                }
                catch (Exception ex)
                {            
                }
            }
        }

        public string AppliedPinValidationType
        {
            get { return _appliedPinValidationType; }
            set { _appliedPinValidationType = value; }
        }

        public string ShivaCode
        {
            get { return _shivaCode; }
            set { _shivaCode = value; }
        }

        #endregion
    }
}
