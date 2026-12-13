namespace JobPortal.Helpers
{
    /// <summary>Small helpers used by the Razor views for nicer UI.</summary>
    public static class UiHelper
    {
        private static readonly string[] Gradients =
        {
            "linear-gradient(135deg,#6366f1,#8b5cf6)",
            "linear-gradient(135deg,#ec4899,#f43f5e)",
            "linear-gradient(135deg,#14b8a6,#06b6d4)",
            "linear-gradient(135deg,#f59e0b,#f97316)",
            "linear-gradient(135deg,#22c55e,#10b981)",
            "linear-gradient(135deg,#3b82f6,#0ea5e9)"
        };

        /// <summary>Same company always gets the same logo colour.</summary>
        public static string LogoGradient(string name)
        {
            int sum = name.Sum(c => c);
            return Gradients[sum % Gradients.Length];
        }

        public static string Initials(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "?",
                1 => parts[0][..1].ToUpper(),
                _ => (parts[0][..1] + parts[1][..1]).ToUpper()
            };
        }

        public static string TimeAgo(DateTime date)
        {
            var span = DateTime.Now - date;
            if (span.TotalMinutes < 60) return "Just now";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            if (span.TotalDays < 2) return "Yesterday";
            if (span.TotalDays < 30) return $"{(int)span.TotalDays} days ago";
            return date.ToString("dd MMM yyyy");
        }

        public static string CategoryIcon(string category) => category switch
        {
            "IT & Software" => "bi-code-slash",
            "Design" => "bi-palette",
            "Marketing" => "bi-megaphone",
            "Finance" => "bi-cash-coin",
            "Sales" => "bi-graph-up-arrow",
            "HR" => "bi-people",
            "Data Science" => "bi-bar-chart-line",
            _ => "bi-briefcase"
        };

        public static string StatusBadge(string status) => status switch
        {
            "Shortlisted" => "badge-soft-success",
            "Rejected" => "badge-soft-danger",
            _ => "badge-soft-warning"
        };
    }
}
