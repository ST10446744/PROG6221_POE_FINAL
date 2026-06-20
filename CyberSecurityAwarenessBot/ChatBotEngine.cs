using System;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class ChatbotEngine
    {
        private Dictionary<string, List<string>> responses =
            new Dictionary<string, List<string>>();

        private Random random = new Random();

        private MemoryManager memory =
            new MemoryManager();

        private SentimentAnalyzer sentiment =
            new SentimentAnalyzer();

        public QuizManager Quiz =
            new QuizManager();

        public TaskManager Tasks =
            new TaskManager();

        public ActivityLogger Logger =
            new ActivityLogger();

        public NLPProcessor NLP =
            new NLPProcessor();

        private string currentTopic = "";

        public ChatbotEngine()
        {
            AddGreetingResponses();

            AddPasswordResponses();

            AddPhishingResponses();

            AddPrivacyResponses();

            AddScamResponses();

            AddGTAResponses();
        }

        private void AddGreetingResponses()
        {
            responses.Add("hello", new List<string>()
            {
                "Hello! How can I help you stay cyber safe today?",
                "Hey there! Ready to learn some cybersecurity tips?",
                "Hi! Stay alert and stay secure online.",
                "Welcome back! Need help with cybersecurity?",
                "Hello friend! Online safety matters.",
                "Hey! Be careful online today.",
                "Hi there! Cybersecurity is important in today's world.",
                "Greetings! Your digital safety assistant is here.",
                "Hey! Ask me about passwords, scams or phishing.",
                "Hello! Protecting your online identity starts today."
            });

            responses.Add("hi", new List<string>()
            {
                "Hi! Need cybersecurity advice?",
                "Hey! How can I help?",
                "Hi there!",
                "Welcome!",
                "Hey friend!",
                "Good to see you.",
                "Hi! Stay safe online.",
                "Hello human.",
                "Hey there.",
                "Cybersecurity assistant online."
            });

            responses.Add("how are you", new List<string>()
            {
                "I'm doing great and ready to help.",
                "Operating perfectly and ready for cybersecurity discussions.",
                "I'm good! Thanks for asking.",
                "Fully functional and cyber secure.",
                "I'm doing awesome today.",
                "Everything is running smoothly.",
                "Ready to protect users from cyber threats.",
                "Feeling digital today.",
                "I'm excellent! Hope you are too.",
                "Cyber defenses are active and ready."
            });

            responses.Add("who made you", new List<string>()
            {
                "I was developed as a Cybersecurity Awareness Assistant.",
                "A developer created me to help people stay safe online.",
                "I was programmed in C# using WinForms.",
                "I was built to educate users about cybersecurity.",
                "My creator designed me for cybersecurity awareness.",
                "I help users avoid scams and cyber threats.",
                "I was created for educational cybersecurity purposes."
            });

            responses.Add("purpose", new List<string>()
            {
                "My purpose is to educate users about cybersecurity.",
                "I help users stay safe online.",
                "I teach people about phishing, scams, and password safety.",
                "I aim to improve cybersecurity awareness.",
                "I help prevent online scams and attacks.",
                "I provide cybersecurity tips and guidance.",
                "I am your cybersecurity awareness assistant."
            });
        }

        private void AddPasswordResponses()
        {
            responses.Add("password", new List<string>()
            {
                "Use strong unique passwords.",
                "Never reuse passwords.",
                "Enable 2FA whenever possible.",
                "Avoid using birthdays in passwords.",
                "Password managers can improve security.",
                "Long passwords are harder to crack.",
                "Never share passwords with others.",
                "Use symbols and numbers.",
                "Avoid common passwords like 123456.",
                "Strong passwords protect your accounts.",
                "Change passwords regularly.",
                "Do not save passwords on public computers.",
                "Use a mix of uppercase and lowercase letters.",
                "Avoid simple dictionary words.",
                "Passwords should be difficult to guess.",
                "Secure passwords reduce hacking risks.",
                "Do not write passwords publicly.",
                "Keep passwords private.",
                "Avoid predictable password patterns.",
                "Cybercriminals target weak passwords."
            });
        }

        private void AddPhishingResponses()
        {
            responses.Add("phishing", new List<string>()
            {
                "Avoid suspicious links.",
                "Verify email senders carefully.",
                "Never open strange attachments.",
                "Scammers impersonate trusted companies.",
                "Phishing attacks steal information.",
                "Look for spelling mistakes in emails.",
                "Avoid clicking unknown URLs.",
                "Banks rarely ask for passwords via email.",
                "Always verify suspicious messages.",
                "Fake login pages are common.",
                "Be cautious of urgent messages.",
                "Scammers create panic to trick victims.",
                "Hover over links before clicking.",
                "Phishing scams target emotions.",
                "Cybercriminals use fake websites.",
                "Never enter passwords on suspicious sites.",
                "Check website URLs carefully.",
                "HTTPS improves website security.",
                "Do not trust random attachments.",
                "Delete suspicious emails immediately."
            });
        }

        private void AddPrivacyResponses()
        {
            responses.Add("privacy", new List<string>()
            {
                "Review privacy settings often.",
                "Limit personal information online.",
                "Avoid unsafe public WiFi.",
                "Social media oversharing is dangerous.",
                "Disable location sharing when unnecessary.",
                "Private accounts improve online safety.",
                "Use VPNs on public networks.",
                "Protect personal data carefully.",
                "Hackers target exposed information.",
                "Be careful what you post online.",
                "Privacy protects your identity.",
                "Review app permissions regularly.",
                "Avoid sharing banking information online.",
                "Strong privacy habits improve safety.",
                "Cybersecurity starts with awareness.",
                "Your data has value.",
                "Keep sensitive information private.",
                "Do not trust every website.",
                "Privacy reduces cyber risks.",
                "Online privacy matters."
            });
        }

        private void AddScamResponses()
        {
            responses.Add("scam", new List<string>()
            {
                "Scammers often create urgency.",
                "Never send OTP codes to strangers.",
                "Verify before paying anyone.",
                "Scams are becoming more advanced.",
                "Fake giveaways are common scams.",
                "Avoid deals that seem too good.",
                "Scammers impersonate trusted people.",
                "Never trust random investment messages.",
                "Protect banking details carefully.",
                "Online scams target emotions.",
                "Do not trust unknown callers.",
                "Romance scams are increasing online.",
                "Be cautious with online marketplaces.",
                "Scammers pressure victims quickly.",
                "Fraudsters use fake identities.",
                "Always verify payment requests.",
                "Avoid sharing verification codes.",
                "Cybercriminals exploit trust.",
                "Stay alert online.",
                "Scam awareness is important."
            });
        }

        private void AddGTAResponses()
        {
            responses.Add("gta 6", new List<string>()
            {
                "GTA 6 is one of the most anticipated games ever.",
                "Rockstar Games is developing GTA 6.",
                "Vice City returns in GTA 6.",
                "The game features Lucia as a protagonist.",
                "GTA 6 trailers broke internet records.",
                "The map is expected to be massive.",
                "Rockstar focuses heavily on realism.",
                "The game reportedly includes improved AI.",
                "Dynamic weather systems may appear.",
                "The police system is more advanced.",
                "GTA 6 development took many years.",
                "Fans waited over a decade for GTA 6.",
                "The game may evolve over time with updates.",
                "Vehicle physics are expected to improve.",
                "NPC interactions should feel more realistic.",
                "The graphics are next generation.",
                "The world is expected to feel alive.",
                "GTA 6 could become Rockstar's biggest release.",
                "Leaks generated huge online discussion.",
                "Cybersecurity is important when downloading mods for games."
            });
        }

        public string GetResponse(string input)
        {
            input = input.ToLower();

            Logger.AddLog("User said: " + input);

            if (Quiz.QuizActive)
            {
                if (input.Contains("exit quiz")
                    || input.Contains("end quiz")
                    || input.Contains("quit"))
                {
                    Quiz.QuizActive = false;

                    Logger.AddLog(
                        "Quiz ended by user");

                    return "Quiz ended. Your final score was "
                        + Quiz.Score + "/" +
                        Quiz.Questions.Count;
                }

                return Quiz.SubmitAnswer(input);
            }

            string mood =
                sentiment.DetectSentiment(input);

            if (mood == "worried")
            {
                return "It's understandable to feel worried. Cyber threats are real, but learning safe practices can help protect you. One major tip is to never click suspicious links from unknown senders.";
            }

            if (mood == "frustrated")
            {
                return "Cybersecurity can feel overwhelming sometimes, but you're learning important skills that will help keep you safe online.";
            }

            if (mood == "curious")
            {
                return "Curiosity is great in cybersecurity. The more you learn, the safer you become online.";
            }

            if (input.Contains("my name is"))
            {
                string[] parts =
                    input.Split(' ');

                string name =
                    parts[parts.Length - 1];

                memory.Remember("name", name);

                return "Nice to meet you, " + name + ". I'll remember your name.";
            }

            if (input.Contains("i like"))
            {
                string[] parts =
                    input.Split(' ');

                string topic =
                    parts[parts.Length - 1];

                memory.Remember("topic", topic);

                return "Awesome! I'll remember that you like " + topic + ".";
            }

            if (input.Contains("what is my name"))
            {
                string name =
                    memory.Recall("name");

                if (name != "")
                {
                    return "Your name is " + name + ".";
                }

                return "I don't know your name yet.";
            }

            if (input.Contains("what do i like"))
            {
                string topic =
                    memory.Recall("topic");

                if (topic != "")
                {
                    return "You told me you like " + topic + ".";
                }

                return "You haven't told me your interests yet.";
            }

            if (NLP.IsQuizRequest(input))
            {
                Logger.AddLog("Quiz started");

                return Quiz.StartQuiz();
            }

            

            if (NLP.IsLogRequest(input))
            {
                return Logger.GetLogs();
            }
            if (input.Contains("delete task"))
            {
                try
                {
                    string[] parts =
                        input.Split(' ');

                    int number =
                        Convert.ToInt32(parts[2]);

                    Tasks.DeleteTask(number - 1);

                    Logger.AddLog(
                        "Task deleted");

                    return "Task deleted successfully.";
                }
                catch
                {
                    return "Please use: delete task 1";
                }
            }

            if (input.Contains("show tasks"))
            {
                return Tasks.ShowTasks();
            }

            if (input.Contains("another")
                || input.Contains("more")
                || input.Contains("tell me more"))
            {
                if (currentTopic != "")
                {
                    List<string> list =
                        responses[currentTopic];

                    return list[random.Next(list.Count)];
                }
            }

            foreach (var item in responses)
            {
                if (input.Contains(item.Key))
                {
                    currentTopic = item.Key;

                    List<string> list =
                        item.Value;

                    return list[random.Next(list.Count)];
                }
            }

            if (NLP.IsTaskRequest(input))
            {
                Tasks.AddTask(input);

                Logger.AddLog("Task added");

                return "Task added successfully.";
            }

            return "I’m not sure I understand. Try asking me about cybersecurity, phishing, scams, privacy, passwords, GTA 6, tasks, or quizzes.";
        }
    }
}