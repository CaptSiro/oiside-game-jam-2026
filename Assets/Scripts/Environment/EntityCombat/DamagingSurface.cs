using System;
using System.Collections;
using System.Collections.Generic;
using Player;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace Environment.EntityCombat
{
    public class DamagingSurface : MonoBehaviour
    {
        [SerializeField] private float damage;
        [SerializeField] private bool damageScalesWithSpeed;
        
        private PlayerHealthBar playerHealthBar;

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {   
                if (playerHealthBar == null)
                {
                    PlayerMainScript playerRef = other.gameObject.GetComponent<PlayerMainScript>();
                    playerHealthBar = playerRef.GetScript<PlayerHealthBar>();
                }
                playerHealthBar.TakeDamage(damageScalesWithSpeed? damage * other.relativeVelocity.magnitude : damage);
                return;
            }

            EntityCombatScript entityCombatScript = other.transform.GetComponent<EntityCombatScript>();
            if (entityCombatScript != null)
            {
                entityCombatScript.TakeDamage(damageScalesWithSpeed ? damage * other.relativeVelocity.magnitude : damage);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {   
                if (playerHealthBar == null)
                {
                    PlayerMainScript playerRef = other.gameObject.GetComponent<PlayerMainScript>();
                    playerHealthBar = playerRef.GetScript<PlayerHealthBar>();
                }
                playerHealthBar.TakeDamage(damage);
                return;
            }

            EntityCombatScript entityCombatScript = other.transform.GetComponent<EntityCombatScript>();
            if (entityCombatScript != null)
            {
                entityCombatScript.TakeDamage(damage);
            }
        }
    }
}
