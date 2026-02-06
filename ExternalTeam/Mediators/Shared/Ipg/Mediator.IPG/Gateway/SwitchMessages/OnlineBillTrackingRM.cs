using System;
using Fanap.IPG.Common;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class OnlineBillTrackingRM:ReturnMessage
    {
        private string _onlineBillRef;
        private decimal _amount;
        private string _onlineBillPaymentStatus;
        private string _description;

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                OnlineBillTrackingRM result = Serializer.DeserializeObject<OnlineBillTrackingRM>(value);
                return result;
            }
            catch (Exception ex)
            {              
                return null;
            }
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new System.NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new System.NotImplementedException();
        }

        public string OnlineBillPaymentStatus
        {
            get { return _onlineBillPaymentStatus; }
            set { _onlineBillPaymentStatus = value; }
        }

        public string Description
        {
            get {return _description; }
            set{ _description = value; }
        }

        public decimal Amount
        {
            get {return _amount; }
            set{ _amount = value; }
        }

        public string OnlineBillRef
        {
            get {return _onlineBillRef; }
            set{ _onlineBillRef = value; }
        }
    }
}
