using System;
using IPG.CommonLibrary.InfoObject;
using System.Collections.Generic;
using IPG.CommonLibrary;
namespace IPG.Gateway.SwitchMessages
{
    public class GetPreferableAccountRM : ReturnMessage
    {
        private List<PreferAccount> _preferAccounts;
        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                GetPreferableAccountRM result = Serializer.DeserializeObject<GetPreferableAccountRM>(value);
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

        public List<PreferAccount> PreferAccounts
        {
            get { return _preferAccounts; }
            set { _preferAccounts = value; }
        }
    }    
}
