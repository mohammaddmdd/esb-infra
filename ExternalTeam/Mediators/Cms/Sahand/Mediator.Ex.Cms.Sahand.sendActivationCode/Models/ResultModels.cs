using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Shared;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Linq;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models
{
    public interface IResult
    {
        public int Status { get; set; }
        public string Description { get; set; }
    }

    public class SuccessResult : IResult
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public SuccessResultData Result { get; set; }

        public static IResult Create(Response response, Message message)
        {
            if (message is null)
                return null;

            return new SuccessResult
            {
                Status = (int)SahandStatusType.Success,
                Description = message.FaMessage,
                Result = SuccessResultData.Create(response)
            };
        }
    }

    public class UnSuccessResult : IResult
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public List<UnSuccessResultData> Result { get; set; }

        internal static IResult CreateException(MediatorException exception)
        {
            var result = new UnSuccessResult
            {
                Description = string.Empty,
                Status = (int)SahandStatusType.BusinessException,
                Result = GetUnsuccessResult(exception),
            };
            return result;
        }

        internal static IResult CreateException()
        {
            var result = new UnSuccessResult
            {
                Description = string.Empty,
                Status = (int)SahandStatusType.BusinessException,
                Result = new List<UnSuccessResultData>()
                {
                    new UnSuccessResultData
                    {
                        Code = SendActivationCodeConst.InvalidJson,
                        Description = SendActivationCodeConst.InvalidJson
                    }
                },
            };
            return result;
        }

        internal static List<UnSuccessResultData> GetUnsuccessResult(MediatorException ex)
        {
            var unSuccesses = new List<UnSuccessResultData>();
            if (ex.ErrorList.Any())
            {

                foreach (var e in ex.ErrorList)
                {
                    switch (e.Code)
                    {
                        case (int)RsCodeType.RequiredParameterIsNotEntered:
                            unSuccesses.Add(new UnSuccessResultData
                            {
                                Code = SendActivationCodeConst.Require,
                                Description = SendActivationCodeConst.Require,
                                Param = e.ParamName
                            });
                            break;

                        case (int)RsCodeType.InvalidBase64Length:
                            unSuccesses.Add(new UnSuccessResultData
                            {
                                Code = SendActivationCodeConst.InvalidLength,
                                Description = SendActivationCodeConst.InvalidLength,
                                Param = e.ParamName,
                                Values = new List<object> { ((ErrorItemWithValue)e).Values[0] }
                            });
                            break;

                        case (int)RsCodeType.InvalidFormat:
                        case (int)RsCodeType.InvalidDateFormat:
                            unSuccesses.Add(new UnSuccessResultData
                            {
                                Code = SendActivationCodeConst.InvalidFormat,
                                Description = SendActivationCodeConst.InvalidFormat,
                                Param = e.ParamName,
                                Values = new List<object> { ((ErrorItemWithValue)e).Values[0] }
                            });
                            break;
                        default:
                            unSuccesses.Add(new UnSuccessResultData
                            {
                                Code = SendActivationCodeConst.Require,
                                Description = SendActivationCodeConst.Require,
                                Param = e.ParamName,
                            });
                            break;
                    }
                }
            }
            else
            {
                unSuccesses.Add(new UnSuccessResultData
                {
                    Code = SendActivationCodeConst.Require,
                    Description = SendActivationCodeConst.Require,
                });
            }
            return unSuccesses;
        }
        internal static IResult CreateFailed(int status, string message, List<UnSuccessResultData> errorList = null)
        {
            if (message == null)
                return null;

            return new UnSuccessResult
            {
                Status = status,
                Description = message,
                Result = errorList
            };
        }
    }
}
