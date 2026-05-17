using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class Order
{
    public Guid Id { get; set; }

    public Guid AnimalId { get; set; }

    public Guid BuyerId { get; set; }

    public Guid FarmerId { get; set; }

    public string Status { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public string PaymentStatus { get; set; } = null!;

    public DateTime OrderedAt { get; set; }

    public virtual Animal Animal { get; set; } = null!;

    public virtual User Buyer { get; set; } = null!;

    public virtual Delivery? Delivery { get; set; }

    public virtual User Farmer { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
