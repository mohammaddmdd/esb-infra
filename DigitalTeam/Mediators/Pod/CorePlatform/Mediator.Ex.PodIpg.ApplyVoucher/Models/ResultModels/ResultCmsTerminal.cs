using Mediator.Ex.PodIpg.ApplyVoucher.Helpers;
using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using Microsoft.Extensions.Logging;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultCmsTerminal
    {
        public long? Id { get; set; }

        public long? TerminalNumber { get; set; }

        public string CreationDate { get; set; }

        public string Name { get; set; }

        internal static ResultCmsTerminal Create(ResponseCmsTerminalSrv data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultCmsTerminal()
            {
                Id = data.Id,
                TerminalNumber = data.TerminalNumber,
                CreationDate = data.CreationDate.ToSafeStringDateTimeWithoutDefault(logger),
                Name = data.Name,
            };
        }
    }
}
