using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class CardAuthenticateRM : ReturnMessage
    {
        public new static CardAuthenticateRM FromXML(string value)
        {
            try
            {
                CardAuthenticateRM result = Serializer.DeserializeObject<CardAuthenticateRM>(value);
                return result;
            }
            catch (Exception)
            {             
                return null;
            }
        }
       
    }
}