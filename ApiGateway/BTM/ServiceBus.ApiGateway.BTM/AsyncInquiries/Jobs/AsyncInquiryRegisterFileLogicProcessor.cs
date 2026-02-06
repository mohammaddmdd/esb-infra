using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BTM.Domain.AsyncInqueryRequest;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Ocsp;
using Renci.SshNet;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Models.AsyncInquiry;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;

public class AsyncInquiryRegisterFileLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<AsyncInquiryRegisterFileOptions, AsyncInquiryRegisterFileLogicProcessor>
{
    public AsyncInquiryRegisterFileLogicProcessor(ILogger<AsyncInquiryRegisterFileLogicProcessor> logger,
        TransactionsContext dbContext,
        NodeActiveRetainer nodeActiveRetainer,
        IActiveMqHandler activeMqHandler
        )
        : base(dbContext, nodeActiveRetainer, logger, activeMqHandler) { }

    public async override Task Process(object state)
    {
        using (LogContext.PushProperty("JobId", $"AsyncInquiryJob"))
            Logger.LogDebug("AsyncInquirySrv DoAct func started");
        var dateTimeNow = DateTime.Now;
        try
        {
            var asyncInquiryRequests = await DataContext.AsyncInquiryFile
                    .Include(m => m.AsyncInquiry)
                    .ThenInclude(m => m.AsyncInquiryDetails.OrderByDescending(m => m.RefId).Take(1))
                    .Where(a =>
                        a.AsyncInquiry.State == 3 &&
                        a.State == 0
                        )
                    .OrderBy(m => m.AsyncInquiry.RegistrationDate)
                    //.ThenByDescending(m => m)
                    .Take(1)
                    .ToListAsync();


            await HandleAsyncInquiryFile(asyncInquiryRequests);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, ex.Message);
        }
        Logger.LogDebug("AsyncInquirySrv DoAct finished.");
    }

    private async Task HandleAsyncInquiryFile(List<AsyncInquiryFile> asyncInquirtFiles)
    {
        foreach (var file in asyncInquirtFiles)
        {
            using (LogContext.PushProperty("JobId", $"{file.AsyncInquiry.RequestId}_AsyncInquiryRegisterFileJob"))
            {
                try
                {
                    ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                    string ipAddress = _serviceOptions.SftpIp;
                    int port = _serviceOptions.SftpPort;
                    string basePath = _serviceOptions.SftpFilesPath;
                    string userName = _serviceOptions.SftpUsername;
                    string password = _serviceOptions.SftpPassword;
                    int batchSize = _serviceOptions.BatchCountSaving;
                    var arrayDetected = false;
                    int itemIndex = 0;
                    bool hasError = false;


                    var sftpClient = new SftpClient(ipAddress, port, userName, password);
                    sftpClient.Connect();


                    Logger.LogDebug("sftp connected");
                    var path = $"{file.Path}";
                    Stream sftpfile = sftpClient.OpenRead(path);

                    JsonSerializer serializer = new JsonSerializer();
                    using (StreamReader sr = new StreamReader(sftpfile))
                    {
                        using (JsonReader reader = new JsonTextReader(sr))
                        {
                            int tempCounter = 0;
                            while (reader.Read() && !hasError)
                            {
                                if (reader.TokenType == JsonToken.StartArray)
                                {
                                    arrayDetected = true;
                                    continue;
                                }
                                else if (reader.TokenType == JsonToken.EndArray)
                                {
                                    arrayDetected = false;
                                    break;
                                }
                                
                                if (reader.TokenType == JsonToken.StartObject && arrayDetected)
                                {
                                    if (file.AsyncInquiry.AsyncInquiryDetails.Any() && itemIndex <= file.AsyncInquiry.AsyncInquiryDetails.LastOrDefault().RefId)
                                    {
                                        itemIndex++;
                                        continue;
                                    }

                                    var obj = JToken.Load(reader);

                                    if (string.IsNullOrWhiteSpace(obj["RefId"].ToSafeString()))
                                    {
                                        file.AsyncInquiry.CompleteDate = DateTime.Now;
                                        file.AsyncInquiry.State = 4;
                                        file.State = 0;
                                        file.AsyncInquiry.FileErrorResponse = "شناسه مرجع برای تمام آیتم‌ها اجباری است";
                                        DataContext.SaveChanges();

                                        await DataContext
                                            .AsyncInquiryDetail
                                            .Include(m => m.AsyncInquiry)
                                            .Where(m => m.AsyncInquiry.TrackerId == file.AsyncInquiry.TrackerId)
                                            .ExecuteDeleteAsync();

                                        Logger.LogWarning($"RefId is null, itemIndex: {itemIndex}, trackerId: {file.AsyncInquiry.TrackerId}");

                                        tempCounter = 0;
                                        hasError = true;
                                    }

                                    int refId = obj["RefId"].ToSafeInt();
                                    if (refId != itemIndex)
                                    {
                                        file.AsyncInquiry.CompleteDate = DateTime.Now;
                                        file.AsyncInquiry.State = 4;
                                        file.State = 0;
                                        file.AsyncInquiry.FileErrorResponse = "شناسه مرجع می‌بایست عددی و منطبق بر شماره آیتم باشد";
                                        DataContext.SaveChanges();

                                        await DataContext
                                            .AsyncInquiryDetail
                                            .Include(m => m.AsyncInquiry)
                                            .Where(m => m.AsyncInquiry.TrackerId == file.AsyncInquiry.TrackerId)
                                            .ExecuteDeleteAsync();

                                        Logger.LogWarning($"RefId not matched to itemIndex, refId: {refId}, itemIndex: {itemIndex}, trackerId: {file.AsyncInquiry.TrackerId}");

                                        hasError = true;
                                    }

                                    file.AsyncInquiry.AsyncInquiryDetails.Add(new AsyncInquiryDetail
                                    {
                                        RefId = refId,
                                        RequestBody = obj.ToString(),
                                        RetryCount = 0,
                                        LastTryTime = DateTime.MinValue,
                                        UpdateDate = DateTime.Now,
                                        ResponseBody = null,
                                        ResponseDate = null,
                                        RsCode = null,
                                    });

                                    itemIndex++;
                                    tempCounter++;

                                    if (tempCounter >= batchSize)
                                    {
                                        file.UpdateDate = DateTime.Now;
                                        DataContext.SaveChanges();
                                        tempCounter = 0;
                                    }

                                    continue;
                                }
                                else
                                {
                                    file.AsyncInquiry.CompleteDate = DateTime.Now;
                                    file.AsyncInquiry.State = 4;
                                    file.State = 0;
                                    file.AsyncInquiry.FileErrorResponse = "فایل ارسالی به فرمت آرایه‌ای از آبجکت‌ها نمی‌باشد";
                                    DataContext.SaveChanges();

                                    Logger.LogWarning($"arrayDetected is false, itemIndex: {itemIndex}, trackerId: {file.AsyncInquiry.TrackerId}");

                                    hasError = true;
                                }
                            }
                            if (!hasError)
                            {
                                file.State = 1;
                                file.UpdateDate = DateTime.Now;
                                DataContext.SaveChanges();
                                tempCounter = 0;
                            }

                            var isProcessingFiles = await DataContext.AsyncInquiryFile.AnyAsync(m => m.AsyncInquiry.TrackerId == file.AsyncInquiry.TrackerId && m.State != 1);
                            if (!isProcessingFiles)
                            {
                                file.AsyncInquiry.State = 0;
                                DataContext.SaveChanges();
                            }
                        }
                    }
                    sftpfile.Close();
                    sftpClient.Disconnect();
                    Logger.LogDebug("sftp disconnect");

                    //Logger.LogInformation("AsyncInquiry state change to 2 and sent to queue");
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "HandleAsyncInquiryFile Error");

                    try
                    {
                        file.AsyncInquiry.CompleteDate = DateTime.Now;
                        file.AsyncInquiry.State = 4;
                        file.State = 0;
                        file.AsyncInquiry.FileErrorResponse = "فایل ارسالی به فرمت آرایه‌ای از آبجکت‌ها نمی‌باشد";
                        DataContext.SaveChanges();
                    }
                    catch (Exception exinner)
                    {
                        Logger.LogError(ex, "HandleAsyncInquiryFile Error db SaveChanges");
                    }
                }
            }
        }
    }
}