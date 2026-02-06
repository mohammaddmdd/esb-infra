using ServiceBus.ApiGateway.Core.Infra.Utility;

namespace ServiceBus.Dashboard.Core.Business.Options
{
    public class MediatorsSettingOption
    {
        public bool LoadMediatorsFromDB { get; set; }
        public string MediatorsFilePath { get; set; }
        public DllsForCompileOptions DllsForCompile { get; set; }

        public void Set(MediatorsSettingOption mediatorsSettingOption)
        {
            LoadMediatorsFromDB = mediatorsSettingOption.LoadMediatorsFromDB;
            MediatorsFilePath = mediatorsSettingOption.MediatorsFilePath;
            DllsForCompile = mediatorsSettingOption.DllsForCompile;
        }
    }
}
