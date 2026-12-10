using IdentityEmail.Entities;

namespace IdentityEmail.Models
{
    public class SidebarViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public int UnreadCount { get; set; }
        public int DraftCount { get; set; }
        public int StarredCount { get; set; }
    }
}