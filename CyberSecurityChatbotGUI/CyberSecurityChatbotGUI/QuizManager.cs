using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    public class QuizManager
    {

        private List<Question> questions = new List<Question>();

        private int currentQuestion = 0;

        public int Score { get; private set; }



        public class Question
        {
            public string Text { get; set; }

            public string[] Options { get; set; }

            public string Answer { get; set; }

            public string Explanation { get; set; }
        }



        public QuizManager()
        {

            questions.Add(new Question
            {
                Text = "What should you do if you receive an email asking for your password?",
                Options = new string[]
                {
                    "A) Reply with your password",
                    "B) Delete it",
                    "C) Report it as phishing",
                    "D) Ignore it"
                },
                Answer = "C",
                Explanation = "Reporting phishing emails helps prevent scams."
            });



            questions.Add(new Question
            {
                Text = "A strong password should contain:",
                Options = new string[]
                {
                    "A) Only your name",
                    "B) Numbers, symbols and letters",
                    "C) Your birthday",
                    "D) Password123"
                },
                Answer = "B",
                Explanation = "Strong passwords reduce account hacking risks."
            });



            questions.Add(new Question
            {
                Text = "True or False: You should click links from unknown emails.",
                Options = new string[]
                {
                    "A) True",
                    "B) False"
                },
                Answer = "B",
                Explanation = "Unknown links may contain malware or scams."
            });



            questions.Add(new Question
            {
                Text = "What is phishing?",
                Options = new string[]
                {
                    "A) A fishing game",
                    "B) A cyber attack using fake messages",
                    "C) A password manager",
                    "D) Antivirus software"
                },
                Answer = "B",
                Explanation = "Phishing tricks users into revealing information."
            });



            questions.Add(new Question
            {
                Text = "Social engineering attacks target:",
                Options = new string[]
                {
                    "A) People",
                    "B) Computers only",
                    "C) Internet cables",
                    "D) Printers"
                },
                Answer = "A",
                Explanation = "Social engineering manipulates people."
            });



            questions.Add(new Question
            {
                Text = "Safe browsing means:",
                Options = new string[]
                {
                    "A) Visiting any website",
                    "B) Checking website security",
                    "C) Sharing passwords",
                    "D) Downloading everything"
                },
                Answer = "B",
                Explanation = "Always verify websites before sharing information."
            });



            questions.Add(new Question
            {
                Text = "Two-factor authentication improves:",
                Options = new string[]
                {
                    "A) Security",
                    "B) Internet speed",
                    "C) Screen brightness",
                    "D) Storage"
                },
                Answer = "A",
                Explanation = "2FA adds another security layer."
            });



            questions.Add(new Question
            {
                Text = "Malware is:",
                Options = new string[]
                {
                    "A) Malicious software",
                    "B) A password",
                    "C) A browser",
                    "D) A firewall"
                },
                Answer = "A",
                Explanation = "Malware can damage systems or steal data."
            });



            questions.Add(new Question
            {
                Text = "You should share OTP codes with:",
                Options = new string[]
                {
                    "A) Anyone",
                    "B) Friends",
                    "C) Nobody",
                    "D) Online users"
                },
                Answer = "C",
                Explanation = "OTP codes should always stay private."
            });



            questions.Add(new Question
            {
                Text = "A firewall helps to:",
                Options = new string[]
                {
                    "A) Protect networks",
                    "B) Create passwords",
                    "C) Send emails",
                    "D) Store photos"
                },
                Answer = "A",
                Explanation = "Firewalls monitor network traffic."
            });

        }



        public string GetQuestion()
        {

            if (currentQuestion >= questions.Count)
            {
                return GetFinalScore();
            }


            Question q = questions[currentQuestion];


            return
            q.Text + "\n\n" +
            string.Join("\n", q.Options);

        }




        public string CheckAnswer(string answer)
        {

            Question q = questions[currentQuestion];


            string response;


            if (answer.ToUpper() == q.Answer)
            {

                Score++;

                response =
                "Correct! " + q.Explanation;

            }

            else
            {

                response =
                "Incorrect. " + q.Explanation;

            }


            currentQuestion++;


            return response;

        }





        private string GetFinalScore()
        {

            if (Score >= 8)
            {
                return
                "Final Score: " + Score +
                "/10\nGreat job! You're a cybersecurity expert!";
            }


            else
            {

                return
                "Final Score: " + Score +
                "/10\nKeep learning to stay safe online!";

            }

        }


    }
}