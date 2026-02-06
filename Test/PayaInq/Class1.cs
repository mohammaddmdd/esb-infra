using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace InquiryPaya
{
    public static class extensions
    {
        public static string[] SplitString(this string input, string splitter)
        {
            return input.Split(new[] { splitter }, StringSplitOptions.RemoveEmptyEntries);
        }
        public static string ToSafeDigit(this string str)
        {
            return !string.IsNullOrWhiteSpace(str) && str.All(char.IsDigit) ? str : "0";
        }
        public static string MergeJsonContent(this string source, string dest)
        {
            JObject sourceJson;
            if (string.IsNullOrEmpty(source) || (!source.Trim().StartsWith("{") && (!source.Trim().StartsWith("["))))
                sourceJson = new JObject();
            else
                sourceJson = JObject.Parse(source);

            sourceJson.Merge(JObject.Parse(dest), new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Union });
            return sourceJson.ToJson();
        }
        public static string ToSafeString(this object obj)
        {
            return (obj ?? string.Empty).ToString();
        }

        public static T JsonDeserialize<T>(this string jsonString)
        {
            var result = (T)(jsonString.JsonDeserialize(typeof(T)));
            return result == null ? default : result;

            //var result = default(T);
            //List<string> errors = new List<string>();
            //List<ErrorItemWithValue> errorList = null;
            //try
            //{
            //    result = JsonConvert.DeserializeObject<T>(jsonString, new JsonSerializerSettings()
            //    {
            //        Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
            //        {
            //            if (errorList == null)
            //                errorList = new List<ErrorItemWithValue>();


            //            var exception = new JException(args.ErrorContext.Error.Message, new List<ErrorItem> { new ErrorItemWithValue { Code = 1038 } });
            //            if (args.ErrorContext.Error is JException error)
            //                exception = error;

            //            var pathSections = args.ErrorContext?.Path?.SplitString(".")?.ToList();
            //            var errorPropertyName = !(args.ErrorContext.Member is null) && !decimal.TryParse(args.ErrorContext.Member.ToSafeString(), out _) ? args.ErrorContext.Member.ToString() : pathSections.LastOrDefault();
            //            errors.Add(errorPropertyName);

            //            string path;
            //            if (!string.IsNullOrEmpty(args.ErrorContext.Path) && args.ErrorContext.Path.ToLower() != errorPropertyName.ToLower())
            //                path = args.ErrorContext.Path.ToLower().EndsWith($".{errorPropertyName.ToLower()}")
            //                ? args.ErrorContext.Path
            //                : $"{args.ErrorContext.Path}.{errorPropertyName}";
            //            else
            //                path = errorPropertyName;

            //            foreach (ErrorItemWithValue item in exception.ErrorItems)
            //                if (!errorList.Any(a => a.Code == item.Code && string.Equals(a.ParamName, errorPropertyName, StringComparison.OrdinalIgnoreCase) && string.Equals(a.ParamPath, path, StringComparison.OrdinalIgnoreCase)))
            //                {
            //                    var val = item.Values != null && item.Values.Any() ? item.Values : null;
            //                    if (val == null)
            //                    {
            //                        try
            //                        {
            //                            var originalVal = JObject.Parse(jsonString).SelectToken(path);
            //                            if (originalVal != null && originalVal.ToString() != JValue.CreateNull().ToString())
            //                                val = new List<object>() { originalVal };
            //                        }
            //                        catch (Exception)
            //                        {
            //                        }
            //                    }
            //                    errorList.Add(new ErrorItemWithValue
            //                    {
            //                        ParamName = errorPropertyName,
            //                        Code = item.Code,
            //                        Desc = item.Desc,
            //                        ParamPath = path,
            //                        Values = val
            //                    });


            //                };

            //            args.ErrorContext.Handled = true;
            //        }
            //    });
            //}
            //catch (Exception ex)
            //{
            //    ex.Data.Add("Type", typeof(T));
            //}

            //if (result == null || errors.Any())
            //{
            //    var exception = new JsonSerializationException();
            //    exception.Data.Add("JsonSerializationRequiredError", errors);
            //    StaticLogger.Logger.Warning($"JsonDeserilizerValidation. Errors: {errors.Aggregate((a, b) => a + "," + b)}");
            //    throw new MediatorException(exception.Message, 1038, errorList, errors);
            //}

            //return result;
        }

        public class ErrorItem
        {
            public string Desc { get; set; }
            public int Code { get; set; }
            public string ParamName { get; set; }
            private string _paramPath;
            public string ParamPath
            {
                get => string.IsNullOrWhiteSpace(_paramPath) ? ParamName : _paramPath;
                set => _paramPath = value;
            }
        }

        public class ErrorItemWithValue : ErrorItem
        {
            public List<object> Values { get; set; }
        }
        public class JException : JsonSerializationException
        {
            public List<ErrorItem> ErrorItems { get; set; }
            public JException(string message, List<ErrorItem> errorItems) : base(message)
            {
                ErrorItems = errorItems;
            }
        }
        public static object JsonDeserialize(this string jsonString, Type T)
        {
            object result = null;
            List<string> errors = new List<string>();
            List<ErrorItemWithValue> errorList = null;
            try
            {
                result = JsonConvert.DeserializeObject(jsonString, T, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        if (errorList == null)
                            errorList = new List<ErrorItemWithValue>();


                        var exception = new JException(args.ErrorContext.Error.Message, new List<ErrorItem> { new ErrorItemWithValue { Code = 1038 } });
                        if (args.ErrorContext.Error is JException error)
                            exception = error;

                        var pathSections = args.ErrorContext?.Path?.SplitString(".")?.ToList();
                        var errorPropertyName = !(args.ErrorContext.Member is null) && !decimal.TryParse(args.ErrorContext.Member.ToSafeString(), out _) ? args.ErrorContext.Member.ToString() : pathSections.LastOrDefault();
                        errors.Add(errorPropertyName);

                        string path;
                        if (!string.IsNullOrEmpty(args.ErrorContext.Path) && args.ErrorContext.Path.ToLower() != errorPropertyName.ToLower())
                            path = args.ErrorContext.Path.ToLower().EndsWith($".{errorPropertyName.ToLower()}")
                            ? args.ErrorContext.Path
                            : $"{args.ErrorContext.Path}.{errorPropertyName}";
                        else
                            path = errorPropertyName;

                        foreach (ErrorItemWithValue item in exception.ErrorItems)
                            if (!errorList.Any(a => a.Code == item.Code && string.Equals(a.ParamName, errorPropertyName, StringComparison.OrdinalIgnoreCase) && string.Equals(a.ParamPath, path, StringComparison.OrdinalIgnoreCase)))
                            {
                                var val = item.Values != null && item.Values.Any() ? item.Values : null;
                                if (val == null)
                                {
                                    try
                                    {
                                        var originalVal = JObject.Parse(jsonString).SelectToken(path);
                                        if (originalVal != null && originalVal.ToString() != JValue.CreateNull().ToString())
                                            val = new List<object>() { originalVal };
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }
                                errorList.Add(new ErrorItemWithValue
                                {
                                    ParamName = errorPropertyName,
                                    Code = item.Code,
                                    Desc = item.Desc,
                                    ParamPath = path,
                                    Values = val
                                });


                            };

                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
                ex.Data.Add("Type", T);
            }

            if (result == null || errors.Any())
            {
                var exception = new JsonSerializationException();
                exception.Data.Add("JsonSerializationRequiredError", errors);
            }

            return result;
        }

        public static T JsonDeserializeWithCheckDuplicate<T>(this string jsonString)
        {
            var result = default(T);
            List<string> errors = new List<string>();
            List<ErrorItemWithValue> errorList = null;
            try
            {
                JToken.Parse(jsonString.ToLower(), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });

                result = JsonDeserialize<T>(jsonString);
            }
            catch (JsonReaderException e)
            {
                if (errorList == null)
                    errorList = new List<ErrorItemWithValue>();



                var path = JObject.Parse(jsonString).Properties().FirstOrDefault(w => w.Name.Equals(e.Path, StringComparison.OrdinalIgnoreCase));

                //errorList.Add(new ErrorItemWithValue
                //{
                //    ParamName = path.Name.SplitString(".")?.ToList().LastOrDefault(),
                //    Code = 1733,
                //    Desc = "ورودی درخواست دارای پارامتر تکراری می باشد",
                //    ParamPath = e.Path,
                //    Values = new List<object>() { path.Value }
                //});

            }
            return result;
        }

        public static T JsonDeserializeWithCheckDuplicate<T>(this string jsonString, List<ErrorItemWithValue> errorList)
        {
            var result = default(T);
            try
            {
                JToken.Parse(jsonString.ToLower(), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                result = JsonDeserialize<T>(jsonString);
            }
            catch (JsonReaderException e)
            {
                if (errorList == null)
                    errorList = new List<ErrorItemWithValue>();

                var obj = JObject.Parse(jsonString, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Ignore });

                var prop = obj.Properties().Last(w => w.Name.Equals(e.Path, StringComparison.OrdinalIgnoreCase));

                var rgx = new Regex($"{prop.Name}");
                jsonString = rgx.Replace(jsonString, $"###***_{Guid.NewGuid()}", 1);

                errorList.Add(new ErrorItemWithValue
                {
                    ParamName = prop.Name,
                    Code = 1733,
                    Desc = "ورودی درخواست دارای پارامتر تکراری می باشد",
                    ParamPath = prop.Path,
                    //Values = new List<object>() { prop.Value.Type == JTokenType.Null ? "null" : prop.Value.ToSafeString()?.Replace("\r", "")?.Replace("\n", "") }
                });

                result = jsonString.JsonDeserializeWithCheckDuplicate<T>(errorList);
            }
            catch (Exception e)
            {
            }
            return result;
        }


        public static T JsonDeserializeUnsafe<T>(this string jsonString)
        {
            return JsonConvert.DeserializeObject<T>(jsonString);
        }
        public static string ToJson(this object obj)
        {
            var result = "";

            try
            {
                result = JsonConvert.SerializeObject(obj);
            }
            catch (Exception ex)
            {
            }

            return result;
        }
        public static string ToSafeJson(this object obj)
        {
            var result = "";
            try
            {


                result = JsonConvert.SerializeObject(obj, new JsonSerializerSettings()
                {
                    Error = delegate (object sender, Newtonsoft.Json.Serialization.ErrorEventArgs args)
                    {
                        args.ErrorContext.Handled = true;
                    }
                });
            }
            catch (Exception ex)
            {
            }

            return result;
        }
    }

}
public class InquiaryFinalTrxStatus
{
    public const string ServiceUrl = "api/InquiaryFinalTrxStatus";

