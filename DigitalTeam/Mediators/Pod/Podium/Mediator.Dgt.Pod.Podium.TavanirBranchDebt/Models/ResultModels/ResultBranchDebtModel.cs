using Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchDebt.Models.ResultModels
{
    public class ResultBranchDebt
    {

        public string Date { get; set; }

        public ResultBranchDebtData BranchDebt { get; set; }

        public string SessionKey { get; set; }

        public static ResultBranchDebt Create(ResponseProviderBranchDebt data)
        {
            if (data == null)
                return null;

            return new ResultBranchDebt()
            {
                Date = data.TimeStamp.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff",ConstVariables.DateFormat),
                SessionKey = data.SessionKey,
                BranchDebt = ResultBranchDebtData.Create(data.Data)

            };
        }


    }
}
