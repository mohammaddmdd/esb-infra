using Dapper;
using Newtonsoft.Json;
using SimulatorConvertor.Helpers;
using SimulatorConvertor.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SimulatorConvertor
{
    class Program
    {
        static async Task Main(string[] args)
        {

            var original = JsonConvert.DeserializeObject<List<Simulat>>(File.ReadAllText(@"D:\config.txt"));
            await ExecuteModuleQuery();

            var objects1 = original
                .Where(w => w.RequestSoapAction == String.Empty)
                .Where(w => w.Conditions.Count == 1)
                .Where(w => w.Conditions.Any(a => a.Place.Equals("Content", StringComparison.OrdinalIgnoreCase)))
                .OrderBy(o => o.RequestedPath).ToList();

            await Method1(objects1);

            var objects2 = original.Except(objects1).ToList()
                .Where(w => w.RequestSoapAction != String.Empty)
                .Where(w => w.Conditions.Count == 1)
                .Where(w => w.Conditions.Any(a => a.Place.Equals("Content", StringComparison.OrdinalIgnoreCase)))
                .OrderBy(o => o.RequestSoapAction).ToList();

            await Method2(objects2);

            var objects3 = original.Except(objects1).Except(objects2).ToList()
                .Where(w => w.RequestSoapAction == String.Empty)
                .Where(w => w.Conditions.Count == 1)
                .Where(w => w.Conditions.Any(a => a.Place.Equals("QueryString", StringComparison.OrdinalIgnoreCase)))
                .OrderBy(o => o.RequestedPath).ToList();

            await Method3(objects3);

            var objects4 = original.Except(objects1).Except(objects2).Except(objects3).ToList()
                .Where(w => w.RequestSoapAction == String.Empty)
                .Where(w => w.Conditions.Count == 1)
                .Where(w => w.Conditions.Any(a => a.Place.Equals("Header", StringComparison.OrdinalIgnoreCase)))
                .OrderBy(o => o.RequestedPath).ToList();

            await Method4(objects4);

            var objects5 = original.Except(objects1).Except(objects2).Except(objects3).Except(objects4).ToList()
                 .Where(w => w.RequestSoapAction == String.Empty)
                .Where(w => w.Conditions.Count == 3)
                 .OrderBy(o => o.RequestedPath).ToList();

            await Method5(objects5);

            var objects6 = original.Except(objects1).Except(objects2).Except(objects3).Except(objects4).Except(objects5).OrderBy(o => o.RequestedPath).ToList();

            await Method6(objects6);
        }


        static async Task Method1(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();
            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestedPath)
                    {
                        tracker = obj.RequestedPath;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestedPath },
                            {"path",obj.RequestedPath },
                            {"contentType",obj.ContentType}
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                            $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'POST',NULL,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                            );
                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestedPath)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType",obj.ContentType },
                            {"@apiId",apiId },
                        };
                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions.First().Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                            $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'Body',@keyValue,1,@scenarioId,NULL,GetDate(),GetDate())", dic
                            );
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        static async Task Method2(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();

            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestSoapAction)
                    {
                        tracker = obj.RequestSoapAction;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestSoapAction },
                            {"path",string.IsNullOrEmpty(obj.RequestedPath.Trim('/'))?null:obj.RequestedPath },
                            {"contentType","text/xml"},
                            {"soap",obj.RequestSoapAction }
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}' AND SoapAction= N'{obj.RequestSoapAction}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                            $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'POST',@soap,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                            );

                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestSoapAction)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType","text/xml" },
                            {"@apiId",apiId },
                        };

                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions.First().Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                            $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'Body',@keyValue,1,@scenarioId,NULL,GetDate(),GetDate())", dic
                            );
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        static async Task Method3(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();

            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestedPath)
                    {
                        tracker = obj.RequestedPath;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestedPath },
                            {"path",obj.RequestedPath },
                            {"contentType","text/plain"}
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                            $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'GET',NULL,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                            );
                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestedPath)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType",obj.ContentType },
                            {"@apiId",apiId },
                        };
                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions.First().Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                            $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'QueryString',@keyValue,1,@scenarioId,NULL,GetDate(),GetDate())", dic
                            );
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        static async Task Method4(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();

            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestedPath)
                    {
                        tracker = obj.RequestedPath;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestedPath },
                            {"path",obj.RequestedPath },
                            {"contentType",obj.ContentType}
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                            $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'POST',NULL,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                            );
                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestedPath)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType",obj.ContentType },
                            {"@apiId",apiId },
                        };
                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions.First().Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                            $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'Header',@keyValue,1,@scenarioId,NULL,GetDate(),GetDate())", dic
                            );
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        static async Task Method5(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();

            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestedPath)
                    {
                        tracker = obj.RequestedPath;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestedPath },
                            {"path",obj.RequestedPath },
                            {"contentType",obj.ContentType}
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                                $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'POST',NULL,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                                );
                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestedPath)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType",obj.ContentType },
                            {"@apiId",apiId },
                        };
                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);
                        dic = new Dictionary<string, object>
                            {
                                {"operator",obj.Conditions[1].Operator.ToUpper() },
                                {"scenarioId",scenarioId },
                            };

                        var pId = await db.ExecuteScalarAsync<int>(
                           $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,@operator,NULL,NULL,1,@scenarioId,NULL,GetDate(),GetDate()) select @@IDENTITY", dic
                                );

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions[0].Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                            $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'{(obj.Conditions[0].Place == "Content" ? "Body" : obj.Conditions[0].Place)}',@keyValue,1,@scenarioId,{pId},GetDate(),GetDate())", dic
                            );

                        dic = new Dictionary<string, object>
                        {
                            {"keyValue",obj.Conditions[2].Value },
                            {"scenarioId",scenarioId },
                        };

                        await db.ExecuteAsync(
                           $@"INSERT INTO [Simulator].[Condition]([Description],[Operator],[KeyCell],[KeyValue],[IgnoreCase],[ScenarioId],[ParentId],[CreationDate],[ModifyDate])
                               VALUES(NULL,NULL,'{(obj.Conditions[2].Place == "Content" ? "Body" : obj.Conditions[2].Place)}',@keyValue,1,@scenarioId,{pId},GetDate(),GetDate())", dic
                           );

                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        static async Task Method6(List<Simulat> objects)
        {
            string tracker = string.Empty;
            int apiId = 0;
            int counter = 1;
            Dictionary<string, object> dic;
            var db = new Context();

            foreach (var obj in objects)
            {
                try
                {
                    if (tracker != obj.RequestedPath)
                    {
                        tracker = obj.RequestedPath;
                        dic = new Dictionary<string, object>
                        {
                            {"name",obj.RequestedPath },
                            {"path",obj.RequestedPath },
                            {"contentType",obj.ContentType}
                        };

                        var dbId = await db.QueryAsync<ModuleApi>($@"select Id FROM Simulator.ModuleApi WHERE Path = N'{obj.RequestedPath}'");

                        if (dbId != null && dbId.Any())
                            apiId = dbId.First().Id;
                        else
                            apiId = await db.ExecuteScalarAsync<int>(
                            $@"INSERT INTO [Simulator].[ModuleApi]([Name],[Description],[Path],[ContentType],[HttpMethod],[SoapAction],[SuccessHttpStatusCode],[FailedHttpStatusCode],[SuccessBody],[FailedBody],[SuccessHeaders],[FailedHeaders],[TimeOut],[State],[ModuleId],[ExecuteMode],[UniqueIdentifier],[CreationDate],[ModifyDate])
                           VALUES(@name,NULL,@path,@contentType,'POST',NULL,200,400,NULL,NULL,NULL,NULL,500,'Active',1,'Normal',NULL,getDate(),getDate())
                            select @@IDENTITY", dic
                            );
                        counter = (await db.QueryAsync<int>($@"select Count(*) from [Simulator].[Scenario] where ModuleApiId={apiId}")).FirstOrDefault() + 1;
                    }

                    if (tracker == obj.RequestedPath)
                    {
                        var statusCode = (HttpStatusCode)Enum.Parse(typeof(HttpStatusCode), obj.HttpStatusCode, true);
                        dic = new Dictionary<string, object>
                        {
                            {"name",$"{obj.HttpStatusCode}-{counter++}" },
                            {"statusCode",(int)statusCode },
                            {"resBody",obj.ResponseBody },
                            {"contentType",obj.ContentType },
                            {"@apiId",apiId },
                        };
                        dic.Add("@responseHeader", obj.ResponseHeaders != null ? CommonHelper.ConvertDictionaryToJson(obj.ResponseHeaders) : null);
                        var scenarioId = await ExecuteScenarioQuery(db, dic);

                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            Console.WriteLine("Done...");

        }

        private static async Task ExecuteModuleQuery()
        {
            var db = new Context();
            await db.ExecuteScalarAsync<int>(
                           $@"INSERT INTO [Simulator].[Module]([Name],[Description],[State],[CreationDate],[ModifyDate])
                           VALUES('Old Simulator',NULL,'Active',getDate(),getDate())");
        }
        private static async Task<int> ExecuteScenarioQuery(Context dbContext, Dictionary<string, object> dic)
        {
            return await dbContext.ExecuteScalarAsync<int>(
                             $@"INSERT INTO [Simulator].[Scenario]([Name],[Description],[HttpStatusCode],[ResponseBody],[ContentType],[State],[ModuleApiId],[ResponseHeader],[CreationDate],[ModifyDate])
                               VALUES(@name,NULL,@statusCode,@resBody,@contentType,'Active',@apiId,@responseHeader,getDate(),getDate())
                               select @@IDENTITY", dic
                             );
        }
    }
}