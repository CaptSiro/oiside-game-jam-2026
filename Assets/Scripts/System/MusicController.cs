using Environment;
using ScriptableObjects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace GameAudio
{
    public class MusicController : MonoBehaviour
    {
        public static MusicController Instance { get; private set; }

        [Header("Mixer Routing")]
        [SerializeField] private AudioMixerGroup musicMixerGroup;

        [Header("Transition Durations (seconds)")]
        [SerializeField] private float locationFadeDuration = 5f;
        [SerializeField] private float scriptedFadeDuration = 3f;
        [SerializeField] private float deathFadeDuration = 2f;
        [SerializeField] private float menuFadeDuration = 2f;

        [Header("Optional Default Tracks")]
        [SerializeField] private MusicTrackSO defaultCombatTrack;

        private AudioSource activeSource;
        private AudioSource inactiveSource;

        private readonly List<MusicZone> activeZones = new List<MusicZone>();
        private MusicTrackSO currentLocationTrack;
        private MusicTrackSO currentPlayingTrack;
        private bool isScriptedMusicActive = false;
        private Coroutine fadeCoroutine;

        public float DeathFadeDuration => deathFadeDuration;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            activeSource = CreateMusicSource("MusicSource_A");
            inactiveSource = CreateMusicSource("MusicSource_B");

            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            activeZones.Clear();
            currentLocationTrack = null;
            isScriptedMusicActive = false;
        }

        private AudioSource CreateMusicSource(string sourceName)
        {
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform);
            AudioSource src = child.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.loop = true;
            src.spatialBlend = 0f;
            src.volume = 0f;
            src.outputAudioMixerGroup = musicMixerGroup;
            return src;
        }

        #region Location Tracking (called by MusicZone)

        public void EnterZone(MusicZone zone)
        {
            if (zone == null) return;

            activeZones.Remove(zone);
            activeZones.Add(zone);
            currentLocationTrack = zone.Track;

            if (!isScriptedMusicActive)
            {
                TransitionToTrack(currentLocationTrack, locationFadeDuration);
            }
        }

        public void ExitZone(MusicZone zone)
        {
            if (zone == null) return;

            activeZones.Remove(zone);

            if (activeZones.Count > 0)
            {
                currentLocationTrack = activeZones[activeZones.Count - 1].Track;

                if (!isScriptedMusicActive)
                {
                    TransitionToTrack(currentLocationTrack, locationFadeDuration);
                }
            }
        }

        #endregion

        #region Scripted, Menu & Death Controls

        public void PlayScriptedMusic(MusicTrackSO scriptedTrack)
        {
            if (scriptedTrack == null || scriptedTrack.clip == null) return;

            isScriptedMusicActive = true;
            TransitionToTrack(scriptedTrack, scriptedFadeDuration);
        }

        public void PlayDefaultCombatMusic()
        {
            if (defaultCombatTrack != null)
            {
                PlayScriptedMusic(defaultCombatTrack);
            }
        }

        public void StopScriptedMusic()
        {
            if (!isScriptedMusicActive) return;

            isScriptedMusicActive = false;
            TransitionToTrack(currentLocationTrack, scriptedFadeDuration);
        }

        /// <summary>
        /// Plays the Main Menu track (fades in on launch, or crossfades when returning from Game).
        /// </summary>
        public void PlayMenuMusic(MusicTrackSO menuTrack)
        {
            isScriptedMusicActive = false;
            activeZones.Clear();
            currentLocationTrack = null;
            TransitionToTrack(menuTrack, menuFadeDuration);
        }

        /// <summary>
        /// Fades all music out to silence (e.g., on player death) and locks location switches
        /// until the scene reloads or StopScriptedMusic() is called.
        /// </summary>
        public void FadeOutMusic(float customDuration = -1f)
        {
            isScriptedMusicActive = true;
            float dur = customDuration >= 0f ? customDuration : deathFadeDuration;
            TransitionToTrack(null, dur);
        }

        #endregion

        #region Crossfade Engine

        private void TransitionToTrack(MusicTrackSO targetTrack, float duration)
        {
            if (targetTrack != null && IsSameTrack(targetTrack, currentPlayingTrack) && activeSource.isPlaying)
            {
                return;
            }

            currentPlayingTrack = targetTrack;

            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }

            fadeCoroutine = StartCoroutine(CrossfadeRoutine(targetTrack, duration));
        }

        private bool IsSameTrack(MusicTrackSO a, MusicTrackSO b)
        {
            if (a == b) return true;
            if (a == null || b == null) return false;
            return a.clip == b.clip;
        }

        private IEnumerator CrossfadeRoutine(MusicTrackSO targetTrack, float duration)
        {
            if (targetTrack == null || targetTrack.clip == null)
            {
                float activeStartVol = activeSource.isPlaying ? activeSource.volume : 0f;
                float inactiveStartVol = inactiveSource.isPlaying ? inactiveSource.volume : 0f;

                float t = 0f;
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime;
                    float frac = duration > 0f ? Mathf.Clamp01(t / duration) : 1f;

                    if (activeSource.isPlaying)
                        activeSource.volume = Mathf.Lerp(activeStartVol, 0f, frac);
                    if (inactiveSource.isPlaying)
                        inactiveSource.volume = Mathf.Lerp(inactiveStartVol, 0f, frac);

                    yield return null;
                }

                activeSource.Stop();
                activeSource.volume = 0f;
                inactiveSource.Stop();
                inactiveSource.volume = 0f;
                fadeCoroutine = null;
                yield break;
            }

            bool reusingInactive = inactiveSource.isPlaying && inactiveSource.clip == targetTrack.clip;

            AudioSource outgoing = activeSource;
            AudioSource incoming = inactiveSource;

            if (!reusingInactive)
            {
                incoming.Stop();
                incoming.clip = targetTrack.clip;
                incoming.loop = targetTrack.loop;
                incoming.volume = 0f;
                incoming.Play();
            }
            else
            {
                incoming.loop = targetTrack.loop;
            }

            activeSource = incoming;
            inactiveSource = outgoing;

            float outStartVol = outgoing.isPlaying ? outgoing.volume : 0f;
            float inStartVol = incoming.volume;
            float inTargetVol = targetTrack.volume;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float frac = duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

                if (outgoing.isPlaying)
                {
                    outgoing.volume = Mathf.Lerp(outStartVol, 0f, frac);
                }
                incoming.volume = Mathf.Lerp(inStartVol, inTargetVol, frac);

                yield return null;
            }

            outgoing.Stop();
            outgoing.volume = 0f;
            incoming.volume = inTargetVol;
            fadeCoroutine = null;
        }

        #endregion
    }
}