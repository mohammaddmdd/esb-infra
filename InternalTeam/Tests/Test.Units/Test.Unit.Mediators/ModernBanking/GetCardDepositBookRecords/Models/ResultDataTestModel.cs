using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models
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
    public class ResultDataTestModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataTestModel Create(List<ResponseModelTest> response)
        {
            if (response == null)
                return null;


            return new ResultDataTestModel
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