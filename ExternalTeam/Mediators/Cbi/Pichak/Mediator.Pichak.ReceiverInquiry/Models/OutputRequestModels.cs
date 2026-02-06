using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.ReceiverInquiry.Models
{
    public class OutputRequest
    {
        public string sayadId { get; set; }

        public List<PichakRequestReceiver> receiversId { get; set; }

        public static OutputRequest Set(InputRequest model)
        {
            if (model == null)
                return null;

            return new OutputRequest
            {
                sayadId = model.SayadId,
                receiversId = model.ReceiversId?.Select(PichakRequestReceiver.Set).ToList()
            };
        }
    }

    public class PichakRequestReceiver
    {
        public string idCode { get; set; }
        public int idType { get; set; }

        public static PichakRequestReceiver Set(Receiver model)
        {
            if (model == null)
                return null;

            return new PichakRequestReceiver
            {
                idCode = model.IdCode,
                idType = model.IdType
            };
        }
    }
}
