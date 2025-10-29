using System;
using System.Collections.Generic;

namespace ShoesApp.Models;

public partial class Adress
{
    public int AdressId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
