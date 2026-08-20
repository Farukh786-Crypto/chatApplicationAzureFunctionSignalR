using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Functions.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string? DisplayName { get; set; }
        public string? Country { get; set; }
        public string? ConflictZone { get; set; }
        public string? Message { get; set; }
        public bool Consent { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
