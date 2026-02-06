using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetAllUseTypes.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.UseTypes == null || responseModel.UseTypes.Entry == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Result = responseModel.UseTypes.Entry.Select(d => new Result
                {
                    UseType = d.String,
                    KeyValues = d.List.KeyValueVO.Select(x => new KeyValue
                    {
                        Key = x.Key,
                        Value = x.Value
                    }).ToList()
                }).ToList()
            };
        }
    }
    public class Result
    {
        public List<KeyValue> KeyValues { get; set; }

        public string UseType { get; set; }
    }
    public class KeyValue
    {
        public string Key { get; set; }

        public string Value { get; set; }
    }
}
