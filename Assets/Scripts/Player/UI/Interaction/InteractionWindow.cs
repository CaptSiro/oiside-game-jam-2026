
using System;
using System.Collections;
using System.Linq;
using Environment.Interactable;
using Environment;
using Environment.Follower;
using ScriptableObjects;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using GameAudio;

namespace Player.UI.Interaction
{
    /// <summary>
    /// Logic behind window for interacting with entities. Handles item usage and changes to entity inside and outside the window.
    /// </summary>
    public class InteractionWindow : UIWindow
    {
        [SerializeField] private CraftingBook craftingBook;
        [SerializeField] private Crafting crafting;
        [SerializeField] private UIController uIController;
        [SerializeField] private Image displayImage, playerImage, secondarySprite;
        [SerializeField] private TextMeshProUGUI entityNameText, dialogueText, dialogSource, interactionText;
        [SerializeField] private GameObject KilledScreen, restartButton, leaveButton;
        [SerializeField] private Sprite[] killedPlayerSprites;

        private EntitySO currentEntity;
        private EntityInteraction currentEntityReference;
        private Sprite[] entitySprites;
        private bool acceptsItems = true;

        private int EntityAnimationIndex = 0;

        private Coroutine writeCoroutine, entityAnimationCoroutine;
        
        public override void ToggleWindow()
        {
            craftingBook.gameObject.SetActive(true);
            playerImage.gameObject.SetActive(true);
            craftingBook.UpdateUI();
            base.ToggleWindow();
        }

        public void SetToClue()
        {
            playerImage.gameObject.SetActive(false);
            craftingBook.gameObject.SetActive(false);
        }

        public void SetEntity(EntitySO entity, EntityInteraction entityObject)
        {
            interactionText.text = "";
            EntityAnimationIndex = 0;
            currentEntity = entity;
            secondarySprite.gameObject.SetActive(false);
            displayImage.sprite = entity.sprites[0];
            Vector2 displaySize = entity.sprites[0].rect.size * 16;
            if (displaySize.x > displaySize.y)
            {
                if (displaySize.x > 256)
                {
                    displaySize *= 256/displaySize.x;
                }
            }
            else
            {
                if (displaySize.y > 256)
                {
                    displaySize *= 256/displaySize.y;
                }
            }
            displayImage.rectTransform.sizeDelta = displaySize;
            
            entitySprites = entity.sprites;
            acceptsItems = true;
            leaveButton.SetActive(true);
            

            writeCoroutine = StartCoroutine(WriteDialog(entity.initialLine));

            currentEntity.initialLine = "";
            
            entityNameText.text = entity.entityName;
            currentEntityReference = entityObject;
            if (currentEntity.sprites.Length > 1)
            {
                entityAnimationCoroutine = StartCoroutine(AnimateEntity(displayImage, currentEntity.sprites));
            }
        }

        private IEnumerator AnimateEntity(Image toAnimate, Sprite[] frames)
        {
            while (gameObject.activeSelf)
            {
                toAnimate.sprite = frames[EntityAnimationIndex % frames.Length];
                yield return new WaitForSeconds(0.125f);
                EntityAnimationIndex++;
            }
        }


        public void UseItem(ItemSO usedItem)
        {
            if (!acceptsItems) return;

            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayItemTouchSound(usedItem, transform.position);
            }

            foreach (var t in currentEntity.itemActions)
            {
                if (t.itemSO.itemType == usedItem.itemType)
                {
                    foreach (var ac in t.actions)
                    {
                        HandleAction(ac, usedItem);
                    }
                    if (usedItem.categories.Length > 0 && usedItem.categories[0] == ItemSO.Category.Companion)
                    {
                        crafting.transform.GetComponent<PlayerTrail>().GetCompanion(usedItem).MoveTo(currentEntityReference.transform.position);
                    }
                    return;
                }
            }

            foreach (var t1 in currentEntity.categoryActions)
            {
                if (usedItem.categories.Any(t => t1.itemCategory == t))
                {
                    foreach (var ac in t1.actions)
                    {
                        HandleAction(ac, usedItem);
                    }
                    return;
                }
            }


        }

