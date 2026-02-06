using System;
using Fanap.IPG.Common;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class RefundRM : ReturnMessage
    {
        private string _irPrRecordRS;

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                RefundRM result = Serializer.DeserializeObject<RefundRM>(value);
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

        public string IrPrRecordRS
        {
            get { return _irPrRecordRS; }
            set { _irPrRecordRS = value; }
        }
    }
}
