using System.Collections;
using UnityEngine;

namespace Environment.EntityCombat
{
    public class ChargeAttackTrail : DamagingSurface
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] sprites;
        
        
        public void Setup(float lifetime)
        {
            StartCoroutine(DestroyCoroutine(lifetime));
        }

        private IEnumerator DestroyCoroutine(float lifetime)
        {
            yield return new WaitForSeconds(lifetime/sprites.Length);
            for (int i = 0; i < sprites.Length; i++)
            {
                spriteRenderer.sprite = sprites[i];
                yield return new WaitForSeconds(lifetime/sprites.Length);
            }
            
            Destroy(gameObject);
        }
    }
}
