using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetCardDepositBookRecords.Models
{
    public class ResultData
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string DataName { get; set; }
        public string DataNumber { get; set; }
        public List<ExtraInfo> ExtraInfo { get; set; }
        public string MbSubSystem { get; set; }
        public string IsDefault { get; set; }
        public string IsFavorite { get; set; }
        public string IsSource { get; set; }
    }
    public partial class ExtraInfo
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List<Response> response)
        {
            if (response == null)
                return null;


            return new ResultDataModel
            {
                Result = response.Select(x => new ResultData()
                {
                    Id = x.Id,
                    Type = x.Type,
                    DataName = x.DataName,
                    DataNumber = x.DataNumber,
                    ExtraInfo = x.ExtraInfo,
                    MbSubSystem = x.MbSubSystem,
                    IsDefault = x.IsDefault,
                    IsFavorite = x.IsFavorite,
                    IsSource = x.IsSource,
                }).ToList()
            };
        }
    }
}