    public class Request
    {
        public string TransactionId { get; set; }
        /// <summary>
        /// به صورت شمسی ارسال گردد. (yyyy/MM/dd)
        /// </summary>
        public string FromDate { get; set; }
        /// <summary>
        /// به صورت شمسی ارسال گردد. (yyyy/MM/dd)
        /// </summary>
        public string ToDate { get; set; }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string TransactionStatus { get; set; }
        public string ErrorMessege { get; set; }
        public string TransactionKind { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCode { get; set; }
        public Result Result { get; set; }
    }

    public class Result
    {
        public string IssuerMessage { get; set; }
        public SatnaResult SatnaResult { get; set; }
        public PayaResult PayaResult { get; set; }
        public int RsCode { get; set; }
    }

    public class PayaResult
    {
        public string RefrenceNumber { get; set; }
        public string ExecutionDate { get; set; }
        public string TransactionDateTime { get; set; }
        public string Amount { get; set; }
        public string BankSwiftCode { get; set; }
        public string State { get; set; }
        public string BranchCode { get; set; }
        public string SourceIban { get; set; }
        public string SourceDepositNumber { get; set; }
        public string DestinationIban { get; set; }
        public string SourceComment { get; set; }
        public string AccountName { get; set; }
        public string NewFormatState { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankName { get; set; }
    }

    public class SatnaResult
    {
        public string SourceReturnDepositNumber { get; set; }
        public string SourceCustomerNumber { get; set; }
        public string SourceName { get; set; }
        public string SourceLastName { get; set; }
        public string Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationBankName { get; set; }
        public string DestinationBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string SendDate { get; set; }
        public string SendTime { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SourceIban { get; set; }
        public string DueDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankSwiftCode { get; set; }
        public string SenderDepositNumber { get; set; }

    }

}

public class TransactionRequestBodySummary
{
    public string NationalCode { get; set; }
}

