using System;
using System.Collections.Generic;

namespace ShoesApp.Models;

public partial class Order
{
    public int OrserId { get; set; }

    public string Art { get; set; } = null!;

    public DateTime DateZakaza { get; set; }

    public DateTime DataDostavki { get; set; }

    public int AdressId { get; set; }

    public int UserId { get; set; }

    public int Code { get; set; }

    public string Statuse { get; set; } = null!;

    public virtual Adress Adress { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
