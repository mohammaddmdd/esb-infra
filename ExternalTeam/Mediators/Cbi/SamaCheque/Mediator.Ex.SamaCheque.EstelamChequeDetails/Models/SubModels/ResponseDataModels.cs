using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models.SubModels
{
    public class ResponseData
    {
        [Description("زمان درخواست")]
        public string RequestDateTime { get; set; }

        [Description("كد رهگيري درخواست")]
        public string RequestInfo { get; set; }

        [Description("ليست چك هاي برگشتی")]
        public List<ChequeResponse> Cheques { get; set; }

        [Description("اطلاعات شخص")]
        public PersonResponse Person { get; set; }

    }
}
