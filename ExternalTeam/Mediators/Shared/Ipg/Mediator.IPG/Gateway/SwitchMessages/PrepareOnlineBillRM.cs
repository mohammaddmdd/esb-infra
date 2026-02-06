using System;
using Fanap.IPG.Common;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class PrepareOnlineBillRM:ReturnMessage
    {
        private string _onlineBillRef;
        private decimal _amount;
        private string _description;
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                PrepareOnlineBillRM result = Serializer.DeserializeObject<PrepareOnlineBillRM>(value);
                return result;
            }
            catch (Exception ex)
            {                
                return null;
            }
        }

        public new static ReturnMessage FromISO(string value)
        {
            throw new NotImplementedException();
        }

        public new static ReturnMessage FromIFX(string value)
        {
            throw new NotImplementedException();
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; }
        }

        public string OnlineBillRef
        {
            get { return _onlineBillRef; }
            set { _onlineBillRef = value; }
        }
    }
}
