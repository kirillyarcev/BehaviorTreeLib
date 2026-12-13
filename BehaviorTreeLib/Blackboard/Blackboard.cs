using System;
using System.Collections.Generic;

namespace BehaviorTreeLib.Blackboard
{
    public class Blackboard
    {
        private readonly Dictionary<string, object> _data = new Dictionary<string, object>();

        public void Set<T>(string key, T value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            _data[key] = value;
        }

        public T Get<T>(string key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (!_data.ContainsKey(key))
            {
                throw new KeyNotFoundException($"Ключ '{key}' не найден.");
            }

            return (T)_data[key];
        }
    }
}
