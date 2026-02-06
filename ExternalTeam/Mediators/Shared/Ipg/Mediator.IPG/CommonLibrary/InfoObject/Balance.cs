
namespace IPG.CommonLibrary.InfoObject
{
    public class Balance
    {
        private BalanceType _type;
        public decimal BalanceAmount { get; set; }
        public int Currency { get; set; }
        private BalanceKind _kind;

        public int Type
        {
            get { return (int)_type; }
            set { _type = (BalanceType)value; }
        }
        public BalanceType MainType
        {
            get { return _type; }
            set { _type = value; }
        }
        public BalanceKind Kind
        {
            get { return _kind; }
            set { _kind = value; }
        }
    }
}
