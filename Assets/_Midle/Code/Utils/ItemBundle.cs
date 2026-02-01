using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

[Serializable]
public class ItemBundle : IEnumerable<ItemStack>
{
    [SerializeField] private List<ItemStack> stacks = new List<ItemStack>();

    public int Count
    {
        get { return stacks.Count; }
    }

    public bool IsEmpty
    {
        get { return stacks.Count == 0; }
    }

    public ItemStack this[int index]
    {
        get { return stacks[index]; }
    }

    public ItemBundle() { }

    public ItemBundle(ItemBundle other)
    {
        foreach (var stack in other.stacks)
        {
            stacks.Add(stack.Clone());
        }
    }

    // === ADD ===

    public void Add(ItemData item, int quantity = 1)
    {
        if (item == null || quantity <= 0)
        {
            return;
        }

        var existing = Find(item);
        if (existing != null)
        {
            existing.quantity += quantity;
        }
        else
        {
            stacks.Add(new ItemStack(item, quantity));
        }
    }

    public void Add(ItemStack stack)
    {
        if (stack?.item == null || stack.quantity <= 0)
        {
            return;
        }

        Add(stack.item, stack.quantity);
    }

    public void Add(ItemStack[] stackArray)
    {
        if (stackArray.Length == 0) return;
        for (int i = 0; i < stackArray.Length; i++)
        {
            Add(stackArray[i]);
        }
    }

    public void Add(ItemBundle other)
    {
        if (other == null)
        {
            return;
        }

        foreach (var stack in other.stacks)
        {
            Add(stack);
        }
    }

    // === REMOVE ===

    public bool Remove(ItemData item, int quantity = 1)
    {
        var existing = Find(item);
        if (existing == null || existing.quantity < quantity)
        {
            return false;
        }

        existing.quantity -= quantity;
        if (existing.quantity <= 0)
        {
            stacks.Remove(existing);
        }

        return true;
    }

    public bool Remove(ItemStack stack)
    {
        if (stack?.item == null)
        {
            return false;
        }

        return Remove(stack.item, stack.quantity);
    }

    public bool Remove(ItemBundle other)
    {
        if (!Contains(other))
        {
            return false;
        }

        foreach (var stack in other.stacks)
        {
            Remove(stack);
        }

        return true;
    }

    // === QUERY ===

    public ItemStack Find(ItemData item)
    {
        return stacks.Find(s => s.item == item);
    }

    public int GetQuantity(ItemData item)
    {
        var stack = Find(item);
        if (stack != null)
        {
            return stack.quantity;
        }

        return 0;
    }

    public bool Contains(ItemData item, int quantity = 1)
    {
        return GetQuantity(item) >= quantity;
    }

    public bool Contains(ItemStack stack)
    {
        return stack != null && Contains(stack.item, stack.quantity);
    }

    public bool Contains(ItemBundle other)
    {
        if (other == null || other.IsEmpty)
        {
            return true;
        }

        return other.stacks.All(s => Contains(s));
    }

    public void Clear()
    {
        stacks.Clear();
    }

    // === OPERATORS ===

    public static ItemBundle operator +(ItemBundle a, ItemBundle b)
    {
        var result = new ItemBundle(a);
        result.Add(b);
        return result;
    }

    public static ItemBundle operator +(ItemBundle bundle, ItemStack stack)
    {
        var result = new ItemBundle(bundle);
        result.Add(stack);
        return result;
    }
    public static ItemBundle operator +(ItemBundle bundle, ItemStack[] stack)
    {
        var result = new ItemBundle(bundle);
        result.Add(stack);
        return result;
    }

    public static ItemBundle operator +(ItemBundle bundle, ItemData item)
    {
        var result = new ItemBundle(bundle);
        result.Add(item);
        return result;
    }

    public static ItemBundle operator -(ItemBundle a, ItemBundle b)
    {
        var result = new ItemBundle(a);
        result.Remove(b);
        return result;
    }

    public static ItemBundle operator -(ItemBundle bundle, ItemStack stack)
    {
        var result = new ItemBundle(bundle);
        result.Remove(stack);
        return result;
    }

    public static ItemBundle operator *(ItemBundle bundle, int multiplier)
    {
        var result = new ItemBundle();
        foreach (var stack in bundle.stacks)
        {
            result.stacks.Add(new ItemStack(stack.item, stack.quantity * multiplier));
        }

        return result;
    }

    public static ItemBundle operator *(int multiplier, ItemBundle bundle)
    {
        return bundle * multiplier;
    }

    /// <summary>
    /// Returns how many times 'divisor' can be removed from 'dividend'
    /// </summary>
    public static int operator /(ItemBundle dividend, ItemBundle divisor)
    {
        if (divisor == null || divisor.IsEmpty)
        {
            return int.MaxValue;
        }

        int minTimes = int.MaxValue;
        foreach (var required in divisor.stacks)
        {
            int have = dividend.GetQuantity(required.item);
            int times = have / required.quantity;
            minTimes = Mathf.Min(minTimes, times);
        }

        if (minTimes == int.MaxValue)
        {
            return 0;
        }

        return minTimes;
    }

    // === ENUMERATION ===

    public IEnumerator<ItemStack> GetEnumerator()
    {
        return stacks.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public override string ToString()
    {
        if (stacks.Count == 0)
        {
            return "(empty)";
        }

        var sb = new StringBuilder();
        foreach (var stack in stacks)
        {
            sb.AppendLine(stack.ToString());
        }

        return sb.ToString();
    }
}
