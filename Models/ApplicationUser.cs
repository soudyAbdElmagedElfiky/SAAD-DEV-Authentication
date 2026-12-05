using Microsoft.AspNetCore.Identity;
using System.Runtime.CompilerServices;

namespace Authentication.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string FullName { get; internal set; }
    }
}
