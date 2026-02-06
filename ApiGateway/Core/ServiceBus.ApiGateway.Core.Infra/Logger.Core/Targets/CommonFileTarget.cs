using System;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Configs;

namespace ServiceBus.ApiGateway.Core.Business.Logger.Core.Targets
{
    //internal class CommonFileTarget : NLogFileTarget, ICommonFileTarget
    //{
    //    public CommonFileTarget(IOptions<LoggerConfigsOptions> options)
    //        : base(Constants.CommonLog)
    //    {
    //        FileDirection = options.Value.LogFileDir + "CommonLogs/";
    //        FileName = "${persiandate}(${date:format=HH})Common.log";
    //        Layout = @"---- ${level} ---- ${date:format=yyyy-MM-dd HH\:mm\:ss.fff} - TH ${threadid} - RId ${requestId} - ${persiandate} - UserId ${userid} - ${extradata} ==> ${custommessage}";
    //    }

    //    public void Change(Action<IFileTarget> changeExpression)
    //    {
    //        changeExpression(this);
    //    }
    //}
}