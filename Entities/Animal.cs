using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class Animal
{
    public Guid Id { get; set; }

    public Guid FarmerId { get; set; }

    public string? Name { get; set; }

    public string Species { get; set; } = null!;

    public string? Breed { get; set; }

    public int? AgeMonths { get; set; }

    public decimal? WeightKg { get; set; }

    public string? Gender { get; set; }

    public string City { get; set; } = null!;

    public decimal Price { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AnimalMedium> AnimalMedia { get; set; } = new List<AnimalMedium>();

    public virtual ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();

    public virtual User Farmer { get; set; } = null!;

    public virtual ICollection<HealthRecord> HealthRecords { get; set; } = new List<HealthRecord>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual QrCode? QrCode { get; set; }
}
