using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FtpWatcher
{
    public class Options
    {
        public string SrcAddress { get; set; }
        public string FtpAddress { get; set; }
        public string FtpUserName { get; set; }
        public string FtpPassword { get; set; }
        public string UploadDirectory { get; set; }
        public string DownloadDirectory { get; set; }
        public string Mode { get; set; }
        public string GitCommand { get; set; }
        
        public List<AutomationTest> AutomationTests { get; set; }
    }

    public class AutomationTest
    {
        public string AutomationTestSrcAddress { get; set; }
        public string AutomationTestUploadDirectory { get; set; }
        public string AutomationTestDownloadDirectory { get; set; }
        public string AutomationTestGitCommand { get; set; }
        public string BranchName { get; set; }

    }
}