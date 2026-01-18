using Microsoft.AspNetCore.Identity;

namespace EventuresApp.Domain
{
    public class EventuresRole:IdentityRole
    {
        public DateTime ONCreate { get; set; }= DateTime.UtcNow;
    }
}
