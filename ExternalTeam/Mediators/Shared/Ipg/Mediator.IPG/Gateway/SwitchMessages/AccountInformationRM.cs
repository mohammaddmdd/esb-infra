using System;
using IPG.CommonLibrary;

namespace IPG.Gateway.SwitchMessages
{
    public class AccountInformationRM:ReturnMessage
    {
        private string _name;
        public new static AccountInformationRM FromXML(string value)
        {
            try
            {
                AccountInformationRM result = Serializer.DeserializeObject<AccountInformationRM>(value);
                return result;
            }
            catch (Exception ex)
            {               
                return null;
            }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }


    }
}
