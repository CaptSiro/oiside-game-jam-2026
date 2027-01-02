using UnityEngine;
using UnityEngine.Events;

namespace Environment.Interactable
{
    public class CombatInteractable : Interactable
    {
        [SerializeField] private UnityEvent combatEvent;

        public void InvokeEvent()
        {
            combatEvent?.Invoke();
        }
    }
}
