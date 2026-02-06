
namespace Mediator.Ex.Sahab.File.NationalCardProcessing.Models.SubModels
{
    public class MetaResponse
    {
        public string ShamsiDate { get; set; }

        public string RequestId { get; set; }

        public string Code { get; set; }

        public string SourceType { get; set; }

        public string SourceName { get; set; }

        public string Version { get; set; }
    }

    public class MetaResult
    {
        public string ShamsiDate { get; set; }

        public string RequestId { get; set; }

        public string Code { get; set; }

        public string SourceType { get; set; }

        public string SourceName { get; set; }

        public string Version { get; set; }

        public static MetaResult Set(MetaResponse model)
        {
            if (model is null) return null;

            return new MetaResult
            {
                Code= model.Code,
                RequestId= model.RequestId,
                ShamsiDate= model.ShamsiDate,
                SourceName= model.SourceName,
                SourceType= model.SourceType,
                Version= model.Version
            };
        }
    }
}
