using System;
using System.Collections.Generic;

namespace Semana4_mvc.Models;

public partial class ProductCategory
{
    public int ProductId { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Product { get; set; } = null!;

    public virtual Product ProductNavigation { get; set; } = null!;
}
