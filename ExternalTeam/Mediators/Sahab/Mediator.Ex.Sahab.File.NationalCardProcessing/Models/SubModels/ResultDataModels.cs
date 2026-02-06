
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class ResultData
    {
        public DataObjectResult Data { get; set; }

        public MetaResult Meta { get; set; }

        public static ResultData Set(Response model)
        {
            if (model is null) return null;

            return new ResultData
            {
                Data = DataObjectResult.Set(model.Data?.Data),
                Meta = MetaResult.Set(model.Meta)
            };
        }
    }
}
