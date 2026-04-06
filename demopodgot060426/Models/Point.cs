using System;
using System.Collections.Generic;

namespace demopodgot060426.Models;

public partial class Point
{
    public int Id { get; set; }

    public string Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
