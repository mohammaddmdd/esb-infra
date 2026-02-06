using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.Verification.Models
{
    public class SahandResponseModel
    {
        [JsonProperty("status")]
        public int Status { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("result")]
        public List<Result> Result { get; set; }

        public static SahandResponseModel SetSignatureNotFound()
        {
            return new SahandResponseModel()
            {
                Status = 401,
                Description = "\"Signature\" header required in request header",
                Result = new List<Result>()
                {
                    new Result()
                    {
                        Code = "SIGNATURE_HEADERS_NOT_FOUND",
                        Param = "",
                        Description = ""
                    }
                }
            };
        }

        public static SahandResponseModel SetSignedHeadersNotFound()
        {
            return new SahandResponseModel()
            {
                Status = 401,
                Description = "\"SignedHeaders\" header required in request header",
                Result = new List<Result>()
                {
                    new Result
                    {
                        Code = "SIGNED_HEADERS_NOT_FOUND",
                        Param = "",
                        Description = ""
                    }
                }
            };
        }

        public static SahandResponseModel SetHostNotFound()
        {
            return new SahandResponseModel()
            {
                Status = 401,
                Description = "\"host\" header required in request header",
                Result = new List<Result>()
                {
                    new Result()
                }
            };
        }

        public static SahandResponseModel SetCryptographyError(string paramName)
        {
            return new SahandResponseModel()
            {
                Status = 400,
                Description = "cryptography error",
                Result = new List<Result>()
                {
                    new Result
                    {
                        Code = "CRYPTOGRAPHY_ERROR",
                        Param = paramName,
                        Description = "cryptography error"
                    }
                }
            };
        }

        public static SahandResponseModel SetInvalidJsonFormat()
        {
            return new SahandResponseModel()
            {
                Status = 400,
                Description = "Invalid json format",
                Result = new List<Result>()
                {
                    new Result
                    {
                        Code = "INVALID_JSON",
                        Param = "",
                        Description = "invalid json"
                    }
                }
            };
        }

        public static SahandResponseModel SetGlobalError()
        {
            return new SahandResponseModel()
            {
                Status = 401,
                Description = "Invalid credential",
                Result = new List<Result>()
                {
                    new Result
                    {
                        Code = "INVALID_CREDENTIAL",
                        Param = "",
                        Description = "Invalid credential"
                    }
                }
            };
        }
    }

    public class Result
    {
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("param")]
        public string Param { get; set; }
        [JsonProperty("values")]
        public object[] Values { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
