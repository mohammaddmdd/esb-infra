using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IPG.Gateway.Models.Core
{
    public class ParentElement
    {
        public List<UseCase> UseCases { get; set; }
    }
    public class UseCase
    {
        public List<Dictionary<string, string>> reqs { get; set; }
    }
}