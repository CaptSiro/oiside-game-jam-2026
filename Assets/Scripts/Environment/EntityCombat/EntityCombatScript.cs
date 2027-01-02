using System;
using System.Collections;
using Environment.Interactable;
using Player;
using Player.UI;
using ScriptableObjects;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Environment.EntityCombat
{
    public class EntityCombatScript : MonoBehaviour
    {
        private const float ANGLESTEP = 15f, SPAWNRADIUS = 1f;
        
        private EntitySO entity;
        private Projectile projectilePrefab;
        private PlayerMainScript playerRef;
        private Rigidbody2D rb2d;
        
        private bool isCharging = false;
        private EntitySO.ChargeAttack currentChargeAttack;
        private UIController uIController;
        private float currentHP;


        public void StartCombat(EntitySO e, PlayerMainScript player, EntityInteraction entityInteraction)
        {
            projectilePrefab = Resources.Load<Projectile>("Combat/ProjectilePrefab");
            entity = e;
            playerRef = player;
            playerRef.StartCombat(entity);
            uIController = playerRef.GetScript<UIController>();
            gameObject.layer = LayerMask.NameToLayer("Default");
            entityInteraction.MakeColliderMatchSprite();
            
            currentHP = entity.health;
            
            StartCoroutine(CombatCoroutine());
        }

        public void TakeDamage(float damage)
        {
            currentHP -= damage;
            uIController.UpdateHealthBar(damage, false);
            if (currentHP <= 0)
            {
                EntityCustomEventHandler.Instance.TriggerCustomEvent(entity.endCombatEvent);
                playerRef.EndCombat();
                Destroy(gameObject);
            }
        }

        private IEnumerator CombatCoroutine()
        {
            while (gameObject.activeSelf)
            {
                yield return new WaitForSeconds(entity.delayBetweenAttacks == 0
                    ? 1f
                    : entity.delayBetweenAttacks);
                int attack = Random.Range(0, entity.attacks.Length);

                yield return entity.attacks[attack].Execute(this);
                
                if (entity.attacksLimit != -1)
                {
                    TakeDamage(entity.health / entity.attacksLimit);
                }
            }

        }

        #region projectileAttack
        
        public IEnumerator SpawnProjectileAttack(EntitySO.ProjectileAttack attack)
        {
            switch (attack.type)
            {
                case EntitySO.ShootingType.directed:
                    SpawnDirectedAttack(attack);
                    break;
                
                case EntitySO.ShootingType.around:
                    SpawnAroundAttack(attack);
                    break;
                
                case EntitySO.ShootingType.circleSequence:
                    float totalAngle = attack.amount * ANGLESTEP;
                    float firstAngle = AngleToPosition(playerRef.transform.position, transform.position);

                    for (int i = 0; i < 360f / totalAngle; i++)
                    {
                        Vector2 pseudoTarget = PositionFromAngle(totalAngle * i + firstAngle, new Vector2(transform.position.x, transform.position.y));
                        yield return new WaitForSeconds(0.5f);
                        SpawnDirectedAttack(attack, pseudoTarget);
                    }

                    break;
                
                case EntitySO.ShootingType.sequence:
                    
                    EntitySO.ProjectileAttack a = new EntitySO.ProjectileAttack();
                    a.projectile = attack.projectile;
                    a.amount = 1;
                    
                    for (int i = 0; i < attack.amount; i++)
                    {
                        yield return new WaitForSeconds(0.1f);
                        SpawnDirectedAttack(a);
                    }

                    break;
            }
            
            
        }


        private Vector2 PositionFromAngle(float angle, Vector2 origin)
        {
            float radians = angle * Mathf.Deg2Rad;
            
            Vector2 position = origin + new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            ) * SPAWNRADIUS;

            return position;
        }

        private float AngleToPosition(Vector3 targetPosition, Vector3 sourcePosition)
        {
            Vector2 direction = targetPosition - sourcePosition;

            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }

        private void SpawnDirectedAttack(EntitySO.ProjectileAttack attack, Vector3 targetPosition = default(Vector3))
        {
            if (targetPosition == default(Vector3))
            {
                targetPosition = playerRef.transform.position;
            }

            float centerAngle = AngleToPosition(targetPosition, transform.position);
            
            float startAngle = centerAngle - (attack.amount * ANGLESTEP) / 2f;

            for (int i = 0; i < attack.amount; i++)
            {
                float angle = startAngle + i * ANGLESTEP;

                Vector2 spawnPosition = PositionFromAngle(angle, new Vector2(transform.position.x, transform.position.y));

                Projectile p = Instantiate(projectilePrefab, spawnPosition, attack.projectile.defaultRotation ? Quaternion.identity : Quaternion.Euler(0, 0, angle));
                p.Setup(attack.projectile, playerRef, spawnPosition - new Vector2(transform.position.x, transform.position.y));
            }
        }

        private void SpawnAroundAttack(EntitySO.ProjectileAttack attack)
        {
            float angleStep = 360f / attack.amount;
            
            for (int i = 0; i < attack.amount; i++)
            {
                Vector2 spawnPosition = PositionFromAngle(angleStep * i, new Vector2(transform.position.x, transform.position.y));
                
                Projectile p = Instantiate(projectilePrefab, spawnPosition, attack.projectile.defaultRotation ? Quaternion.identity :Quaternion.Euler(0, 0, (angleStep * i)));
                p.Setup(attack.projectile, playerRef, spawnPosition - new Vector2(transform.position.x, transform.position.y));
            }
        }
        
        #endregion

        #region ChargeAttack

        public IEnumerator StartChargeAttack(EntitySO.ChargeAttack attack)
        {
            if (rb2d == null)
            {
                rb2d = transform.AddComponent<Rigidbody2D>();
                rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
                rb2d.gravityScale = 0f;
            }

            currentChargeAttack = attack;
            yield return new WaitForSeconds(0.5f);

            int bouncesSoFar = 0;
            while (bouncesSoFar <= attack.numberOfBounces)
            {
                rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;
                Vector2 direction = playerRef.transform.position - transform.position;
                rb2d.linearVelocity = direction.normalized * attack.speed;
                isCharging = true;

                if (attack.objectInTrail != null)
                {
                    StartCoroutine(SpawnTrail(attack.objectInTrail, attack.speed));
                }
            
                if (attack.maxDistance > 0)
                {
                    yield return new WaitForSeconds(attack.maxDistance / attack.speed);
                    rb2d.linearVelocity = Vector2.zero;
                    isCharging = false;
                    rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
                }
                else
                {
                    yield return new WaitWhile(() => isCharging);
                }

                bouncesSoFar++;
            }

            
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if(!isCharging || collision.gameObject.layer != LayerMask.NameToLayer("Player"))return;
            
            
            playerRef.GetScript<PlayerHealthBar>().TakeDamage(currentChargeAttack.damage);
            
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            CancelCharge();
        }

        private void OnCollisionStay2D(Collision2D other)
        {
            CancelCharge();
        }

        private void CancelCharge()
        {
            if(!isCharging)return;
            isCharging = false;
            rb2d.linearVelocity = Vector2.zero;
            rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        private IEnumerator SpawnTrail(ChargeAttackTrail trailPrefab, float speed)
        {
            float delay = 1f/speed;
            while (isCharging)
            {
                Vector3 lastPosition = transform.position;
                yield return new WaitForSeconds(delay);
                if (Vector3.Distance(lastPosition, transform.position) >= speed * delay - 0.1f)
                {
                    ChargeAttackTrail spawned = Instantiate(trailPrefab, lastPosition, Quaternion.identity);
                    spawned.Setup(Random.Range(3f, 20f));
                }
            }
        }

        #endregion
    }
}
