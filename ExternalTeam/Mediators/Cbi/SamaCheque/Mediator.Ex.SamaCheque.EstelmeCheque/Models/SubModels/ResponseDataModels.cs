using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelmeCheque.Models.SubModels
{
    public class ResponseData
    {
        [Description("ليست چك هاي برگشتی")]
        public List<Cheque> Cheques { get; set; }
    }
}
