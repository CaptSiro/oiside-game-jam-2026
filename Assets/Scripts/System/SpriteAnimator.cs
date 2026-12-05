using System.Collections;
using UnityEngine;

namespace System
{
    public class SpriteAnimator : MonoBehaviour
    {
        public static IEnumerator AnimateEntity(SpriteRenderer spriteRenderer, Sprite[] sprites)
        {
            int animationIndex = 0;
            while (spriteRenderer.gameObject.activeSelf)
            {
                spriteRenderer.sprite = sprites[animationIndex % sprites.Length];
                yield return new WaitForSeconds(0.125f);
                animationIndex++;
            }
        }
    }
}
