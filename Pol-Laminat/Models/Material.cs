using System;
using System.Collections.Generic;

namespace Pol_Laminat.Models;

public partial class Material
{
    public int MId { get; set; }

    public string MType { get; set; } = null!;

    public double MDefectRate { get; set; }
}
