using System;
using System.Collections.Generic;

namespace smartElevage_api.Entities;

public partial class AnimalMedium
{
    public Guid Id { get; set; }

    public Guid AnimalId { get; set; }

    public string Url { get; set; } = null!;

    public string MediaType { get; set; } = null!;

    public int DisplayOrder { get; set; }

    public virtual Animal Animal { get; set; } = null!;
}
