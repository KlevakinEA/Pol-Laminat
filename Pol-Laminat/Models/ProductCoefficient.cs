using System;
using System.Collections.Generic;

namespace Pol_Laminat.Models;

public partial class ProductCoefficient
{
    public int PcId { get; set; }

    public string PcType { get; set; } = null!;

    public double PcCoefficient { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
