using UnityEngine;

namespace Environment.Interactable
{
    public class Interactable : MonoBehaviour
    {
        public enum InteractableTypeEnum
        {
            NewItem,
            NPC,
            Puzzle,
            BookPickUp,
            Clue,
            CombatMechanic
        }

        [SerializeField] protected InteractableTypeEnum interactableType;

        public InteractableTypeEnum InteractableType => interactableType;
    }
}
