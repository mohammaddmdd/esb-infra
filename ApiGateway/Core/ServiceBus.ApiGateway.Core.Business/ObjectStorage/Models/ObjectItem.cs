using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models
{
    public class ObjectItem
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

        public static ObjectItem Set(Entities.File entity)
        {
            if (entity == null) return null;

            return new ObjectItem
            {
                Id = entity.Id,
                Base64File = entity.Base64File,
                Filename = entity.Filename,
                Path = entity.Path,
                VersionIndex = entity.VersionIndex,
                IsLatest = entity.IsLatestVersion,
                VersionFile = entity.VersionFile,
                UpdateAt = entity.UpdatedAt,
                CreateAt = entity.CreatedAt,
                UpdateBy = entity.UpdatedBy,
                CreateBy = entity.CreatedBy
            };
        }
    }
}
