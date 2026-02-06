using IPG.Gateway.SwitchMessages;

namespace IPG.CommonLibrary.InfoObject
{
    public class Statement
    {
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
        private StatementType _type;
        public string StatementDate { get; set; }
        public string Comment { get; set; }
        public int Type
        {
            get { return (int)_type; }
            set { _type = (StatementType)value; }
        }
        public StatementType MainType
        {
            get { return _type; }
            set { _type = value; }
        }
    }

    public class ResultStatement
    {
        public int Type { get; set; }

        public decimal Amount { get; set; }

        public decimal Balance { get; set; }

        public string StatementDate { get; set; }

        public string Comment { get; set; }

        public static ResultStatement Set(Statement statement)
        {
            if (statement is null)
                return null;

            return new ResultStatement
            {
                Type = statement.Type,
                Amount = statement.Amount,
                Balance = statement.Balance,
                Comment = statement.Comment,
                StatementDate = statement.StatementDate,
            };
        }
    }
}
