using Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResultModels
{
    public class ResultBranchInfo
    {

        public string Date { get; set; }

        public ResultBranchInfoData BranchInfo { get; set; }

        public string SessionKey { get; set; }

        public static ResultBranchInfo Create(ResponseProviderBranchInfo data)
        {
            if (data == null)
                return null;

            return new ResultBranchInfo()
            {

                Date = data.TimeStamp.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", ConstVariables.DateFormat),
                SessionKey = data.SessionKey,
                BranchInfo = ResultBranchInfoData.Create(data.Data)

            };
        }


    }
}
