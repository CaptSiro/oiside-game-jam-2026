using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using ScriptableObjects.EntityProjectiles;
using UnityEngine;

namespace Environment.EntityCombat
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private PolygonCollider2D collider;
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
            
            collider.pathCount = spriteRenderer.sprite.GetPhysicsShapeCount();

            for (int i = 0; i < collider.pathCount; i++)
            {
                List<Vector2> points = new List<Vector2>();

                spriteRenderer.sprite.GetPhysicsShape(i, points);

                collider.SetPath(i, points);
            }

            rigidbody2D.linearVelocity = proj.speed * direction;

        }
        
        

        public void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                playerRef.GetScript<PlayerHealthBar>().TakeDamage(projectileSO.damage);
            }

            if (collision.gameObject.layer == LayerMask.NameToLayer("RepelSurface"))
            {
                gameObject.layer = LayerMask.NameToLayer("RepelSurface");
                rigidbody2D.linearVelocity = collision.relativeVelocity;
                
                float angle = Mathf.Atan2(
                    rigidbody2D.linearVelocity.y,
                    rigidbody2D.linearVelocity.x
                ) * Mathf.Rad2Deg;

                transform.rotation = Quaternion.Euler(0, 0, angle);
                
                return;
            }
            
            Destroy(gameObject);
        }

        public void OnTriggerEnter2D(Collider2D other)
        {
            EntityCombatScript entityCombatScript = other.transform.GetComponent<EntityCombatScript>();
            if (entityCombatScript != null)
            {
                Debug.Log("damage entity " + gameObject.layer + " " + other.gameObject.layer);
                entityCombatScript.TakeDamage(projectileSO.damage);
                Destroy(gameObject);
            }
            
            
        }
    }
}
