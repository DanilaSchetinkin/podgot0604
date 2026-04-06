using System;
using System.Collections.Generic;

namespace demopodgot060426.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime DeliveryDate { get; set; }

    public int PointId { get; set; }

    public int UserId { get; set; }

    public int Code { get; set; }

    public bool Status { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Point Point { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
