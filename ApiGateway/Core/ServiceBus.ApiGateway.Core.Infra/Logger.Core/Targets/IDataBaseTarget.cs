using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets
{
    public interface IDataBaseTarget
    {
        string ConnectionStringName { get; set; }
        List<DataBaseColumn> Columns { get; set; }
        string TargetName { get; set; }
        string TableName { get; set; }
        List<TargetRule> TargetRules { get; set; }
        bool WriteToElasticSearch { get; set; }
    }
}