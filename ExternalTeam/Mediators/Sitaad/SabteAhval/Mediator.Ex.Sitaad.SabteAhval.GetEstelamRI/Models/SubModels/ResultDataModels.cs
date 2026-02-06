using Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels;

namespace Mediator.Ex.Sitaad.SabteAhval.GetEstelamRI.Models.SubModels
{
    public class ResultData
    {
        public ReturnResult GetEstelamRIResponse { get; set; }

        public static ResultData Create(GetEstelamRiReturn getEstelam)
        {
            if(getEstelam is null)
                return null;
            return new ResultData
            {
                GetEstelamRIResponse = ReturnResult.Set(getEstelam)
            };
        }
    }
}
