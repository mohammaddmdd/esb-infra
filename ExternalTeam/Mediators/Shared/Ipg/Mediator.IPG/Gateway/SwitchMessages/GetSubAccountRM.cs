using System;
using System.Collections.Generic;
using Fanap.IPG.Common;
using IPG.CommonLibrary;
using IPG.CommonLibrary.InfoObject;

namespace IPG.Gateway.SwitchMessages
{
    public class GetSubAccountRM : ReturnMessage
    {
        private List<SubAccount> _subAccounts;

        public new static ReturnMessage FromXML(string value)
        {
            try
            {
                GetSubAccountRM result = Serializer.DeserializeObject<GetSubAccountRM>(value);
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public new static ReturnMessage FromISO(string value)
        {
            throw new NotImplementedException();
        }
        public new static ReturnMessage FromIFX(string value)
        {
            throw new NotImplementedException();
        }

        public List<SubAccount>  SubAccounts
        {
            get { return _subAccounts; }
            set { _subAccounts = value; }
        }
    }
}