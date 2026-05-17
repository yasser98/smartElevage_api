using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class HealthRecord
{
    public Guid Id { get; set; }

    public Guid AnimalId { get; set; }

    public Guid? VetId { get; set; }

    public string RecordType { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Notes { get; set; }

    public DateOnly RecordDate { get; set; }

    public DateOnly? NextDueDate { get; set; }

    public virtual Animal Animal { get; set; } = null!;

    public virtual ICollection<HealthDocument> HealthDocuments { get; set; } = new List<HealthDocument>();

    public virtual User? Vet { get; set; }
}
