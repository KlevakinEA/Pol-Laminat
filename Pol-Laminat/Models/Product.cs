using System;
using System.Collections.Generic;

namespace Pol_Laminat.Models;

public partial class Product
{
    public int PArticleNumber { get; set; }

    public int PPcType { get; set; }

    public string PName { get; set; } = null!;

    public double PMinimalCost { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ProductCoefficient PPcTypeNavigation { get; set; } = null!;
}
