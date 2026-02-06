using System.Collections.Generic;

namespace IPG.CommonLibrary.InfoObject
{
    public class Account
    {
        private AccountType _type;
        public string AccountInfo { get; set; }
        private List<Balance> _balances;
        private AccountKind _kind;

        public int Type
        {
            get { return (int) _type; }
            set { _type = (AccountType)value; }
        }
        public List<Balance>  Balances
        {
            get { return _balances ; }
            set { _balances = value; }
        }
        public AccountType MainType
        {
            get { return _type; }
            set { _type = value; }
        }
        public int Kind
        {
            get { return (int)_kind; }
            set { _kind =(AccountKind)value; }
        }

    }
}
