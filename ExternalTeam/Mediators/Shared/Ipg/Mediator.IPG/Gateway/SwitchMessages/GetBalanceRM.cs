using System;
using IPG.CommonLibrary;
using System.Collections.Generic;
using IPG.CommonLibrary.InfoObject;

namespace IPG.Gateway.SwitchMessages
{
    public class GetBalanceRM : ReturnMessage
    {
        private List<Account> _accounts;

        public new static GetBalanceRM FromXML(string value)
        {
            try
            {
                GetBalanceRM result = Serializer.DeserializeObject<GetBalanceRM>(value);
                return result;
            }
            catch (Exception)
            {                
                return null;
            }
        }        

        public List<Account> Accounts
        {
            get { return _accounts; }
            set { _accounts = value; }
        }
    }
}
