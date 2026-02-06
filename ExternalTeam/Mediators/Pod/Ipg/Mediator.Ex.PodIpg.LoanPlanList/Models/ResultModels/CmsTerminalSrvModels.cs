using Mediator.Ex.PodIpg.LoanPlanList.Extentions;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{
    public class CmsTerminalSrvResult
    {
        public long? Id { get; set; }

        public long? TerminalNumber { get; set; }

        public string CreationDate { get; set; }

        public string Name { get; set; }

        public static CmsTerminalSrvResult Set(CmsTerminalSrv response)
        {
            if (response == null)
                return null;

            return new CmsTerminalSrvResult
            {
                Id = response.Id,
                TerminalNumber = response.TerminalNumber,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Name = response.Name,
            };
        }
    }
}
