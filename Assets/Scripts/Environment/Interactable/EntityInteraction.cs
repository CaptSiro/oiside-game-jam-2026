using System;
using System.Collections;
using System.Collections.Generic;
using Environment.EntityCombat;
using Player;
using ScriptableObjects;
using Unity.VisualScripting;
using UnityEngine;

namespace Environment.Interactable
{
    /// <summary>
    /// Logic for entity object in the scene.
    /// </summary>
    public class EntityInteraction : Interactable
    {
        [SerializeField] private EntitySO entity;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Collider2D collider, combatCollider;
        
        public EntitySO Entity => entity;
        private int EntityAnimationIndex = 0;

        private void Awake()
        {
            entity = Instantiate(entity);
            if (interactableType != InteractableTypeEnum.Clue)
            {
                spriteRenderer.sprite = entity.sprites[0];
                if (entity.sprites.Length > 1)
                {
                    StartCoroutine(AnimateEntity());
                }
            }

        }

        private IEnumerator AnimateEntity()
        {
            while (gameObject.activeSelf)
            {
                spriteRenderer.sprite = entity.sprites[EntityAnimationIndex % entity.sprites.Length];
                yield return new WaitForSeconds(0.125f);
                EntityAnimationIndex++;
            }
        }

        public void UpdateSprites(Sprite[] sprites)
        {
            entity.sprites = sprites;
            spriteRenderer.sprite = entity.sprites[0];
        }

        public void UpdateName(string newName)
        {
            entity.entityName = newName;
        }

        public void TurnOffCollider()
        {
            collider.enabled = false;
        }

        public void MakeColliderMatchSprite()
        {
            ((BoxCollider2D)collider).size = new Vector2(spriteRenderer.bounds.size.x, spriteRenderer.bounds.size.y);
        }

        public void ColliderToTrigger()
        {
            collider.isTrigger = true;
        }

        public void StartCombat(PlayerMainScript playerRef)
        {
            EntityCombatScript ECS = transform.AddComponent<EntityCombatScript>();
            ECS.StartCombat(entity, playerRef, this);
            combatCollider.enabled = true;
        }
    }
}
