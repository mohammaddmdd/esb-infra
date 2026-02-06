namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models.SubModels
{
    public class SystemMetaDataModel
    {
        public string Key { get; set; }

        public string Value { get; set; }

        public static SystemMetaDataModel Create(SystemMetaDataModel systemMetaDatas)
        {
            if (systemMetaDatas is null) return null;

            return new SystemMetaDataModel
            {
                Key = systemMetaDatas.Key,
                Value = systemMetaDatas.Value,
            };
        }
    }
}
