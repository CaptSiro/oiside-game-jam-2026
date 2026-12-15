using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(fileName = "NewMusicTrack", menuName = "Scriptable Objects/MusicTrack")]
    public class MusicTrackSO : ScriptableObject
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 0.8f;
        public bool loop = true;
    }
}