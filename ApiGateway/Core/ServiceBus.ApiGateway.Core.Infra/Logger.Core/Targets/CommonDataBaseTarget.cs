using Microsoft.Extensions.Options;
using System;
using ServiceBus.ApiGateway.Core.Infra.Configuration.Core.Interfaces;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Configs;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Targets;

namespace ServiceBus.ApiGateway.Core.Business.Logger.Core.Targets
{
    //internal class CommonDataBaseTarget : NLogDataBaseTarget, ICommonDataBaseTarget
    //{
    //    public CommonDataBaseTarget(IOptions<LoggerConfigsOptions> options, ILoggerErrorFileTarget loggerErrorFileTarget) : base(loggerErrorFileTarget, options, Constants.DBLog)
    //    {
    //        string[] columns = new string[8] { "Date", "SourceAddress", "Controller", "Action", "UserId", "Arguments", "Response", "Description" };
    //        this.ColumnsName.AddRange(columns);
    //        this.TableName = "Logs";
    //    }

    //    public void Change(Action<IDataBaseTarget> changeExpression)
    //    {
    //        changeExpression(this);
    //    }
    //}
}
