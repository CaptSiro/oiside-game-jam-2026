using System.Collections;
using System.Collections.Generic;
using Environment.Interactable;
using Player;
using ScriptableObjects;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Environment.Follower
{
    /// <summary>
    /// Makes an NPC follow the player like a companion (the Fireman and Mirek in Chapter 2).
    ///
    /// How to use:
    /// 1. Add this component to the NPC.
    /// 2. Either tick "Follow On Start", or call <see cref="StartFollowing"/> from a UnityEvent
    ///    (e.g. an <see cref="EntityCustomEventHandler"/> event), and <see cref="StopFollowing"/> to make it stay.
    /// 3. Optional: assign Walk Sprites (and Idle Sprites) to animate it while it walks.
    ///
    /// Followers walk the player's own path and line up behind each other in the order they joined,
    /// so two companions never stand on top of each other.
    /// </summary>
    public class PlayerFollower : MonoBehaviour
    {
        // Every follower currently following, in the order they joined. Index 0 walks closest to the player.
        private static readonly List<PlayerFollower> activeFollowers = new List<PlayerFollower>();

        /// <summary>All followers that are following right now, in the order they joined.</summary>
        public static IReadOnlyList<PlayerFollower> ActiveFollowers => activeFollowers;

        // Clears the list when entering Play Mode with domain reload turned off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => activeFollowers.Clear();

        [Header("Following")]
        [Tooltip("Start following as soon as the scene starts (e.g. the Fireman at the Chapter 2 hatch landing).")]
        [SerializeField] private bool followOnStart;

        [Tooltip("How far behind the player (along the player's path) this follower walks. A second follower walks twice as far back, and so on.")]
        [SerializeField] private float followDistance = 1f;

        [Tooltip("Top walking speed. Keep it a bit above the player's speed so the follower can catch up.")]
        [SerializeField] private float maxSpeed = 6f;

        [Tooltip("Closer than this to its spot, the follower stands still and plays the idle sprites.")]
        [SerializeField] private float stopDistance = 0.05f;

        [Tooltip("Farther than this from the player (after a scene change, falling down a hatch...), the follower jumps straight behind the player.")]
        [SerializeField] private float teleportDistance = 8f;

        [Tooltip("While following, this NPC's colliders become triggers so it never blocks the player in a narrow corridor. You can still interact with it.")]
        [SerializeField] private bool passThroughPlayer = true;

        [Header("Sprites (optional)")]
        [Tooltip("Played while walking. Leave empty to keep the NPC's current sprite.")]
        [SerializeField] private Sprite[] walkSprites;

        [Tooltip("Played while standing. Leave empty to use the sprite the NPC had when it started following.")]
        [SerializeField] private Sprite[] idleSprites;


        [SerializeField] private ItemSO companionItem; 

        // [Tooltip("Tick if the sprites are drawn facing right; they get flipped when walking left. Untick if they face left.")]
        // [SerializeField] private bool spritesFaceRight = true;

        [Header("Events")]
        [Tooltip("E.g. unlock the companion pseudo-item (\"Fireman\", \"Mirek\") in the crafting book.")]
        public UnityEvent onStartFollowing;
        public UnityEvent onStopFollowing;
        
        
        
        private PlayerTrail trail;
        private PlayerMainScript playerRef;
        private SpriteRenderer spriteRenderer;
        private EntityInteraction entityInteraction;
        private Rigidbody2D rb;

        private readonly List<Collider2D> madeTrigger = new List<Collider2D>();
        private Sprite[] capturedIdle;
        private Coroutine ownAnimation;
        private bool? isWalking;

        public bool IsFollowing { get; private set; }

        private void Awake()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            entityInteraction = GetComponent<EntityInteraction>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            if (followOnStart)
            {
                StartFollowing();
            }
        }

        private void OnDisable()
        {
            StopFollowing();
        }

        /// <summary>Join the player. Safe to call more than once.</summary>
        public void StartFollowing()
        {
            if (IsFollowing) return;

            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
            
            if (trail == null)
            {
                playerRef = FindAnyObjectByType<PlayerMainScript>();
                if (playerRef == null)
                {
                    Debug.LogWarning($"{name}: PlayerFollower found no player (PlayerMainScript) in the scene.", this);
                    return;
                }

                trail = playerRef.GetComponent<PlayerTrail>();
                if (trail == null) trail = playerRef.gameObject.AddComponent<PlayerTrail>();
                trail.AddCompanion(companionItem, this);
                playerRef.GetScript<Crafting>().UnlockNewItem(companionItem);
            }

            IsFollowing = true;
            activeFollowers.Add(this);

            if (passThroughPlayer) MakeCollidersTriggers();

            capturedIdle = idleSprites != null && idleSprites.Length > 0
                ? idleSprites
                : spriteRenderer != null ? new[] { spriteRenderer.sprite } : null;
            isWalking = null; // force the first sprite update

            onStartFollowing.Invoke();
        }

        /// <summary>Stay where you are. The followers behind this one move up a spot.</summary>
        public void StopFollowing()
        {
            if (!IsFollowing) return;

            SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());
            playerRef.GetScript<Crafting>().RemoveCompanion(companionItem);
            
            IsFollowing = false;
            activeFollowers.Remove(this);

            RestoreColliders();
            SetWalking(false);

            onStopFollowing.Invoke();
        }

        /// <summary>Toggle following; handy for a single UnityEvent ("come" / "stay").</summary>
        public void ToggleFollowing()
        {
            if (IsFollowing) StopFollowing();
            else StartFollowing();
        }

        /// <summary>Jump straight to this follower's spot behind the player.</summary>
        public void SnapToPlayer()
        {
            if (!IsFollowing) return;
            TryGetTarget(out Vector2 target);
            MoveTo(target);
        }

        private void FixedUpdate()
        {
            Follow(Time.fixedDeltaTime);
        }

        private void Follow(float deltaTime)
        {
            if (!IsFollowing || trail == null) return;

            Vector2 position = rb != null ? rb.position : (Vector2)transform.position;
            bool hasTarget = TryGetTarget(out Vector2 target);

            if (Vector2.Distance(position, trail.transform.position) > teleportDistance)
            {
                MoveTo(target);
                SetWalking(false);
                return;
            }

            Vector2 toTarget = target - position;
            float distance = toTarget.magnitude;

            // Not enough path behind the player yet (they just arrived or haven't moved): wait where we are.
            if (!hasTarget || distance <= stopDistance)
            {
                SetWalking(false);
                return;
            }

            // Ease in when close so it doesn't jitter, full speed when lagging behind.
            float speed = Mathf.Min(maxSpeed, distance * 10f);
            MoveTo(Vector2.MoveTowards(position, target, speed * deltaTime));
            SetWalking(true);
            Face(toTarget.x);
        }

        private bool TryGetTarget(out Vector2 target)
        {
            int place = activeFollowers.IndexOf(this) + 1;
            return trail.TryPointBehind(followDistance * place, out target);
        }

        public void MoveTo(Vector2 position)
        {
            if (rb != null) rb.MovePosition(position);
            else transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private void Face(float directionX)
        {
            if (spriteRenderer == null || Mathf.Abs(directionX) < 0.001f) return;
            bool movingLeft = directionX < 0f;
            // spriteRenderer.flipX = spritesFaceRight ? movingLeft : !movingLeft;
        }

        private void SetWalking(bool walking)
        {
            if (isWalking == walking) return;
            isWalking = walking;

            Sprite[] sprites = walking && walkSprites != null && walkSprites.Length > 0 ? walkSprites : capturedIdle;
            if (sprites == null || sprites.Length == 0 || spriteRenderer == null) return;

            // Entities already animate their own sprites; reuse that so the two never fight over the renderer.
            if (entityInteraction != null)
            {
                entityInteraction.UpdateSprites(sprites);
                return;
            }

            if (ownAnimation != null) StopCoroutine(ownAnimation);
            ownAnimation = null;
            if (sprites.Length > 1)
            {
                ownAnimation = StartCoroutine(System.SpriteAnimator.AnimateEntity(spriteRenderer, sprites));
            }
            else
            {
                spriteRenderer.sprite = sprites[0];
            }
        }

        private void MakeCollidersTriggers()
        {
            foreach (var col in GetComponents<Collider2D>())
            {
                if (col.enabled && !col.isTrigger)
                {
                    col.isTrigger = true;
                    madeTrigger.Add(col);
                }
            }
        }

        private void RestoreColliders()
        {
            foreach (var col in madeTrigger)
            {
                if (col != null) col.isTrigger = false;
            }
            madeTrigger.Clear();
        }

        private void OnDrawGizmosSelected()
        {
            if (!IsFollowing || trail == null) return;
            Gizmos.color = Color.cyan;
            TryGetTarget(out Vector2 target);
            Gizmos.DrawWireSphere(target, 0.15f);
        }
    }
}
