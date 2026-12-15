using System;
using UnityEngine;

namespace Environment.EntityCombat
{
    public class CombatBarrier : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private BoxCollider2D collider;

        [SerializeField] private Sprite[] openSprites;
        [SerializeField] private Sprite[] closedSprites;

        private Coroutine animationCoroutine;
        
        private void Awake()
        {
            collider.enabled = false;
            animationCoroutine = StartCoroutine(SpriteAnimator.AnimateEntity(spriteRenderer, openSprites));
        }


        public void CloseBarrier()
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = StartCoroutine(SpriteAnimator.AnimateEntity(spriteRenderer, closedSprites));
            collider.enabled = true;
        }

        public void OpenBarrier()
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = StartCoroutine(SpriteAnimator.AnimateEntity(spriteRenderer, openSprites));
            collider.enabled = false;
        }
    }
}
