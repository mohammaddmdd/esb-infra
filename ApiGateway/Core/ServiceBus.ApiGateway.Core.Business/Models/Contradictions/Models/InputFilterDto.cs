using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Configs;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models
{
    public class InputFilterDto
    {
        public DateTime? FromDate { get; set; } = DateTime.MinValue;
        public DateTime? ToDate { get; set; } = DateTime.MinValue;
        public string DbType { get; set; } = "sql";
        public bool Validate(ContradictionOption option)
        {
            if (ToDate.Value.Date != ToDate.Value || FromDate.Value.Date != FromDate.Value)
                return true;

            if (!ToDate.HasValue || ToDate == DateTime.MinValue)
                ToDate = DateTime.Now;

            if (!FromDate.HasValue || FromDate == DateTime.MinValue)
                FromDate = ToDate.Value.AddDays(option.MaxPeriodDay * -1);

            FromDate = FromDate.Value.Date;

            if (ToDate.Value == DateTime.Now.Date)
                ToDate = DateTime.Now.AddMinutes(-15);
            else
                ToDate = ToDate.Value.AddDays(1).Date.AddMilliseconds(-1);

            var compareDate = ToDate.Value - FromDate.Value;

            if (compareDate.TotalDays - 1 > option.MaxPeriodDay)
                return false;

            return true;
        }

        public static InputFilterDto Set(int maxPeriodDay, int StartTime, string dbType)
        {
            return new InputFilterDto()
            {
                FromDate = DateTime.Now.AddDays(-maxPeriodDay),
                ToDate = DateTime.Now.AddMinutes(-StartTime),
                DbType = dbType
            };
        }
    }
}
