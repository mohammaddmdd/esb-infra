using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Hamyari.GetkanonAndProject.Models
{
    public class ResponseModel
    {
        public Kanon kanon { get; set; }
        public Project project { get; set; }

    }
    public class Kanon
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }

    public class Project
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}
