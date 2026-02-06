using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Switch.AtmReportChanges.Models
{
    public class OutputRequestTestModel
    {
        public static Dictionary<string, string> Create(InputRequestTestModel inputRequest)
        {
            if (inputRequest == null)
                return null;
            return new Dictionary<string, string>
                {
                    {"from", inputRequest.FromDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyyMMddHHmmss")},
                    {"to", inputRequest.ToDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd HH:mm:ss", "yyyyMMddHHmmss")}
                };
        }
    }
}
