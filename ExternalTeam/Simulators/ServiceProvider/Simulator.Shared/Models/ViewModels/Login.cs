using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Simulator.Shared.Models.ViewModels
{
    public class Login
    {
        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
        public string Password { get; set; }

       // public bool RememberMe { get; set; }
       // public string RedirectUrl { get; set; }
    }
}