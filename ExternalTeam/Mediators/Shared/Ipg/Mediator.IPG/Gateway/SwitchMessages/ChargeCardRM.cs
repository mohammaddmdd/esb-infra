using System;
using IPG.CommonLibrary.InfoObject;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class ChargeCardRM : ReturnMessage
    {
        private ChargeCard _card;

        public new static ChargeCardRM FromXML(string value)
        {
            try
            {
                var result = Serializer.DeserializeObject<ChargeCardRM>(value);
                return result;
            }
            catch (Exception ex)
            {               
                return null;
            }
        }

        public ChargeCard Card
        {
            get { return _card; }
            set { _card= value; }
        }

    }
}
