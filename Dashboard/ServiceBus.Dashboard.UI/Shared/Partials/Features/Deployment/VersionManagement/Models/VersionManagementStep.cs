using System.ComponentModel;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public enum BuildStateStep
    {
        Start = 0,
        GetBraches = 1,
        SelectBranch = 2,
        ExcludBuildOption = 3,
        GetExcluded = 4,
        ExcludedSelected = 5,
        ExcludedToSolution = 6,
        BuildOption = 7,
        ApplyAll = 8,
        End = 9,
    }

    public enum TransferStateStep
    {
        Start = 0,
        GetBraches = 1,
        SelectBranch = 2,
        TransferBuildOption = 3,
        AllMediators = 4,
        MediatorSelected = 5,
        AllStep = 6,
        End = 7,
    }

    public enum PublishStateStep
    {
        [Description("وضعیت فعلی")]
        CurrentState,
        [Description("انتخاب برنچ")]
        SelectBranch,
        [Description("انتخاب اپلیکیشن و تنظیمات")]
        SelectAppForPublish,
        [Description("مدیریت پابلیش و تنظیمات")]
        Configs,
        [Description("آماده سازی پابلیش")]
        Publishing,
        //[Description("نتیجه پابلیش")]
        //PackagingPublish,
    }
}