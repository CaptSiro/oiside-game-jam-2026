using ScriptableObjects;
using UnityEngine;

namespace System
{
    public class SoundManager : MonoBehaviour
    {
        [Serializable]
        public class SoundLibrary
        {
            public AudioClip[] audioClips;
            public float volume = 1f;
        }

        public enum Sound
        {
            footstep,
            speech,
            correct,
            incorrect,
            uiClick,
            pageFlip
        }

        public static SoundManager instance;

        [SerializeField] private SoundLibrary[] audioLibraries;
        [SerializeField] private AudioSource sourcePrefab;
        [SerializeField] private float randomPitchRange = 0.05f;

        private void Awake()
        {
            instance = this;
        }

        public void PlaySound(Sound sound, Vector3 position)
        {
            int index = (int)sound;
            if (audioLibraries == null || index < 0 || index >= audioLibraries.Length) return;

            SoundLibrary soundLibrary = audioLibraries[index];
            if (soundLibrary.audioClips == null || soundLibrary.audioClips.Length == 0) return;

            AudioClip clip = soundLibrary.audioClips[UnityEngine.Random.Range(0, soundLibrary.audioClips.Length)];
            PlayClip(clip, position, soundLibrary.volume);
        }

        public void PlayClip(AudioClip clip, Vector3 position, float volume = 1f, bool randomizePitch = true)
        {
            if (clip == null || sourcePrefab == null) return;

            AudioSource source = Instantiate(sourcePrefab, position, Quaternion.identity);
            source.clip = clip;
            source.volume = volume;
            source.pitch = randomizePitch
                ? UnityEngine.Random.Range(1f - randomPitchRange, 1f + randomPitchRange)
                : 1f;
            source.Play();

            Destroy(source.gameObject, clip.length / Mathf.Max(0.1f, source.pitch));
        }

        public void PlayItemTouchSound(ItemSO item, Vector3 position)
        {
            if (item != null && item.touchSound != null)
            {
                PlayClip(item.touchSound, position, item.touchVolume);
            }
            else
            {
                PlaySound(Sound.uiClick, position);
            }
        }

        public void PlayUIClick() => PlaySound(Sound.uiClick, transform.position);
        public void PlayPageFlip() => PlaySound(Sound.pageFlip, transform.position);
    }
}