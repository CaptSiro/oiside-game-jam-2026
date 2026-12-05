using System;
using UnityEngine;
using UnityEngine.Events;

namespace Environment.Interactable
{
    public class EntityCustomEventHandler : MonoBehaviour
    {
        [Serializable]
        public class EntityEvent
        {
            public CustomEventType eventType;
            public UnityEvent customEvent;
        }
        
        [SerializeField] private EntityEvent[] events;

        
        public static EntityCustomEventHandler Instance;
        
        private void Awake()
        {
            Instance = this;    
        }

        public void TriggerCustomEvent(CustomEventType eventType)
        {
            foreach (var e in events)
            {
                if (e.eventType == eventType)
                {
                    e.customEvent.Invoke();
                    break;
                }
            }
        }
    }
}
