using TicketFrontend.DTOs;

namespace TicketFrontend.Utils;

public static class TicketBadgeHelper
{
    public static string GetStatusClass(TicketStatus status) => status switch
    {
        TicketStatus.Open => "badge-open",
        TicketStatus.InProgress => "badge-progress",
        TicketStatus.Done => "badge-closed",
        _ => "badge-open"
    };

    public static string GetPriorityClass(TicketPriority priority) => priority switch
    {
        TicketPriority.Critical => "badge-critical",
        TicketPriority.High => "badge-critical",
        TicketPriority.Medium => "badge-medium",
        TicketPriority.Low => "badge-low",
        _ => "badge-low"
    };
}