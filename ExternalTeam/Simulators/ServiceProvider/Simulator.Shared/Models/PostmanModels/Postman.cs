using Newtonsoft.Json;
using Simulator.Shared.Models.EncryptionModels;
using Simulator.Shared.Models.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Simulator.Shared.Models.PostmanModels
{
    public class Postman
    {
        public Postman()
        {
            Item = new List<RequestItem>();
        }

        [JsonProperty("info")]
        public Info Info { get; set; }

        [JsonProperty("item")]
        public List<RequestItem> Item { get; set; }
    }

    public class Info
    {
        public Info(string name)
        {
            PostmanId = Guid.NewGuid().ToString();
            Name = name;
            Schema = "https://schema.getpostman.com/json/collection/v2.1.0/collection.json";
        }

        [JsonProperty("_postman_id")]
        public string PostmanId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("schema")]
        public string Schema { get; set; }
    }

    public class HeaderItem
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }

    public class Body
    {
        [JsonProperty("mode")]
        public string Mode { get; set; }

        [JsonProperty("raw")]
        public string Raw { get; set; }
    }

    public class Url
    {
        public Url(PostmanOptions postmanOptions)
        {
            Protocol = postmanOptions.Protocol;
            Port = postmanOptions.Port;
            Host = new List<string>() { postmanOptions.Host };
        }

        public Url(HarimPostmanOptions postmanOptions, string url, string host, string port)
        {
            Protocol = postmanOptions.Protocol;
            Port = port;
            Host = new List<string>() { host };
            Path = url.Split('/').ToList();
        }
        public Url(SahandPostmanOptions postmanOptions, string url, string host, string port)
        {
            Protocol = postmanOptions.Protocol;
            Port = port;
            Host = new List<string>() { host };
            Path = url.Split('/').ToList();
        }

        [JsonProperty("raw")]
        public string Raw { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("host")]
        public List<string> Host { get; set; }

        [JsonProperty("port")]
        public string Port { get; set; }

        [JsonProperty("path")]
        public List<string> Path { get; set; }

        [JsonProperty("query")]
        public List<QueryString> Query { get; set; }
    }

    public class QueryString
    {
        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    public class Request
    {
        [JsonProperty("method")]
        public string Method { get; set; }

        [JsonProperty("header")]
        public List<HeaderItem> Header { get; set; }

        [JsonProperty("body")]
        public Body Body { get; set; }

        [JsonProperty("url")]
        public Url Url { get; set; }
    }

    public class RequestItem
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("request")]
        public Request Request { get; set; }

        [JsonProperty("response")]
        public List<string> Response { get; set; }
    }
}
