using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.InquiryCheque.Models
{
    public class OutputRequest
    {
        public string sayadId { get; set; }
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static OutputRequest Create(InputRequest model)
        {
            if (model == null)
                return null;
            return new OutputRequest
            {
                sayadId = model.SayadId,
                shahabId = model.ShahabId,
                idCode = model.IdCode,
                idType = model.IdType
            };
        }
    }
}
