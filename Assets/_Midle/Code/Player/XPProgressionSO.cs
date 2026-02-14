using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "XP", menuName = "XP")]
public class XPProgressionSO : ScriptableObject
{
    public List<int> xpRequired = new List<int>();
}
