namespace CyberSecurityAwarenessBot
{
    public class NLPProcessor
    {
        public bool IsTaskRequest(string input)
        {
            input = input.ToLower();

            return input.Contains("task")
                || input.Contains("remind")
                || input.Contains("remember");
        }

        public bool IsQuizRequest(string input)
        {
            input = input.ToLower();

            return input.Contains("quiz")
                || input.Contains("game");
        }

        public bool IsLogRequest(string input)
        {
            input = input.ToLower();

            return input.Contains("log")
                || input.Contains("activity");
        }
    }
}
