using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class File : Entity
    {
        //[Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Path { get; set; }
        public string Filename { get; set; }
        public int VersionIndex { get; set; }
        public string VersionFile { get; set; }
        public bool IsLatestVersion { get; set; }
        public string Base64File { get; set; }
    }
}
