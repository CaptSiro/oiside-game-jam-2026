using System;
using Player;
using UnityEngine;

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
                Debug.Log("entity take damage");
                entityCombatScript.TakeDamage(damageScalesWithSpeed ? damage * other.relativeVelocity.magnitude : damage);
            }
            else
            {
                Debug.Log(other.gameObject.name + " has no entity combat script");
            }
        }
    }
}
