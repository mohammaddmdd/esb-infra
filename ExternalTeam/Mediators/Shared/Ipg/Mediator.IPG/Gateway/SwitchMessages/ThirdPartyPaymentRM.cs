using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class ThirdPartyPaymentRM:ReturnMessage
    {
        private string _companyName;
       
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                ThirdPartyPaymentRM result = Serializer.DeserializeObject<ThirdPartyPaymentRM>(value);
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
       
        public string CompanyName
        {
            get {return _companyName ;}
            set { _companyName = value; }
        }
    }
}
