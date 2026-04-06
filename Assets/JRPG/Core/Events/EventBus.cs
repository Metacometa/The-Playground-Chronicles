using System;
using System.Collections.Generic;
using UnityEngine;

namespace JRPG.Core.Events
{
    public class EventBus : MonoBehaviour
    {
        private Dictionary<Type, Delegate> _events = new();

        public void Subscribe<T>(Action<T> observer) where T : IGameEvent
        {
            Type type = typeof(T);

            if (_events.TryGetValue(type, out var observers))
                _events[type] = Delegate.Combine(observers, observer);
            else
                _events[type] = observer;  
        }

        public void Unsubscribe<T>(Action<T> observer) where T : IGameEvent
        {
            Type type = typeof(T);

            if (_events.TryGetValue(type, out var observers))
            {
                var current = Delegate.Remove(observers, observer);
                if (current is null)
                    _events.Remove(type);
                else
                    _events[type] = current;
            }            
        }

        public void Publish<T>(T gameEvent) where T : IGameEvent
        {
            if (_events.TryGetValue(typeof(T), out var observer))
            {
                (observer as Action<T>)?.Invoke(gameEvent);
            }
        }
    }
}