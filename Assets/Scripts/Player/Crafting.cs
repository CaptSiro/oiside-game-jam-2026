using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Player.UI;
using ScriptableObjects;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Crafting logic attached to player. Loaded all items on startup and handles crafting results.
    /// </summary>
    public class Crafting : PlayerBaseClass
    {
        private Dictionary<string, ItemSO> craftingResultLookUp;

        [SerializeField] private List<ItemSO> UnlockedItems;
        [SerializeField] private List<ItemSO> UnlockedInformation;
        [SerializeField] private List<ItemSO> UnlockedCompanions;
        [SerializeField] private List<ItemSO> RemovedCompanions;

        public List<ItemSO> GetUnlockedItems()
        {
            return UnlockedItems;
        }

        public List<ItemSO> GetUnlockedInformation()
        {
            return UnlockedInformation;
        }

        public List<ItemSO> GetUnlockedCompanions()
        {
            return UnlockedCompanions;
        }

        public List<ItemSO> GetRemovedCompanions()
        {
            List<ItemSO> returnList = RemovedCompanions;
            RemovedCompanions = new List<ItemSO>();
            return returnList;
        }

        public ItemSO GetCraftingResult(string key)
        {
            return craftingResultLookUp.GetValueOrDefault(key);
        }
        
        private void Awake()
        {
            craftingResultLookUp = new Dictionary<string, ItemSO>();
            
            Object[] items = UnityEngine.Resources.LoadAll("Items", typeof(ItemSO));

            for (int i = 0; i < items.Length; i++)
            {
                ItemSO current = (ItemSO)items[i];
                if(!current.canBeCrafted) continue;
                bool oneFirst = (int)current.sourceObject1 < (int)current.sourceObject2;
                string key = (oneFirst ? current.sourceObject1.ToString() + current.sourceObject2.ToString() : current.sourceObject2.ToString() + current.sourceObject1.ToString());
                craftingResultLookUp.Add(key, current);
            }
        }

        public void UnlockNewItem(ItemSO item)
        {
            if (UnlockedItems.Any(t => item == t))
            {
                return;
            }

            if (item.categories.Length > 0)
            {
                switch (item.categories[0])
                {
                    case ItemSO.Category.Companion:
                        UnlockedCompanions.Add(item);
                        break;
                
                    case ItemSO.Category.Information:
                        UnlockedInformation.Add(item);
                        break;
                
                    default:
                        UnlockedItems.Add(item);
                        break;
                }
            }
            else
            {
                UnlockedItems.Add(item);    
            }

        }

        public void RemoveCompanion(ItemSO item)
        {
            UnlockedCompanions.Remove(item);
            RemovedCompanions.Add(item);
        }
    }
}
