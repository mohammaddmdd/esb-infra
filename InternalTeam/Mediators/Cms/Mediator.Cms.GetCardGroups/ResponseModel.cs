using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.GetCardGroups
{
    public class ResponseModel
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public string ParentName { get; set; }

        public string ProductTypeDesc { get; set; }

        public bool IsActive { get; set; }
    }
}
