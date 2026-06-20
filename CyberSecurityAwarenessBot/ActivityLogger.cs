using System;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class ActivityLogger
    {
        private List<string> logs =
            new List<string>();

        public void AddLog(string action)
        {
            logs.Insert(0,
                DateTime.Now.ToString("HH:mm") +
                " - " + action);

            if (logs.Count > 10)
                logs.RemoveAt(logs.Count - 1);
        }

        public string GetLogs()
        {
            if (logs.Count == 0)
                return "No activity yet.";

            string result = "";

            foreach (string log in logs)
            {
                result += "• " + log + "\n";
            }

            return result;
        }
    }
}