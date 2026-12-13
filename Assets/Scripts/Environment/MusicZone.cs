using GameAudio;
using Player;
using ScriptableObjects;
using UnityEngine;

namespace Environment
{
    [RequireComponent(typeof(Collider2D))]
    public class MusicZone : MonoBehaviour
    {
        [SerializeField] private MusicTrackSO locationTrack;
        [SerializeField] private Color gizmoColor = new Color(0.2f, 0.8f, 1f, 0.2f);

        public MusicTrackSO Track => locationTrack;

        private void Reset()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMainScript>() != null && MusicController.Instance != null)
            {
                MusicController.Instance.EnterZone(this);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMainScript>() != null && MusicController.Instance != null)
            {
                MusicController.Instance.ExitZone(this);
            }
        }

        private void OnDrawGizmos()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col == null) return;

            Gizmos.color = gizmoColor;
            Gizmos.DrawCube(col.bounds.center, col.bounds.size);
        }
    }
}