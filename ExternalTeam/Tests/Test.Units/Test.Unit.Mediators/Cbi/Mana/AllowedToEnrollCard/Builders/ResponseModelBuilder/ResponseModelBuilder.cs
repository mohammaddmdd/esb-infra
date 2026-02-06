using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ErrorItemWithValue = ServiceBus.ApiGateway.Core.Business.Exceptions.ErrorItemWithValue;
using Test.Unit.Infrastructure;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using System;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {

        public SuccessedResponseTest SuccessModel { get; }
        public FailedResponseTest DuplicateTraceFailedModel { get; }
        public FailedResponseTest UnAuthorizedFailedModel { get; }
        public FailedResponseTest InvalidPersonFailedModel { get; }

        public ResponseModelBuilder()
        {
            SuccessModel = BuildSuccessResponseModel();
            DuplicateTraceFailedModel = BuildDuplicateTraceFailedResponseModel();
            UnAuthorizedFailedModel = BuildUnAthurizedFailedResponseModel();
            InvalidPersonFailedModel = BuildInvalidPersonFailedResponseModel();
        }

        private SuccessedResponseTest BuildSuccessResponseModel()
        {
            return new SuccessedResponseTest
            {
                Description = RandomGenerator.StringMaker.Get(),
                Status = AllowedToEnrollCardTestConst.SuccessedStatus,
                SuccessResult = new SuccessedResultTest
                {
                    AllowedResult = 1,
                    Trace = RandomGenerator.StringMaker.Get(8)
                }
            };
        }
        private FailedResponseTest BuildDuplicateTraceFailedResponseModel()
        {
            return new FailedResponseTest
            {
                Description = RandomGenerator.StringMaker.Get(),
                Status = AllowedToEnrollCardTestConst.FailedStatus,
                FailedResult = new List<FailedResponseItemTest>
                {
                    new FailedResponseItemTest
                    {
                        Code = AllowedToEnrollCardTestConst.DUPLICATE_TRACE_Code,
                        Description = RandomGenerator.StringMaker.Get(),
                        Param = AllowedToEnrollCardTestConst.DUPLICATE_TRACE_ParamName,
                        Values = new List<object>() { RandomGenerator.IntegerMaker.Get() },
                    }
                }
            };
        }
        private FailedResponseTest BuildUnAthurizedFailedResponseModel()
        {
            return new FailedResponseTest
            {
                Status = (int)AllowedToEnrollCardTestConst.UnAuthorized,
                Description = RandomGenerator.StringMaker.Get(),
                FailedResult = new List<FailedResponseItemTest>()
            };
        }
        private FailedResponseTest BuildInvalidPersonFailedResponseModel()
        {
            return new FailedResponseTest
            {
                Description = RandomGenerator.StringMaker.Get(),
                Status = AllowedToEnrollCardTestConst.FailedStatus,
                FailedResult = new List<FailedResponseItemTest>() {
                    new FailedResponseItemTest {
                        Code = AllowedToEnrollCardTestConst.INVALID_PERSON_Code,
                        Param = "",
                        Values =  new List<object>() { AllowedToEnrollCardTestConst.NAHAB_2_Code }
                    }
                }
            };
        }

        public async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Dictionary<string, string> props, FailedResponseItemTest item)
        {
            Message errorMessage = new Message();
            var isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues[AllowedToEnrollCardTestConst.KeyOf_NahabInvalidCodes].Split(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, item.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages(AllowedToEnrollCardTestConst.NahabResourceName, item.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages(AllowedToEnrollCardTestConst.ManaResourceName, item.Code);

            var param = !string.IsNullOrWhiteSpace(item.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(item.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? item.Param) : null;

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = param,
                ParamPath = param,
                Values = item.Values != null && item.Values.Any() && !isNahab ? item.Values : null
            };
        }

    }
}
