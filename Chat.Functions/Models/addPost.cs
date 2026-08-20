using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Functions.Models
{
    public class addPost
    {
        public string? displayName { get; set; }
        public string? country { get; set; }
        public string? conflictZone { get; set; }
        public string? message { get; set; }
        public bool consent { get; set; }

    }
}
