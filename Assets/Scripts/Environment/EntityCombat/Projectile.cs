using System;
using System.Collections;
using Player;
using ScriptableObjects.EntityProjectiles;
using UnityEngine;

namespace Environment.EntityCombat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private BoxCollider2D collider;
        [SerializeField] private Rigidbody2D rigidbody2D;
        
        private ProjectileSO projectileSO;
        private PlayerMainScript playerRef;

        public void Setup(ProjectileSO proj, PlayerMainScript player, Vector2 direction)
        {
            projectileSO = proj;
            playerRef = player;
            
            
            if (projectileSO.image.Length > 1)
            {
                StartCoroutine(SpriteAnimator.AnimateEntity(spriteRenderer, projectileSO.image));
            }
            else
            {
                spriteRenderer.sprite = proj.image[0];
            }
            collider.size = spriteRenderer.sprite.bounds.size;
            rigidbody2D.linearVelocity = proj.speed * direction;

        }
        
        

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                playerRef.GetScript<PlayerHealthBar>().TakeDamage(projectileSO.damage);
            }
            
            Destroy(gameObject);
        }
}
}
