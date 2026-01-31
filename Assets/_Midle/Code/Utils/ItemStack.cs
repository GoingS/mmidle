using System;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemData item;
    public int quantity;

    public ItemStack(ItemData item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    public ItemStack Clone() => new ItemStack(item, quantity);

    public override string ToString() => $"{item?.ItemName ?? "null"} x{quantity}";

    public static implicit operator ItemStack((ItemData item, int qty) tuple)
        => new ItemStack(tuple.item, tuple.qty);
}
