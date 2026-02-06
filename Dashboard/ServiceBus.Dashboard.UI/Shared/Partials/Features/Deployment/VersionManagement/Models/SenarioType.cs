using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ServiceBus.Dashboard.UI.Shared.Partials.Features.Deployment.VersionManagement.Models
{
    public enum SenarioType
    {
        [Description("بیلد مدیاتورها برای نسخه")]
        Build = 0,
        [Description("انتقال مدیاتورها به نسخه دیگر")]
        Transfer = 1,
        [Description("مدیریت مدیاتور در دیتابیس")]
        DataBase = 2,
        [Description("آماده سازی نسخه نصبی")]
        Publish = 3,
    }

}
