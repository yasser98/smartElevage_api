using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class Delivery
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public DateOnly ScheduledDate { get; set; }

    public string? TimeSlot { get; set; }

    public string Address { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? DeliveredAt { get; set; }

    public virtual Order Order { get; set; } = null!;
}
