using System;
using System.Collections.Generic;

namespace ShoesApp.Models;

public partial class Good
{
    public int GoodsId { get; set; }

    public string Art { get; set; }

    public string GoodsName { get; set; }

    public string Dimmenshion { get; set; }

    public int Price { get; set; }

    public string Supplier { get; set; }

    public string Creator { get; set; }

    public string CategoryGoods { get; set; }

    public int CurDiscount { get; set; }

    public int Quantity { get; set; }

    public string Desc { get; set; }

    public string? Photo { get; set; }
}
