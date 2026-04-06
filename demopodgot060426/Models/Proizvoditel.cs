using System;
using System.Collections.Generic;

namespace demopodgot060426.Models;

public partial class Proizvoditel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
