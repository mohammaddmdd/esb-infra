using System;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record MediatorRegexModel
    {
        public Guid Id { get; set; }
        public RegexRollModel RegexRoll { get; set; }
        public MediatorLogPort LogPort { get; set; }
        public string RegexInput { get; set; }
        public static MediatorRegexModel Set(MediatorRegex model)
        {
            if (model == null)
                return null;
            return new MediatorRegexModel
            {
                Id = model.Id,
                RegexRoll = RegexRollModel.Set(model.RegexRoll),
                LogPort = model.LogPort,
                RegexInput = model.RegexInput
            };
        }
    }
    public record MediatorRegexSmallModel
    {
        public string Pattern { get; set; }
        public MediatorLogPort LogPort { get; set; }     
        public string ReplacePattern { get; set; }
        public static MediatorRegexSmallModel Set(MediatorRegex model)
        {
            if (model == null)
                return null;
            return new MediatorRegexSmallModel
            {                
                Pattern = model.RegexRoll?.Pattern.Replace("{{{}}}",Regex.Replace(model.RegexInput, @"\t|\n|\r", "")),
                LogPort = model.LogPort,             
                ReplacePattern= !string.IsNullOrWhiteSpace(model.ReplacePattern)?Regex.Replace(model?.ReplacePattern, @"\t|\n|\r", ""):string.Empty
            };
        }
    }
}
