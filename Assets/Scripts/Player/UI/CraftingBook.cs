using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ScriptableObjects;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Player.UI
{
    /// <summary>
    /// Logic behind the Crafting book UIwindow. Handles crafting of items and creation of new item buttons when an item is unlocked.
    /// </summary>
    public class CraftingBook : UIWindow
    {
        [SerializeField] private Crafting crafting;
        [SerializeField] private RectTransform dragLayer;
        [SerializeField] private ItemButton itemButtonPrefab;
        [SerializeField] private Transform[] itemHolders;
        [SerializeField] private Transform[] typeButtons;
        [SerializeField] private int buttonsPerPage;
        [SerializeField] private GameObject nextButton, prevButton;
        [SerializeField] private TextMeshProUGUI[] craftingSlotsText;

        //Currently combined items 
        private ItemSO[] slotItems = new ItemSO[2];
        //Which type of items is currently displayed
        private int displayedItems = 0;
        
        private int[] lastShowAmount = new int[3];
        private List<ItemButton>[] itemButtons = {new List<ItemButton>(), new List<ItemButton>(), new List<ItemButton>() };

        private int page;
        
        public void UpdateUI()
        {
            typeButtons[0].gameObject.SetActive(crafting.GetUnlockedItems().Count > 0);
            typeButtons[1].gameObject.SetActive(crafting.GetUnlockedInformation().Count > 0);
            typeButtons[2].gameObject.SetActive(crafting.GetUnlockedCompanions().Count > 0);
            
            
            slotItems = new ItemSO[2];
            foreach (var cst in craftingSlotsText)
            {
                cst.text = "";
            }
            
            List<ItemSO> UnlockedItems = new List<ItemSO>();
            switch (displayedItems)
            {
                case 0:
                    UnlockedItems = crafting.GetUnlockedItems();
                    break;
                case 1:
                    UnlockedItems = crafting.GetUnlockedInformation();
                    break;
                case 2:
                    UnlockedItems = crafting.GetUnlockedCompanions();
                    List<ItemSO> RemovedItems = crafting.GetRemovedCompanions();
                    foreach (var item in RemovedItems)
                    {
                        RemoveItemButton(2, item);
                    }
                    break;
            }
            
            for (int i = lastShowAmount[displayedItems]; i < UnlockedItems.Count; i++)
            {
                int childIndex = itemButtons[displayedItems].Count();
                for (int j = 0; j < itemButtons[displayedItems].Count(); j++)
                {
                    if (String.Compare(itemButtons[displayedItems][j].GetItem().itemType.ToString(),
                            UnlockedItems[i].itemType.ToString(), StringComparison.Ordinal) > 0)
                    {
                        childIndex = j;
                        break;
                    }
                }
                ItemButton itemButton = Instantiate(itemButtonPrefab, itemHolders[displayedItems]);
                itemButton.SetItem(UnlockedItems[i]);
                itemButton.GetComponent<ItemDragSpawner>().SetDragLayer(dragLayer);
                itemButtons[displayedItems].Insert(childIndex, itemButton);
                itemButton.transform.SetSiblingIndex(childIndex);
            }
            lastShowAmount[displayedItems] = UnlockedItems.Count;
            SelectPage(0);
        }

        public void RemoveItemButton(int type, ItemSO item)
        {
            for (int i = 0; i < itemButtons[type].Count; i++)
            {
                if (itemButtons[type][i].GetItem().itemType == item.itemType)
                {
                    Destroy(itemButtons[type][i].gameObject);
                    itemButtons[type].RemoveAt(i);
                }
            }
        }

        public void SelectItemsToShow(int type)
        {
            displayedItems = type;
            for (int i = 0; i < itemHolders.Length; i++)
            {
                itemHolders[i].gameObject.SetActive(i == displayedItems);
            }
            UpdateUI();
        }

        private void SelectPage(int toShow)
        {
            for (int i = 0; i < itemButtons[displayedItems].Count; i++)
            {
                itemButtons[displayedItems][i].gameObject.SetActive(i >= toShow * buttonsPerPage && i < (toShow+1) * buttonsPerPage);
            }
            
            page = toShow;
            nextButton.SetActive(toShow < ((itemButtons[displayedItems].Count-1) / buttonsPerPage));
            prevButton.SetActive(toShow > 0);
        }

        public void NextPage()
        {
            if (SoundManager.instance != null) SoundManager.instance.PlayPageFlip();
            SelectPage(page + 1);
        }

        public void PreviousPage()
        {
            if (SoundManager.instance != null) SoundManager.instance.PlayPageFlip();
            SelectPage(page - 1);
        }

        public void SetCratingSlot0(ItemSO item)
        {
            SetCraftingSlot(item, 0);
        }

        public void SetCraftingSlot1(ItemSO item)
        {
            SetCraftingSlot(item, 1);
        }

        public void SetCraftingSlot(ItemSO item, int slot)
        {
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayItemTouchSound(item, transform.position);
            }

            slotItems[slot] = item;
            craftingSlotsText[slot].text = item.itemType.ToDisplayString();

            if (slotItems[0] != null && slotItems[1] != null)
            {
                bool oneFirst = slotItems[0].itemType < slotItems[1].itemType;
                string key = (oneFirst ? slotItems[0].itemType.ToString() + slotItems[1].itemType.ToString() : slotItems[1].itemType.ToString() + slotItems[0].itemType.ToString());
                ItemSO unlockedItem = crafting.GetCraftingResult(key);
                if (unlockedItem != null)
                {
                    craftingSlotsText[2].text = unlockedItem.itemType.ToDisplayString();
                    crafting.UnlockNewItem(unlockedItem);
                    StartCoroutine(DelayNewItem(unlockedItem));
                }
            }
        }

        private IEnumerator DelayNewItem(ItemSO craftedItem)
        {
            yield return new WaitForSeconds(0.5f);
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayItemTouchSound(craftedItem, transform.position);
            }
            UpdateUI();
        }
        
    }
}
