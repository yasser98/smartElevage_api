using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class QrCode
{
    public Guid Id { get; set; }

    public Guid AnimalId { get; set; }

    public string Code { get; set; } = null!;

    public string PublicUrl { get; set; } = null!;

    public DateTime GeneratedAt { get; set; }

    public virtual Animal Animal { get; set; } = null!;
}
