using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;

namespace Mediator.IPG.DbLayer.Models
{
    public class DataBaseRequest
    {
        public string Command { get; set; }

        public Dictionary<string, object> Parameters { get; set; }

        public DbCommandOperator CommandOperator { get; set; }

        public static DataBaseRequest Create(DbCommandOperator commandOperator, string command, Dictionary<string, object> parameters = null)
        {
            return new DataBaseRequest
            {
                Command = command,
                Parameters = parameters,
                CommandOperator = commandOperator
            };
        }
    }
}
