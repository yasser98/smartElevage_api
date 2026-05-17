using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class Conversation
{
    public Guid Id { get; set; }

    public Guid AnimalId { get; set; }

    public Guid FarmerId { get; set; }

    public Guid BuyerId { get; set; }

    public DateTime? LastMessageAt { get; set; }

    public virtual Animal Animal { get; set; } = null!;

    public virtual User Buyer { get; set; } = null!;

    public virtual User Farmer { get; set; } = null!;

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
