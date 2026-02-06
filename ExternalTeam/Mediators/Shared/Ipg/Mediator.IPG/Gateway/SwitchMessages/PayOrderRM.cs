using System;
using IPG.CommonLibrary;
namespace IPG.Gateway.SwitchMessages
{
    public class PayOrderRM:ReturnMessage
    {        
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                PayOrderRM result = Serializer.DeserializeObject<PayOrderRM>(value);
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
    }
}
