using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using RestSharp;
using RestSharp.Authenticators;
using ServiceBus.Dashboard.Api.SharedModel.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;

public class NexusServiceManager
{
	private readonly IConfiguration configuration;
	string nexusUrl, nexusUsername, nexusPassword, nexusRepository, baseDirectory;
	public NexusServiceManager(IConfiguration configuration)
	{
		this.configuration = configuration;
		nexusUrl = configuration.GetValue<string>("NexusConfig:Url").TrimEnd('/');
		nexusUsername = configuration.GetValue<string>("NexusConfig:Username");
		nexusPassword = configuration.GetValue<string>("NexusConfig:Password");
		nexusRepository = configuration.GetValue<string>("NexusConfig:Repository");
		baseDirectory = "versioning-repo";
	}

	private async Task<bool> ImportFilePure(string directory, byte[] file, string filename)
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
		restRequest.AddParameter("raw.directory", $"{baseDirectory}{(string.IsNullOrEmpty(directory) ? "" : $"/{directory}")}");
		restRequest.AddParameter("raw.asset1.filename", filename);

		var data = await client.ExecuteAsync<NexusSearchComponentRoot>(restRequest);
		if (data.StatusCode == System.Net.HttpStatusCode.NoContent)
		{
			//return data.Data?.Items;
			return true;
		}
		else
		{
			//log and err
			return false;
		}
	}

	public async Task<bool> ImportFile(string directory, byte[] file, string filename)
	{
		StringBuilder path = new StringBuilder();
		directory = directory?.TrimStart('/');

		var isImported = await ImportFilePure(directory, file, filename);
		Console.WriteLine($"uploaded file: {filename} -> {isImported}");
		path.AppendLine($"/repository/{nexusRepository}/{baseDirectory}{(string.IsNullOrEmpty(directory) ? "" : $"/{directory}")}/{filename}");

		if (isImported)
		{
			var pathList = await Download($"{nexusUrl}/repository/{nexusRepository}/{baseDirectory}/DO_NOT_DELETE_UI.txt?q={DateTime.Now.ToString()}");
			if (pathList != null)
			{
				string text = GetFromByte(pathList);
				path.AppendLine(text);
			}

			isImported = await ImportFilePure("", Encoding.ASCII.GetBytes(path.ToString()), "DO_NOT_DELETE_UI.txt");
			Console.WriteLine($"updated path list -> {isImported}");
			return isImported;
		}

		return false;
	}

	public async Task<List<NexusComponent>> SearchFilesPure(string directory)
	{
		string url = $"{nexusUrl}/service/rest/v1/search";
		var param = new Dictionary<string, string>();
		param.Add("direction", "asc");//The direction to sort records in, defaults to ascending ('asc') for all sort fields, except version, which defaults to descending ('desc')
		param.Add("repository", nexusRepository);//Repository name
		if (!string.IsNullOrWhiteSpace(directory))
			param.Add("group", directory);//Component group
										  //param.Add("", "");
										  //param.Add("", "");
		var newUrl = new Uri(QueryHelpers.AddQueryString(url, param));

		var restRequest = new RestRequest(newUrl, Method.Get);
		restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
		var options = new RestClientOptions(nexusUrl)
		{
			Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword)
		};
		var client = new RestClient(options);

		var data = await client.ExecuteAsync<NexusSearchComponentRoot>(restRequest);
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

	public async Task<List<NexusComponent>> SearchFiles(string directory)
	{
		Console.WriteLine("fetch path list for download");
		var pathList = await Download($"/repository/{nexusRepository}/{baseDirectory}/DO_NOT_DELETE_UI.txt?q={DateTime.Now.ToString()}");
		if (pathList != null)
		{
			//StreamReader reader = new StreamReader(pathList);
			string text = GetFromByte(pathList);
			string[] lines = text.Replace("\r", "").Split('\n');
			foreach (var line in lines)
				_ = await Download($"{line}?q={DateTime.Now.ToString()}");
		}

		return await SearchFilesPure(directory);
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

	public async Task ClearForProxy(string directoryListConfig, bool isClearPathList)
	{
		var search = await SearchFiles($"/{directoryListConfig}*");
		foreach (var item in search)
		{
			Console.WriteLine($"removing {item.Name}");
			var isRemoved = await RemoveFile(item.Id);
			Console.WriteLine($"remove: {isRemoved}");

		}
		Console.WriteLine("cleared");

		if (isClearPathList)
		{
			var isImported = await ImportFilePure("", Encoding.ASCII.GetBytes(""), "DO_NOT_DELETE_UI.txt");
			//var localFiles = new DirectoryInfo(Path.Combine(Directory.GetCurrentDirectory(), "push")).GetFiles("*", SearchOption.TopDirectoryOnly);
			//foreach (var item in localFiles)
			//    File.Delete(item.FullName);

			Console.WriteLine("done cleaning");
		}
	}

	public async Task<Stream> Download(NexusComponentAsset asset)
	{
		string url = $"{asset.DownloadUrl}";
		var restRequest = new RestRequest(url, Method.Get);
		restRequest.Timeout = TimeSpan.FromSeconds(int.MaxValue);
		var options = new RestClientOptions(nexusUrl)
		{
			Authenticator = new HttpBasicAuthenticator(nexusUsername, nexusPassword)
		};
		var client = new RestClient(options);

		//var sss = await client.DownloadDataAsync(restRequest);
		return await client.DownloadStreamAsync(restRequest);
	}

	private async Task<byte[]> Download(string filePath)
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

		//var sss = await client.DownloadDataAsync(restRequest);
		return await client.DownloadDataAsync(restRequest);
	}

	private string GetFromByte(byte[] bytes)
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
