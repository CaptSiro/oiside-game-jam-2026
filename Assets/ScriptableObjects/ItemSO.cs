using System;
using UnityEngine;

namespace ScriptableObjects
{
    
    
    public enum ItemType
    {
        Water,
        Fire,
        Earth,
        Glass,
        Glasses,
        Stone,
        Metal,
        Pipe,
        Wire,
        Steam,
        Plant,
        Rubber,
        Cable,
        Microscope,
        HatchCode,
        Office_Passcode,
        Electricity,
        Fuse,
        Fireman,
        Mirek,
        Steamed_greens,
    }

    public static class ItemTypeExtensions
    {
        public static string ToDisplayString(this ItemType type)
        {
            return type.ToString().Replace("_", " ");
        }
    }
    
    [CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
    public class ItemSO : ScriptableObject
    {
        
        public enum Category
        {
            Flammable,
            Extinguisher,
            Solid,
            Weapon,
            Information,
            Companion,
        }
        
        [Header("Properties")]
        public ItemType itemType;

        public bool canBeCrafted;
        public Category[] categories;
        
        [Space(10)]
        [Header("Sources")]
        public ItemType sourceObject1;
        public ItemType sourceObject2;

        [Space(10)]
        [Header("Audio")]
        public AudioClip touchSound;
        [Range(0f, 1f)] public float touchVolume = 1f;
    }
}
