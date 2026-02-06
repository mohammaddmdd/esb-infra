using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeBlock.Models.SubModels
{
    internal class ResultDataModel
    {
        [Description("کد رهگیری")]
        public string RequestTraceId { get; set; }
        internal static ResultDataModel Create(string requestTraceId)
        {
            return new ResultDataModel { RequestTraceId = requestTraceId };
        }
    }
}
