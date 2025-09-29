using System;
using System.Collections.Generic;

namespace Pol_Laminat.Models;

public partial class Order
{
    public int OPArticle { get; set; }

    public int OPaId { get; set; }

    public DateTime ODate { get; set; }

    public int ONumber { get; set; }

    public virtual Product OPArticleNavigation { get; set; } = null!;

    public virtual Partner OPa { get; set; } = null!;
}
