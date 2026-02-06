using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public class DataBaseColumn
    {
        public Type DataType { get; set; }
        public string ColumnName { get; set; }

        public DataBaseColumnValueType ValueType { get; set; }
    }
}
