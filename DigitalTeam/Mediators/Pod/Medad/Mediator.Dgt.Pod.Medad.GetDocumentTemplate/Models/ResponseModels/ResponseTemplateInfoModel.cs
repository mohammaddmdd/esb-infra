using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models.ResponseModels
{
    public class ResponseTemplateInfo
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("parentId")]
        public long? ParentId { get; set; }

        [JsonProperty("repoId")]
        public long? RepoId { get; set; }

        [JsonProperty("categoryId")]
        public long? CategoryId { get; set; }

        [JsonProperty("categoryName")]
        public string CategoryName { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("tags")]
        public List<object> Tags { get; set; }

        [JsonProperty("createdAt")]
        public long? CreatedAt { get; set; }

        [JsonProperty("deletedAt")]
        public long? DeletedAt { get; set; }

        [JsonProperty("updatedAt")]
        public long? UpdatedAt { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }

        [JsonProperty("creatorSSOID")]
        public long? CreatorSSOID { get; set; }

        [JsonProperty("extraDetails")]
        public string ExtraDetails { get; set; }

        [JsonProperty("lastVersionId")]
        public long? LastVersionId { get; set; }

        [JsonProperty("isTemplate")]
        public bool? IsTemplate { get; set; }

        [JsonProperty("chatThreadId")]
        public long? ChatThreadId { get; set; }

        [JsonProperty("isPublish")]
        public bool? IsPublish { get; set; }

        [JsonProperty("publishExpireTime")]
        public string PublishExpireTime { get; set; }

        [JsonProperty("publishLinkPassword")]
        public string PublishLinkPassword { get; set; }

        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }

        [JsonProperty("repoName")]
        public string RepoName { get; set; }

        [JsonProperty("order")]
        public string Order { get; set; }

        [JsonProperty("repoTypeId")]
        public long? RepoTypeId { get; set; }

        [JsonProperty("isHidden")]
        public bool? IsHidden { get; set; }

        [JsonProperty("isCommitted")]
        public bool? IsCommitted { get; set; }

        [JsonProperty("templateName")]
        public string TemplateName { get; set; }
    }
}