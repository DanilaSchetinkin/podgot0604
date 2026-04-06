using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace demopodgot060426.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Edenica { get; set; } = null!;

    public int Cost { get; set; }

    public int CategoryId { get; set; }

    public int PostavshikId { get; set; }

    public int ProizvoditelId { get; set; }

    public string Description { get; set; } = null!;

    public string Image { get; set; } = null!;

    public Bitmap? ImagePath {
        get
        {
            return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/" + Image);
        }
            }

    public int Discount { get; set; }

    public int Count { get; set; }

    public string Articul { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Postavshik Postavshik { get; set; } = null!;

    public virtual Proizvoditel Proizvoditel { get; set; } = null!;
}
