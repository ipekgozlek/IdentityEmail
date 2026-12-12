namespace IdentityEmail.Models
{
    public class DashboardViewModel
    {
        public int InboxCount { get; set; }
        public int SentCount { get; set; }
        public int UnreadCount { get; set; }
        public int StarredCount { get; set; }
        public int DraftCount { get; set; }
        public int TrashCount { get; set; }
        public List<string> ChartLabels { get; set; } = new();
        public List<int> ChartReceived { get; set; } = new();
        public List<int> ChartSent { get; set; } = new();
    }
}
