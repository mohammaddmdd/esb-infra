using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiRegexSmallModel
    {
        public string Pattern { get; set; }
        public ModuleApiLogPort LogPort { get; set; }
        public string ReplacePattern { get; set; }
        public static ModuleApiRegexSmallModel Set(ModuleApiRegex model)
        {
            if (model == null)
                return null;
            return new ModuleApiRegexSmallModel
            {
                Pattern = model.RegexRoll?.Pattern.Replace("{{{}}}", Regex.Replace(model.RegexInput ?? "", @"\t|\n|\r", "")),
                LogPort = model.LogPort,
                ReplacePattern = Regex.Replace(model.ReplacePattern ?? "", @"\t|\n|\r", "")
            };
        }
    }
}
