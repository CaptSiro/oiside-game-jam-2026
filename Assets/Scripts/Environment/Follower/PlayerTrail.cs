using System.Collections.Generic;
using ScriptableObjects;
using UnityEngine;

namespace Environment.Follower
{
    /// <summary>
    /// Records the path the player walks as a list of breadcrumbs. Followers walk along this path,
    /// so they go around the same corners the player did instead of cutting through walls.
    /// Added to the player automatically by the first <see cref="PlayerFollower"/>; you don't need to add it by hand.
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerTrail : MonoBehaviour
    {
        [Tooltip("A new breadcrumb is dropped every time the player moves this far.")]
        [SerializeField] private float pointSpacing = 0.1f;

        [Tooltip("How much path (in world units) is remembered. Must be longer than the distance of the last follower.")]
        [SerializeField] private float maxLength = 20f;
        
        Dictionary<ItemSO, PlayerFollower> companions = new Dictionary<ItemSO, PlayerFollower>();

        public void AddCompanion(ItemSO item, PlayerFollower companion)
        {
            companions.Add(item, companion);
        }

        public PlayerFollower GetCompanion(ItemSO item)
        {
            return companions[item];
        }
        
        
        // points[0] is the player's current position, later points are older.
        private readonly List<Vector2> points = new List<Vector2>();

        private void OnEnable()
        {
            Clear();
        }

        /// <summary>Forget the path, e.g. after the player was teleported.</summary>
        public void Clear()
        {
            points.Clear();
            points.Add(transform.position);
        }

        private void LateUpdate()
        {
            Vector2 current = transform.position;
            points[0] = current;

            // Drop a breadcrumb once the player has moved far enough from the previous one.
            if (points.Count == 1 || Vector2.Distance(current, points[1]) >= pointSpacing)
            {
                points.Insert(0, current);
            }

            Trim();
        }

        private void Trim()
        {
            float length = 0f;
            for (int i = 1; i < points.Count; i++)
            {
                length += Vector2.Distance(points[i - 1], points[i]);
                if (length > maxLength)
                {
                    // Keep point i (it reaches just past maxLength), drop everything older.
                    if (i + 1 < points.Count)
                    {
                        points.RemoveRange(i + 1, points.Count - i - 1);
                    }
                    return;
                }
            }
        }

        /// <summary>
        /// The point on the path that lies <paramref name="distance"/> units behind the player.
        /// Returns false when the player hasn't walked that far yet; <paramref name="point"/> is then the oldest point.
        /// </summary>
        public bool TryPointBehind(float distance, out Vector2 point)
        {
            for (int i = 1; i < points.Count; i++)
            {
                float segment = Vector2.Distance(points[i - 1], points[i]);
                if (segment >= distance)
                {
                    point = Vector2.Lerp(points[i - 1], points[i], segment <= 0f ? 0f : distance / segment);
                    return true;
                }
                distance -= segment;
            }

            point = points[points.Count - 1];
            return false;
        }
    }
}