        private void HandleAction(EntitySO.Action actions, ItemSO item)
        {
            switch (actions.actionType)
            {
                case EntitySO.ActionType.Destroy:
                    Destroy(currentEntityReference.gameObject);
                    entityNameText.text = "";
                    uIController.CloseWindow(1);
                    break;
                
                case EntitySO.ActionType.UnlockNewItem:
                    SoundManager.instance.PlaySound(SoundManager.Sound.correct, transform.position);
                    crafting.UnlockNewItem((ItemSO)actions.resource[0]);
                    dialogSource.text = "";
                    dialogueText.text = "Unlocked new Item: " + ((ItemSO)actions.resource[0]).itemType.ToDisplayString();
                    craftingBook.UpdateUI();
                    break;
                
                case EntitySO.ActionType.ChangeSprite:
                    Sprite[] newSprites = new Sprite[actions.resource.Length];
                    for (int i = 0; i < actions.resource.Length; i++)
                    {
                        newSprites[i] = actions.resource[i] as Sprite;
                    }

                    entitySprites = newSprites;
                    currentEntityReference.UpdateSprites(newSprites);
                    displayImage.sprite = entitySprites[0];
                    StopCoroutine(entityAnimationCoroutine);
                    entityAnimationCoroutine = StartCoroutine(AnimateEntity(displayImage, entitySprites));
                    break;
                
                case EntitySO.ActionType.ChangeName:
                    entityNameText.text = actions.text;
                    currentEntityReference.UpdateName(actions.text);
                    break;
                
                case EntitySO.ActionType.TurnOffCollider:
                    currentEntityReference.TurnOffCollider();
                    break;
                
                case EntitySO.ActionType.StartCombat:
                    acceptsItems = false;
                    StartCoroutine(StartCombatCoroutine(actions.text));
                    break;
                
                case EntitySO.ActionType.SayLine:
                    if (writeCoroutine != null)
                    {
                        StopCoroutine(writeCoroutine);
                    }
                    writeCoroutine = StartCoroutine(WriteDialog(actions.text));
                    break;

                case EntitySO.ActionType.CustomEvent:
                    EntityCustomEventHandler.Instance.TriggerCustomEvent((CustomEventType)actions.resource[0]);
                    break;

                case EntitySO.ActionType.ExtinguishFire:
                    FireAudio fireAudio = currentEntityReference.GetComponent<FireAudio>();
                    if (fireAudio != null)
                    {
                        fireAudio.Extinguish();
                    }
                    break;
                
                case EntitySO.ActionType.StartFollowing:
                    PlayerFollower follower = currentEntityReference.GetComponent<PlayerFollower>();
                    if (follower != null)
                    {
                        follower.StartFollowing();
                        craftingBook.UpdateUI();
                    }
                    break;
                
                case EntitySO.ActionType.AddSecondSprite:
                    secondarySprite.gameObject.SetActive(true);
                    secondarySprite.sprite = actions.resource[0] as Sprite;
                    if (actions.parameter > 0)
                    {
                        secondarySprite.transform.SetSiblingIndex(displayImage.rectTransform.GetSiblingIndex() + 1);
                    }
                    else
                    {
                        secondarySprite.transform.SetSiblingIndex(displayImage.rectTransform.GetSiblingIndex() - 1);
                    }
                    break;
                
                case EntitySO.ActionType.StopFollowing:
                    if (item.categories[0] == ItemSO.Category.Companion)
                    {
                        follower = crafting.transform.GetComponent<PlayerTrail>().GetCompanion(item);
                        if (follower != null)
                        {
                            follower.StopFollowing();
                            craftingBook.UpdateUI();
                        }
                    }
                    break;
            }
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Writes the dialog based on the action text property. The format is: *name of object speaking*/*the spoken line* -- repeated as many times as needed
        /// </summary>
        private IEnumerator WriteDialog(string text)
        {
            string[] parts = text.Split('/');
            if (parts.Length > 1)
            {

                for (int i = 0; i < parts.Length; i += 2)
                {
                    switch (parts[i])
                    {
                        case "$":
                            dialogSource.text = currentEntity.entityName;
                            break;
                        
                        case "#":
                            interactionText.text = parts[i + 1].Replace('|', '\n');
                            continue;
                        
                        default:
                            dialogSource.text = parts[i];
                            break;
                    }

                    string line = "";
                    for (int j = 0; j < parts[i + 1].Length; j++)
                    {
                        if (j % 2 == 0)
                        {
                            SoundManager.instance.PlaySound(SoundManager.Sound.speech, transform.position);
                        }
                        line += parts[i + 1][j];
                        dialogueText.text = line;
                        yield return new WaitForSeconds(0.07f);
                    }

                    yield return new WaitForSeconds(3f);
                }
            }
            dialogSource.text = "";
            dialogueText.text = "";
        }

        
        /// <summary>
        /// Acts ad a death animation to show for example sprite change before announcing player they died.
        /// </summary>
        private IEnumerator KillPlayerCoroutine(string text)
        {
            if (MusicController.Instance != null)
            {
                MusicController.Instance.FadeOutMusic(3f);
            }

            StartCoroutine(AnimateEntity(playerImage, killedPlayerSprites));
            yield return new WaitForSeconds(3f);
            restartButton.gameObject.SetActive(true);
            leaveButton.gameObject.SetActive(false);
            KilledScreen.SetActive(true);
            dialogueText.text = text;
            craftingBook.gameObject.SetActive(false);
        }

        private IEnumerator StartCombatCoroutine(string text)
        {
            if (writeCoroutine != null)
            {
                StopCoroutine(writeCoroutine);
            }

            leaveButton.SetActive(false);
            yield return WriteDialog(text);
            yield return new WaitForSeconds(1f);
            uIController.CloseWindow(1);
            currentEntityReference.StartCombat(uIController.GetPlayerRef());
            currentEntityReference.ColliderToTrigger();
            EntityCustomEventHandler.Instance.TriggerCustomEvent(currentEntity.startCombatEvent);
        }
    }
}
