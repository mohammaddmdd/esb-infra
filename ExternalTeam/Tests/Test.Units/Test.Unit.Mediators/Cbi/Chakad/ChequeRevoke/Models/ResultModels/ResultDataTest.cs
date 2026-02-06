using System.ComponentModel;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeRevoke.Models.ResultModels
{
    public class ResultDataTest
    {
        [Description("کد رهگیری")]
        public string RequestTraceId { get; set; }

        internal static ResultDataTest Create(string requestTraceId)
        {
            return new ResultDataTest { RequestTraceId = requestTraceId };
        }
    }
}
