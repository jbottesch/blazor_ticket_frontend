using System.ComponentModel.DataAnnotations;

namespace TicketFrontend.DTOs;

public enum TicketStatus
{
    Open,
    InProgress,
    Done
}

public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}

public class TicketCreateDto
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = "";

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = "";

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

}

public class TicketUpdateDto
{
    [MaxLength(100)]
    public string? Title { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
}

public class TicketReadDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TicketStatus Status { get; set; }
    public TicketPriority Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<TicketMessageReadDto> Messages { get; set; } = new();
}