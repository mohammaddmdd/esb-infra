using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.InfoObject
{
    public class PublishPattern
    {
        public string FileName { get; set; }
        public string ParentFolder { get; set; }
        public bool CopyEntireFolder { get; set; }
    }
}
