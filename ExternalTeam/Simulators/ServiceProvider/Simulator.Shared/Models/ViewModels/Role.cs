using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Simulator.Shared.Models.ViewModels
{
    public class RoleModels
    {
        public class Base
        {
            public string Id { get; set; }
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string Name { get; set; }           
        }

        public class Index : Base
        {
        }

        public class UpSert : Base
        {
        }
    }
}
