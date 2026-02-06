using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MBSModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.SharedModel.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.UI.Handlers.SharedUIServices;

public class NexusServiceManager
{
    private readonly IConfiguration configuration;
    private readonly ILogger<NexusServiceManager> logger;
    string nexusUrl, nexusUsername, nexusPassword, nexusRepository;
    public NexusServiceManager(IConfiguration configuration, ILogger<NexusServiceManager> logger)
    {
        this.configuration = configuration;
        this.logger = logger;
        nexusUrl = configuration.GetValue<string>("NexusConfig:Url").TrimEnd('/');
        nexusUsername = configuration.GetValue<string>("NexusConfig:Username");
        nexusPassword = configuration.GetValue<string>("NexusConfig:Password");
        nexusRepository = configuration.GetValue<string>("NexusConfig:Repository");
    }

    public async Task ImportFile(string directory, byte[] file, string filename)
    {
        string url = $"{nexusUrl}/service/rest/v1/components?repository={nexusRepository}";

        var restRequest = new RestRequest(url, Method.Post);
        restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
        var options = new RestClientOptions(nexusUrl)
        {
            Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword)
        };
        var client = new RestClient(options);

        restRequest.AddFile("raw.asset1", file, filename);
        restRequest.AddHeader("Content-Type", "multipart/form-data");
        restRequest.AddParameter("raw.directory", directory);
        restRequest.AddParameter("raw.asset1.filename", filename);

        var data = await client.ExecuteAsync<NexusSearchComponentRoot>(restRequest);
        if (data.StatusCode == System.Net.HttpStatusCode.OK)
        {
            //return data.Data?.Items;
        }
        else
        {
            //log and err
        }
    }

    //public NexusComponent DownloadFile(string nexusPath)
    //{

    //}

    public async Task Clean(string directory)
    {
        logger.LogInformation($"Cleaning repo. directory: {directory}");
        var components = await SearchFiles(directory, false);
        foreach (var item in components)
        {
            var isRemoved = await RemoveFile(item.Id);
            logger.LogInformation($"item: {item.Name}, removed: {isRemoved}");
        }
    }

    public async Task<bool> RemoveFile(string componentId)
    {
        string url = $"{nexusUrl}/service/rest/v1/components/{componentId}";

        var restRequest = new RestRequest(url, Method.Delete);
        restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
        var options = new RestClientOptions(nexusUrl)
        {
            Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword),
            MaxTimeout = int.MaxValue,
            RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
        };
        var client = new RestClient(options);

        var data = await client.ExecuteAsync(restRequest);
        if (data.StatusCode == System.Net.HttpStatusCode.NoContent) return true;
        else return false;
    }

    public async Task<List<NexusComponent>> SearchFiles(string directory, bool isReloadComponents)
    {
        if (isReloadComponents)
        {
            var pathList = await Download($"{nexusUrl}/repository/{nexusRepository}/versioning-repo/DO_NOT_DELETE_UI.txt?q={DateTime.Now.ToString()}");
            if (pathList != null)
            {
                //StreamReader reader = new StreamReader(pathList);
                string text = GetFromByte(pathList);
                string[] lines = text.Replace("\r", "").Split('\n');
                foreach (var item in lines)
                    if (!string.IsNullOrWhiteSpace(item))
                        _ = await Download($"{item}");
            }
        }
        
        string url = $"{nexusUrl}/service/rest/v1/search";
        //logger.LogInformation($"SearchFiles {url}");

        var param = new Dictionary<string, string>();
        param.Add("direction", "asc");//The direction to sort records in, defaults to ascending ('asc') for all sort fields, except version, which defaults to descending ('desc')
        param.Add("repository", nexusRepository);//Repository name
        if (!string.IsNullOrWhiteSpace(directory))
            param.Add("group", $"{directory}*");//Component group
        //param.Add("", "");
        //param.Add("", "");
        var newUrl = new Uri(QueryHelpers.AddQueryString(url, param));
        //logger.LogInformation($"SearchFiles new {newUrl}");

        var restRequest = new RestRequest(newUrl, Method.Get);
        restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
        var options = new RestClientOptions(nexusUrl)
        {
            Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword)
        };

        options.RemoteCertificateValidationCallback =
                (sender, certificate, chain, sslPolicyErrors) => true;

        ServicePointManager.ServerCertificateValidationCallback +=
            (sender, certificate, chain, sslPolicyErrors) => true;


        var client = new RestClient(options);


        var data = await client.ExecuteAsync<NexusSearchComponentRoot>(restRequest);
        //logger.LogInformation($"SearchFiles {data.StatusCode} -- {(data.Data == null ? "-null-" : data.Data.Items.Count())}");
        if (data.StatusCode == System.Net.HttpStatusCode.OK)
        {
            return data.Data?.Items;
        }
        else
        {
            //log and err
        }

        return new List<NexusComponent>();
    }

    public async Task<Stream> Download(NexusComponentAsset asset)
    {
        string url = $"{asset.DownloadUrl}";
        var restRequest = new RestRequest(url, Method.Get);
        restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
        var options = new RestClientOptions(nexusUrl)
        {
            Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword),
            MaxTimeout = int.MaxValue,
            RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
        };
        var client = new RestClient(options);

        ServicePointManager.ServerCertificateValidationCallback +=
            (sender, certificate, chain, sslPolicyErrors) => true;

        //var sss = await client.DownloadDataAsync(restRequest);
        return await client.DownloadStreamAsync(restRequest);
    }

    public async Task<byte[]> Download(string filePath)
    {
        string url = $"{filePath}";
        var restRequest = new RestRequest(url, Method.Get);
        restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
        var options = new RestClientOptions(nexusUrl)
        {
            Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword),
            MaxTimeout = int.MaxValue,
            RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
        };
        var client = new RestClient(options);

        ServicePointManager.ServerCertificateValidationCallback +=
            (sender, certificate, chain, sslPolicyErrors) => true;

        //var sss = await client.DownloadDataAsync(restRequest);
        return await client.DownloadDataAsync(restRequest);
    }

    string GetFromByte(byte[] bytes)
    {
        return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
    }
}

public class NexusSearchComponentRoot
{
    public List<NexusComponent> Items { get; set; }
    public string ContinuationToken { get; set; }
}

public class NexusComponent
{
    public string Id { get; set; }
    public string Repository { get; set; }
    public string Format { get; set; }
    public string Group { get; set; }
    public string Name { get; set; }
    //public string Version { get; set; }
    public List<NexusComponentAsset> Assets { get; set; }
}

public class NexusComponentAsset
{
    public string DownloadUrl { get; set; }
    public string Path { get; set; }
    public string Id { get; set; }
    public string ContentType { get; set; }
    public DateTime LastModified { get; set; }
    public long FileSize { get; set; }
}
