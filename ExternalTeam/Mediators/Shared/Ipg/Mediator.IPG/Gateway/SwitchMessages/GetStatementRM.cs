using System;
using Fanap.IPG.Common;
using IPG.CommonLibrary.InfoObject;
using System.Collections.Generic;
using IPG.CommonLibrary;
namespace IPG.Gateway.SwitchMessages
{
    public class GetStatementRM : ReturnMessage
    {

        private List<Statement> _statements;

        public new static GetStatementRM FromXML(string value)
        {
            try
            {
                GetStatementRM result = Serializer.DeserializeObject<GetStatementRM>(value);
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

        public List<Statement> Statements
        {
            get { return _statements; }
            set {_statements = value; }
        }
    }
}
