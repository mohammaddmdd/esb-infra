using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class CardInformationRM : ReturnMessage
    {
        private string _name;
        private string _shetabData;      

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                CardInformationRM result = Serializer.DeserializeObject<CardInformationRM>(value);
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

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        } 

        public string ShetabData
        {
            get { return _shetabData; }
            set { _shetabData = value; }
        }
    }
}
