using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pol_Laminat.Models;

public partial class Partner
{
    public int PaId { get; set; }

    public string PaType { get; set; } = null!;

    public string PaName { get; set; } = null!;

    public string PaDirector { get; set; } = null!;

    public string PaEmail { get; set; } = null!;

    public long PaPhoneNumber { get; set; }

    public string PaLegalAddress { get; set; } = null!;

    public double? PaTin { get; set; }

    public double PaRating { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [NotMapped]
    public double PaDiscount { get => PaDiscountGet(); }
    private protected double PaDiscountGet()
    {
        PolLaminatContext context = new();
        double numb = context.Orders.Where(o => o.OPaId == PaId).Sum(o => o.ONumber);
        if (numb < 10000)
        { return 0; }
        if (numb < 50000)
        { return 5; }
        if (numb < 300000)
        { return 10; }
        return 15;
    }
}
