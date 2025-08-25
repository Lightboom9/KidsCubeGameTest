using System.Collections.Generic;

namespace KCGT.Core
{
    public abstract class Model
    {
        private readonly Dictionary<string, object> _entries = new();

        public IReadOnlyDictionary<string, object> entries => _entries;

        protected void RegisterEntry(string key, object value)
        {
            _entries.Add(key, value);
        }
    }
}