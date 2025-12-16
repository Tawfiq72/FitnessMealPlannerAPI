using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PresentationLayer.Models
{
    public class Login
    {
        public string Email { get; set; }   // or Username, depending on your User model
        public string Password { get; set; }
    }
}