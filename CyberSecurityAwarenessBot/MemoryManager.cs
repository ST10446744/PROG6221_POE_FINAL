using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class MemoryManager
    {
        private Dictionary<string, string> memory =
            new Dictionary<string, string>();

        public void Remember(string key, string value)
        {
            if (!memory.ContainsKey(key))
                memory.Add(key, value);
            else
                memory[key] = value;
        }

        public string Recall(string key)
        {
            if (memory.ContainsKey(key))
                return memory[key];

            return "";
        }
    }
}
