using ServiceBus.ApiGateway.Business.Helper;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies.Sterategies;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies
{
    public static class RunningSterategyFactory
    {
        public static IRunningStrategy Get(RequestContext requestContext)
        {
            var requestResponse = (RequestResponseModel)requestContext.RequestResponse;
            var moduleApi = requestResponse.Module.RequestModuleApi;

            for (var i = 0; i < requestContext.BatchRequestModel.InputArray.Length; i++)
                requestContext.BatchRequestModel.GlobalExtraValues.Add(new Dictionary<string, object>());

            if (moduleApi?.RunningStrategy == 1)
            {
                if (!moduleApi.EnableTransactionGroup)
                    return new SequentialRunningStrategy(requestContext.BatchRequestModel.InputArray);

                var groupsArray = GetGroupArrays(moduleApi, requestContext.BatchRequestModel.InputArray).ToList();
                var groups = new List<BatchRunningSterategy>();

                for (int i = 0; i < groupsArray.Count(); i++)
                    groups.Add(new SequentialRunningStrategy(groupsArray[i].ToArray(), i * moduleApi.CountTransactionGroup));

                return new MultipleGroupStrategy(groups);
            }

            if (moduleApi?.RunningStrategy == 2)
            {
                if (!moduleApi.EnableTransactionGroup)
                    return new ParallelRunningStrategy(requestContext.BatchRequestModel.InputArray);

                var groupsArray = GetGroupArrays(moduleApi, requestContext.BatchRequestModel.InputArray);
                var groups = new List<BatchRunningSterategy>();
                for (int i = 0; i < groupsArray.Count(); i++)
                    groups.Add(new ParallelRunningStrategy(groupsArray.ElementAt(i).ToArray(), i * moduleApi.CountTransactionGroup));

                return new MultipleGroupStrategy(groups);
            }

            throw new Exception($"Bad RunningStrategy. Strategy: {moduleApi?.RunningStrategy}");
        }

        private static IEnumerable<IEnumerable<object>> GetGroupArrays(ModuleApiModel moduleApi, object[] inputArray)
        {
            if (moduleApi.CountTransactionGroup == 0 || inputArray.Count() <= moduleApi.CountTransactionGroup)
                return new List<IEnumerable<object>> { inputArray };

            return inputArray.Split(moduleApi.CountTransactionGroup);
        }

    }
}
