using Newtonsoft.Json;
using Simulator.Shared.Enums;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Models.Options;
using Simulator.Shared.Models.PostmanModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Simulator.Shared.Helpers
{
    public class PostmanGenerator
    {
        public static Postman Generate(Scenario scenario, PostmanOptions postmanOptions)
        {
            var postman = new Postman()
            {
                Info = new Info($"{scenario.ScenarioModuleApi.Name}")
            };

            var parentCondition = scenario.Conditions.FirstOrDefault(c => c.ParentId == null);

            var result = CreatePostman(scenario, postman, parentCondition, postmanOptions);

            foreach (var item in result.Item)
            {
                var ApiKeyHeader = item.Request.Header.FirstOrDefault(h => h.Key == "ApiKey");
                if (ApiKeyHeader == null)
                    item.Request.Header.Add(new HeaderItem()
                    {
                        Key = "ApiKey",
                        Value = scenario.Area.ApiKeys.FirstOrDefault().Value
                    });

                var contentTypeHeader = item.Request.Header.FirstOrDefault(h => h.Key == "Content-Type");
                if (contentTypeHeader == null)
                    item.Request.Header.Add(new HeaderItem()
                    {
                        Key = "Content-Type",
                        Value = scenario.ScenarioModuleApi.ContentType
                    });
            }

            return result;
        }

        public static Postman Generate(HarimSignEncResult harimSignEncResult, HarimRequest harimRequest, HarimPostmanOptions postmanOptions)
        {
            var uri = harimRequest.HostName.Split(':');
            var host = uri.FirstOrDefault();
            var port = uri.LastOrDefault();

            return new Postman()
            {
                Info = new Info($"HarimIssuary:{DateTime.Now:yyyy/MM/dd-HH:mm}"),
                Item = new List<RequestItem>()
                {
                     new RequestItem()
                     {
                          Name = "HarimIssuary",
                          Request = new Request()
                          {
                              Body =  new Body()
                              {
                                  Mode = "raw",
                                  Raw = harimSignEncResult.Body
                              },
                              Header = new List<HeaderItem>()
                              {
                                  new HeaderItem()
                                  {
                                       Key = "Signature",
                                       Value = harimSignEncResult.Signature,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "Authorization",
                                       Value = harimSignEncResult.AuthorizationHeader,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "SignedHeaders",
                                       Value = harimSignEncResult.SignedHeaders,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "Content-Type",
                                       Value = "application/json",
                                       Type = "text"
                                  }
                              },
                              Method = "Post",
                              Url = new Url(postmanOptions,harimRequest.HarimUrl, host, port)
                              {
                                  Raw = ExtractPath( postmanOptions,harimRequest.HarimUrl,host,port)
                              }
                          }
                     }
                }
            };
        }
        public static Postman Generate(SahandSignEncResult sahandSignEncResult, SahandRequest sahandRequest, SahandPostmanOptions postmanOptions)
        {
            var uri = sahandRequest.HostName.Split(':');
            var host = uri.FirstOrDefault();
            var port = uri.LastOrDefault();

            return new Postman()
            {
                Info = new Info($"SahandIssuary:{DateTime.Now:yyyy/MM/dd-HH:mm}"),
                Item = new List<RequestItem>()
                {
                     new RequestItem()
                     {
                          Name = "HarimIssuary",
                          Request = new Request()
                          {
                              Body =  new Body()
                              {
                                  Mode = "raw",
                                  Raw = sahandSignEncResult.Body
                              },
                              Header = new List<HeaderItem>()
                              {
                                  new HeaderItem()
                                  {
                                       Key = "Signature",
                                       Value = sahandSignEncResult.Signature,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "Authorization",
                                       Value = sahandSignEncResult.AuthorizationHeader,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "SignedHeaders",
                                       Value = sahandSignEncResult.SignedHeaders,
                                       Type = "text"
                                  },
                                  new HeaderItem()
                                  {
                                       Key = "Content-Type",
                                       Value = "application/json",
                                       Type = "text"
                                  }
                              },
                              Method = "Post",
                              Url = new Url(postmanOptions,sahandRequest.SahandUrl, host, port)
                              {
                                  Raw = ExtractPath( postmanOptions,sahandRequest.SahandUrl,host,port)
                              }
                          }
                     }
                }
            };
        }

        private static Postman CreatePostman(Scenario scenario, Postman postman, Condition parentCondition, PostmanOptions postmanOptions)
        {
            if (parentCondition.Operator == null)
            {
                postman.Item.Add(new RequestItem()
                {
                    Name = scenario.Name,
                    Request = new Request()
                    {
                        Body = ExtractConditionBody(parentCondition),
                        Header = ExtractConditionHeaders(parentCondition),
                        Method = scenario.ScenarioModuleApi.HttpMethod.ToString(),
                        Url = new Url(postmanOptions)
                        {
                            Path = scenario.ScenarioModuleApi.Path.Split('/').ToList(),
                            Query = ExtractConditionQuery(parentCondition),
                            Raw = ExtractPath(parentCondition, postmanOptions)
                        }
                    }
                });
            }
            else
                EditPostmanBasedOnOperator(parentCondition, postman, postmanOptions);

            return postman;
        }

        private static Postman EditPostmanBasedOnOperator(Condition condition, Postman postman, PostmanOptions postmanOptions, RequestItem[] copyTarget = null)
        {
            if (condition.Conditions != null)
            {
                if (condition.Operator == Operator.AND)
                {
                    foreach (var cnd in condition.Conditions)
                    {
                        if (postman.Item == null || !postman.Item.Any())
                            CreatePostman(cnd.ConditionScenario, postman, cnd, postmanOptions);
                        else if (cnd.Conditions != null && cnd.Conditions.Any())
                            EditPostmanBasedOnOperator(cnd, postman, postmanOptions);
                        else
                            foreach (var item in postman.Item)
                            {
                                item.Request.Header.AddRange(ExtractConditionHeaders(cnd));
                                item.Request.Body.Raw += ExtractConditionBody(cnd).Raw;
                                var qs = ExtractConditionQuery(cnd);
                                if (qs.Any())
                                {
                                    item.Request.Url.Query.AddRange(qs);
                                    if (cnd.KeyCell == KeyCell.QueryString)
                                        item.Request.Url.Raw += (!item.Request.Url.Raw.Contains('?') ? '?' : '&') + cnd.KeyValue.TrimStart('?');
                                }
                            }
                    }
                }

                if (condition.Operator == Operator.OR)
                {
                    var counter = 0;
                    if (copyTarget == null)
                    {
                        copyTarget = new RequestItem[postman.Item.Count];
                        postman.Item.CopyTo(copyTarget, 0);
                    }
                    else
                        counter++;

                    if (postman.Item == null || !postman.Item.Any())
                    {
                        var backUp = new List<RequestItem>();

                        foreach (var cnd in condition.Conditions)
                        {
                            CreatePostman(cnd.ConditionScenario, postman, cnd, postmanOptions);
                            backUp.AddRange(postman.Item);
                            postman.Item.Clear();
                        }

                        postman.Item.AddRange(backUp.Distinct());
                    }
                    else
                    {
                        foreach (var cnd in condition.Conditions)
                        {
                            counter++;
                            if (cnd.Conditions != null && cnd.Conditions.Any())
                                EditPostmanBasedOnOperator(cnd, postman, postmanOptions, copyTarget);
                            else
                            {
                                if (counter == 1)
                                    postman.Item.Clear();

                                foreach (var item in copyTarget)
                                {
                                    var hdrs = ExtractConditionHeaders(cnd);
                                    hdrs.AddRange(item.Request.Header);
                                    var bdy = ExtractConditionBody(cnd).Raw;
                                    bdy += item.Request.Body.Raw;
                                    var qs = ExtractConditionQuery(cnd);
                                    qs.AddRange(item.Request.Url.Query);
                                    var kv = item.Request.Url.Raw;
                                    if (qs.Any())
                                        kv += cnd.KeyCell == KeyCell.QueryString ? (!item.Request.Url.Raw.Contains('?') ? '?' : '&') + cnd.KeyValue.TrimStart('?') : string.Empty;

                                    postman.Item.Add(new RequestItem()
                                    {
                                        Name = cnd.ConditionScenario.Name,
                                        Request = new Request()
                                        {
                                            Header = hdrs,
                                            Body = new Body() { Raw = bdy, Mode = item.Request.Body.Mode },
                                            Url = new Url(postmanOptions) { Query = qs, Raw = kv, Path = cnd.ConditionScenario.ScenarioModuleApi.Path.Split('/').ToList() },
                                            Method = cnd.ConditionScenario.ScenarioModuleApi.HttpMethod.ToString()
                                        }
                                    });
                                }
                            }
                        }
                    }
                }
            }

            return postman;
        }

        private static List<HeaderItem> ExtractConditionHeaders(Condition condition)
        {
            var headers = new List<HeaderItem>();

            if (condition.KeyCell == KeyCell.Header && condition.IsInclusive.GetValueOrDefault(true))
            {
                var headerObj = JsonConvert.DeserializeObject<Dictionary<string, string>>(condition.KeyValue);
                foreach (var key in headerObj.Keys)
                {
                    headers.Add(new HeaderItem()
                    {
                        Key = key,
                        Value = headerObj[key],
                        Type = "text"
                    });
                }
            }

            return headers;
        }

        private static Body ExtractConditionBody(Condition condition)
        {
            var body = new Body()
            {
                Mode = "raw",
            };
            var builder = new StringBuilder();

            if (condition.KeyCell == KeyCell.Body && condition.IsInclusive.GetValueOrDefault(true))
            {
                builder.AppendLine(condition.KeyValue);
            }

            body.Raw = builder.ToString();
            return body;
        }

        private static List<QueryString> ExtractConditionQuery(Condition condition)
        {
            var queryString = new List<QueryString>();

            if (condition.KeyCell == KeyCell.QueryString && condition.IsInclusive.GetValueOrDefault(true))
            {
                var queryObj = condition.KeyValue.Split('&');
                foreach (var query in queryObj)
                {
                    var queryPart = query.Split('=');
                    queryString.Add(new QueryString()
                    {
                        Key = queryPart.FirstOrDefault(),
                        Value = queryPart.LastOrDefault()
                    });
                }
            }

            return queryString;
        }

        private static string ExtractPath(Condition condition, PostmanOptions postmanOptions)
        {
            var path = $@"{postmanOptions.Protocol}:/\/\{postmanOptions.Host}:{postmanOptions.Port}/\{condition.ConditionScenario.ScenarioModuleApi.Path.TrimStart('/')}";
            if (condition.KeyCell == KeyCell.QueryString)
            {
                path += $"?{condition.KeyValue.TrimStart('?')}";
            }

            return path;
        }

        private static string ExtractPath(HarimPostmanOptions postmanOptions, string url, string host, string port)
        {
            var path = $@"{postmanOptions.Protocol}:/\/\{host}:{port}/\{url.Trim('/')}";
            return path;
        }
        private static string ExtractPath(SahandPostmanOptions postmanOptions, string url, string host, string port)
        {
            var path = $@"{postmanOptions.Protocol}:/\/\{host}:{port}/\{url.Trim('/')}";
            return path;
        }
    }
}
