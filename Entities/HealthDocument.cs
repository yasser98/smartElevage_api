using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class HealthDocument
{
    public Guid Id { get; set; }

    public Guid HealthRecordId { get; set; }

    public string DocumentUrl { get; set; } = null!;

    public string DocumentType { get; set; } = null!;

    public virtual HealthRecord HealthRecord { get; set; } = null!;
}
