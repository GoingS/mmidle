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
        foreach (ItemStack stack in other.stacks)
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

        if (item.IsStackable)
        {
            ItemStack existing = Find(item);
            if (existing != null)
            {
                existing.quantity += quantity;
                return;
            }
        }

        stacks.Add(new ItemStack(item, quantity));
    }

    public void Add(ItemStack stack)
    {
        if (stack?.item == null || stack.quantity <= 0)
        {
            return;
        }

        if (stack.IsWeapon)
        {
            // Check if we can stack this weapon with an existing one
            ItemStack existingWeaponStack = FindWeaponByDataAndLevel(
                stack.weaponInstance.Data, 
                stack.weaponInstance.RefineLevel
            );

            if (existingWeaponStack != null)
            {
                existingWeaponStack.quantity += stack.quantity;
            }
            else
            {
                stacks.Add(stack.Clone());
            }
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

        foreach (ItemStack stack in other.stacks)
        {
            Add(stack);
        }
    }

    // === REMOVE ===

    public bool Remove(ItemData item, int quantity = 1)
    {
        ItemStack existing = Find(item);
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

        foreach (ItemStack stack in other.stacks)
        {
            Remove(stack);
        }

        return true;
    }

    public bool RemoveByWeapon(WeaponInstance weapon)
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            if (stacks[i].weaponInstance == weapon)
            {
                stacks.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // === QUERY ===

    public ItemStack Find(ItemData item)
    {
        return stacks.Find(s => s.item == item);
    }

    public ItemStack FindByWeapon(WeaponInstance weapon)
    {
        return stacks.Find(s => s.weaponInstance == weapon);
    }

    public ItemStack FindWeaponByDataAndLevel(WeaponData data, int refineLevel)
    {
        return stacks.Find(s => s.IsWeapon && 
                                s.weaponInstance.Data == data && 
                                s.weaponInstance.RefineLevel == refineLevel);
    }

    public bool ContainsWeapon(WeaponInstance weapon)
    {
        return FindByWeapon(weapon) != null;
    }

    public int GetQuantity(ItemData item)
    {
        ItemStack stack = Find(item);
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
        ItemBundle result = new ItemBundle(a);
        result.Add(b);
        return result;
    }

    public static ItemBundle operator +(ItemBundle bundle, ItemStack stack)
    {
        ItemBundle result = new ItemBundle(bundle);
        result.Add(stack);
        return result;
    }
    public static ItemBundle operator +(ItemBundle bundle, ItemStack[] stack)
    {
        ItemBundle result = new ItemBundle(bundle);
        result.Add(stack);
        return result;
    }

    public static ItemBundle operator +(ItemBundle bundle, ItemData item)
    {
        ItemBundle result = new ItemBundle(bundle);
        result.Add(item);
        return result;
    }

    public static ItemBundle operator -(ItemBundle a, ItemBundle b)
    {
        ItemBundle result = new ItemBundle(a);
        result.Remove(b);
        return result;
    }

    public static ItemBundle operator -(ItemBundle bundle, ItemStack stack)
    {
        ItemBundle result = new ItemBundle(bundle);
        result.Remove(stack);
        return result;
    }

    public static ItemBundle operator *(ItemBundle bundle, int multiplier)
    {
        ItemBundle result = new ItemBundle();
        foreach (ItemStack stack in bundle.stacks)
        {
            if (stack.IsWeapon)
            {
                result.stacks.Add(stack.Clone());
            }
            else
            {
                result.stacks.Add(new ItemStack(stack.item, stack.quantity * multiplier));
            }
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
        foreach (ItemStack required in divisor.stacks)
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

        StringBuilder sb = new StringBuilder();
        foreach (ItemStack stack in stacks)
        {
            sb.AppendLine(stack.ToString());
        }

        return sb.ToString();
    }
}
