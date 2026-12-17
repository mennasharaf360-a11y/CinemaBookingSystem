using System.Reflection;

namespace CinemaBookingSystem.Helpers
{
    public static class ViewHelper
    {
        // Reads the first non-empty string property found by name (used for optional image/address fields)
        public static string? Prop(object? obj, params string[] names)
        {
            if (obj == null) return null;

            foreach (var n in names)
            {
                var p = obj.GetType().GetProperty(n,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (p != null && p.GetValue(obj) is string s && !string.IsNullOrWhiteSpace(s))
                    return s;
            }
            return null;
        }

        public static string Initials(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length == 1
                ? parts[0].Substring(0, 1).ToUpper()
                : (parts[0].Substring(0, 1) + parts[^1].Substring(0, 1)).ToUpper();
        }

        public static string CategoryIcon(string? name)
        {
            var n = (name ?? "").ToLowerInvariant();
            if (n.Contains("action")) return "fa-clapperboard";
            if (n.Contains("comed")) return "fa-face-laugh-beam";
            if (n.Contains("drama")) return "fa-masks-theater";
            if (n.Contains("horror")) return "fa-skull";
            if (n.Contains("adventure")) return "fa-compass";
            if (n.Contains("sci")) return "fa-rocket";
            if (n.Contains("thrill")) return "fa-mask";
            if (n.Contains("romanc")) return "fa-heart";
            return "fa-film";
        }
    }
}