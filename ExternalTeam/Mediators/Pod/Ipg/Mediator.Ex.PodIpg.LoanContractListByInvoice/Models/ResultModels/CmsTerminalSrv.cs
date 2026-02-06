using Mediator.Ex.PodIpg.LoanContractListByInvoice.Extentions;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class CmsTerminalSrv
    {
        public long? Id { get; set; }
        public long? TerminalNumber { get; set; }
        public string CreationDate { get; set; }
        public string Name { get; set; }

        public static CmsTerminalSrv Set(ResponseResultModels.CmsTerminalSrv cmsTerminalSrv)
        {
            if (cmsTerminalSrv == null)
                return null;

            return new CmsTerminalSrv()
            {
                Id = cmsTerminalSrv.Id,
                TerminalNumber = cmsTerminalSrv.TerminalNumber,
                CreationDate = cmsTerminalSrv.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Name = cmsTerminalSrv.Name
            };
        }
    }
}