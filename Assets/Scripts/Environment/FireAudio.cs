using System;
using System.Collections;
using Player;
using UnityEngine;
using UnityEngine.Audio;

namespace Environment
{
    [RequireComponent(typeof(AudioSource))]
    public class FireAudio : MonoBehaviour
    {
        [Header("Audio Clips")]
        [SerializeField] private AudioClip fireLoopClip;
        [SerializeField] private AudioClip extinguishClip;
        [SerializeField] private AudioMixerGroup mixerGroup;

        [Header("Proximity Settings (2D Units)")]
        [SerializeField] private float fullVolumeDistance = 1.5f;
        [SerializeField] private float maxHearDistance = 5.5f;
        [SerializeField, Range(0f, 1f)] private float maxVolume = 0.8f;
        [SerializeField] private bool enableStereoPan = true;

        [Header("Extinguish Settings")]
        [SerializeField, Range(0f, 1f)] private float extinguishVolume = 1f;
        [SerializeField] private float loopFadeOutDuration = 0.2f;

        private AudioSource loopSource;
        private Transform playerTransform;
        private bool isExtinguished = false;

        private void Awake()
        {
            loopSource = GetComponent<AudioSource>();
            loopSource.playOnAwake = false;
            loopSource.loop = true;
            loopSource.spatialBlend = 0f;
            loopSource.volume = 0f;

            if (mixerGroup != null)
            {
                loopSource.outputAudioMixerGroup = mixerGroup;
            }
        }

        private void Start()
        {
            PlayerMainScript player = FindFirstObjectByType<PlayerMainScript>();
            if (player != null)
            {
                playerTransform = player.transform;
            }

            if (fireLoopClip != null)
            {
                loopSource.clip = fireLoopClip;
                loopSource.time = UnityEngine.Random.Range(0f, fireLoopClip.length);
            }
        }

        private void Update()
        {
            if (isExtinguished || playerTransform == null || fireLoopClip == null) return;

            Vector2 offset = (Vector2)transform.position - (Vector2)playerTransform.position;
            float distance = offset.magnitude;

            if (distance >= maxHearDistance)
            {
                if (loopSource.isPlaying)
                {
                    loopSource.volume = 0f;
                    loopSource.Pause();
                }
                return;
            }

            if (!loopSource.isPlaying)
            {
                loopSource.Play();
            }

            float t = Mathf.InverseLerp(maxHearDistance, fullVolumeDistance, distance);
            loopSource.volume = Mathf.SmoothStep(0f, maxVolume, t);

            if (enableStereoPan)
            {
                loopSource.panStereo = Mathf.Clamp(offset.x / maxHearDistance, -0.7f, 0.7f);
            }
        }

        public void Extinguish()
        {
            if (isExtinguished) return;
            isExtinguished = true;

            if (extinguishClip != null && SoundManager.instance != null)
            {
                SoundManager.instance.PlayClip(extinguishClip, transform.position, extinguishVolume);
            }

            StartCoroutine(FadeOutLoop());
        }

        private IEnumerator FadeOutLoop()
        {
            float startVol = loopSource.volume;
            float elapsed = 0f;

            while (elapsed < loopFadeOutDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                loopSource.volume = Mathf.Lerp(startVol, 0f, elapsed / loopFadeOutDuration);
                yield return null;
            }

            loopSource.Stop();
            loopSource.volume = 0f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, maxHearDistance);

            Gizmos.color = new Color(1f, 0.2f, 0f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, fullVolumeDistance);
        }
    }
}