using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ObjectStorage.Models
{
    public class ObjectStorageModel
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public string Filename { get; set; }
        public int VersionIndex { get; set; }
        public string VersionFile { get; set; }
        public bool IsLatest { get; set; }
        public string Base64File { get; set; }
        public DateTime UpdateAt { get; set; }
        public DateTime CreateAt { get; set; }
        public int UpdateBy { get; set; }
        public int CreateBy { get; set; }
    }
}
