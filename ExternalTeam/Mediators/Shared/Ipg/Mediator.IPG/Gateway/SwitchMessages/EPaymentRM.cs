using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class EPaymentRM : ReturnMessage
    {
        private string _irPrRecordRS;
        private string _xrmInfo;
        

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                EPaymentRM result = Serializer.DeserializeObject<EPaymentRM>(value);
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

        public string XrmInfo
        {
            get { return _xrmInfo; }
            set { _xrmInfo = value; }
        }
    }
}
