using System.Collections.Generic;

namespace CyberSecurityAwarenessBot
{
    public class QuizManager
    {
        public List<QuizQuestion> Questions =
            new List<QuizQuestion>();

        public int CurrentQuestion = 0;

        public int Score = 0;

        public bool QuizActive = false;

        public QuizManager()
        {
            Questions.Add(new QuizQuestion()
            {
                Question = "What should you do if an email asks for your password?",
                Answer = "report",
                Explanation = "Never share passwords through email."
            });

            Questions.Add(new QuizQuestion()
            {
                Question = "True or False: Using 123456 is safe.",
                Answer = "false",
                Explanation = "Weak passwords are dangerous."
            });

            Questions.Add(new QuizQuestion()
            {
                Question = "What attack tricks users into revealing information?",
                Answer = "phishing",
                Explanation = "Phishing scams steal information."
            });

            Questions.Add(new QuizQuestion()
            {
                Question = "True or False: Public WiFi is always safe.",
                Answer = "false",
                Explanation = "Public WiFi can be dangerous."
            });

            Questions.Add(new QuizQuestion()
            {
                Question = "What does 2FA stand for?",
                Answer = "two factor authentication",
                Explanation = "2FA adds extra security."
            });
        }

        public string StartQuiz()
        {
            QuizActive = true;

            CurrentQuestion = 0;

            Score = 0;

            return Questions[0].Question;
        }

        public string SubmitAnswer(string input)
        {
            input = input.ToLower();

            QuizQuestion q =
                Questions[CurrentQuestion];

            string response;

            if (input.Contains(q.Answer))
            {
                Score++;

                response =
                    "Correct!\n" +
                    q.Explanation;
            }
            else
            {
                response =
                    "Wrong.\n" +
                    q.Explanation;
            }

            CurrentQuestion++;

            if (CurrentQuestion >= Questions.Count)
            {
                QuizActive = false;

                response +=
                    "\n\nQuiz Finished!\nScore: "
                    + Score + "/" +
                    Questions.Count;

                return response;
            }

            response +=
                "\n\nNext Question:\n" +
                Questions[CurrentQuestion]
                .Question;

            return response;
        }
    }
}
