using System;
using System.Collections;
using GameAudio;
using Player.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Player
{
    public class PlayerHealthBar : PlayerBaseClass
    {
        [SerializeField] private float MaxHealth = 100f;
            
        private float Health;
        private UIController uiController;
        private bool takesDamage = false;
        private bool isDead = false;

        public void DisableHealthBar()
        {
            takesDamage = false;
        }

        private void Awake()
        {
            uiController = playerRef.GetScript<UIController>();
        }

        public void TakeDamage(float damage)
        {
            if (!takesDamage || isDead) return;

            Health -= damage;
            uiController.UpdateHealthBar(damage, true);

            if (Health <= 0)
            {
                StartCoroutine(DeathSequenceCoroutine());
            }
        }

        private IEnumerator DeathSequenceCoroutine()
        {
            isDead = true;
            takesDamage = false;

            float waitTime = 2f;
            if (MusicController.Instance != null)
            {
                waitTime = MusicController.Instance.DeathFadeDuration;
                MusicController.Instance.FadeOutMusic(waitTime);
            }

            Movement movement = playerRef.GetScript<Movement>();
            if (movement != null) movement.enabled = false;
            
            playerRef.EndCombat();
            UIController ui = playerRef.GetScript<UIController>();
            ui.ShowDeathScreen(true);
            
            yield return new WaitForSecondsRealtime(waitTime);
            ui.ShowDeathScreen(false);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void ResetHealth()
        {
            isDead = false;
            Health = MaxHealth;
            takesDamage = true;
            uiController.SetUpPlayerHealthBar(MaxHealth);
        }
        
    }
}
