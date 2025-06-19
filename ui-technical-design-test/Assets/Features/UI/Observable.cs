using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.UI
{
    public class Observable<T>
    {
        private T _value;
        public event Action<T> OnValueChanged;
        private Dictionary<MonoBehaviour, Action<T>> _bindings = new();

        public T Value
        {
            get => _value;
            set
            {
                if (!Equals(_value, value))
                {
                    _value = value;
                    OnValueChanged?.Invoke(_value);
                }
            }
        }

        public Observable(T initialValue = default)
        {
            _value = initialValue;
        }

        public static implicit operator T(Observable<T> w) => w._value;
        
        public void Subscribe(MonoBehaviour target, Action<T> callback)
        {
            void SafeCallback(T val)
            {
                if (target == null || !target)
                {
                    OnValueChanged -= SafeCallback;
                    _bindings.Remove(target);
                    return;
                }

                callback(val);
            }

            _bindings[target] = SafeCallback;
            OnValueChanged += SafeCallback;
        }

        public void Unsubscribe(MonoBehaviour target)
        {
            if (_bindings.TryGetValue(target, out var callback))
            {
                OnValueChanged -= callback;
                _bindings.Remove(target);
            }
        }
    }
}