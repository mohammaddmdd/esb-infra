using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.TaxInvoice.Register.Models.SubModels
{
    public class ResultDataModel
    {
        public List<ResultInvoice> Invoices { get; set; }

        public static ResultDataModel Set(List<Response> models)
        {
            if (models is null || !models.Any()) return null;

            return new ResultDataModel
            {
                Invoices=models.Select(ResultInvoice.Set).ToList()
            };
        }
    }
}
