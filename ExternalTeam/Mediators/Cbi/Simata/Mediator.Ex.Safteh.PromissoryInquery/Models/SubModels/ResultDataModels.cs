
namespace Mediator.Ex.Safteh.PromissoryInquery.Models.SubModels
{
    public class ResultData
    {
        public InfoResult SaftehInfo { get; set; }

        public static ResultData Set(InfoResponse info)
        {
            if (info == null) return null;

            return new ResultData
            {
                SaftehInfo = InfoResult.Set(info)
            };
        }
    }
}
