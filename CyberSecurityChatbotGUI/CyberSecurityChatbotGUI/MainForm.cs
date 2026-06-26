using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace CyberSecurityChatbotGUI
{
    public partial class MainForm : Form
    {
        TaskManager taskManager = new TaskManager();
        private ActivityLogger logger = new ActivityLogger();
        Dictionary<string, string> memory = new Dictionary<string, string>();
        Random random = new Random();
        QuizManager quiz = new QuizManager();
        private void PlayGreeting()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "Assets", "greeting.wav");

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
                else
                {
                    MessageBox.Show("Audio file not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Audio Error: " + ex.Message);
            }
        }

        List<string> passwordResponses = new List<string>()
        {
            "Use strong passwords with symbols and numbers.",
            "Avoid using personal information in passwords.",
            "Use different passwords for different accounts."
        };

        List<string> phishingResponses = new List<string>()
        {
            "Do not click suspicious email links.",
            "Always verify unknown senders.",
            "Be careful of fake login pages."
        };

        public MainForm()
        {
            InitializeComponent();

            PlayGreeting();
            DisplayBotMessage("🔒 Welcome to the Cybersecurity Awareness Bot!");
            DisplayBotMessage("Ask me about passwords, phishing, privacy, or safe browsing.");
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string input = txtUserInput.Text.Trim().ToLower();

            // INPUT VALIDATION
            if (string.IsNullOrWhiteSpace(input))
            {
                DisplayBotMessage("⚠ Please type something.");
                return;
            }

            DisplayUserMessage(input);

            ProcessInput(input);

            txtUserInput.Clear();
            logger.LogActivity("User input: " + input);
        }

        private void ProcessInput(string input)
        {
            // MEMORY FEATURE
            if (input.Contains("my name is"))
            {
                string name = input.Replace("my name is", "").Trim();

                memory["name"] = name;

                DisplayBotMessage($"Nice to meet you, {name}!");

                return;
            }

            if (input.Contains("what is my name"))
            {
                if (memory.ContainsKey("name"))
                {
                    DisplayBotMessage($"Your name is {memory["name"]}.");
                }
                else
                {
                    DisplayBotMessage("I don't know your name yet.");
                }

                return;
            }

            // SENTIMENT DETECTION
            if (input.Contains("worried") ||
                input.Contains("scared") ||
                input.Contains("anxious"))
            {
                DisplayBotMessage("It's okay to feel worried. Staying informed helps protect you online.");
                return;
            }

            // KEYWORD RECOGNITION
            if (input.Contains("password"))
            {
                DisplayBotMessage(GetRandomResponse(passwordResponses));
            }
            else if (input.Contains("phishing"))
            {
                DisplayBotMessage(GetRandomResponse(phishingResponses));
            }
            else if (input.Contains("privacy"))
            {
                DisplayBotMessage("Always review your account privacy settings.");
            }
            else if (input.Contains("browsing"))
            {
                DisplayBotMessage("Avoid suspicious websites and unsafe downloads.");
            }
            else if (input.Contains("how are you"))
            {
                DisplayBotMessage("I'm functioning perfectly and ready to help!");
            }
            else if (input.Contains("purpose"))
            {
                DisplayBotMessage("My purpose is to educate users about cybersecurity.");
            }
            else if (input.Contains("more"))
            {
                DisplayBotMessage("Cybersecurity awareness helps protect your personal information.");
            }
            else if (input.Contains("add task"))
            {

                taskManager.AddTask(
                "Enable Two Factor Authentication",
                "Improve account security",
                DateTime.Now.AddDays(3));


                logger.LogActivity(
                "Task added: Enable Two Factor Authentication"
                );


                DisplayBotMessage(
                "Task added successfully.");

            }
            else if (input.Contains("quiz"))
            {

                DisplayBotMessage(
                quiz.GetQuestion());

            }
            else if (input == "a" ||
            input == "b" ||
            input == "c" ||
            input == "d")
            {

                DisplayBotMessage(
                quiz.CheckAnswer(input));



                DisplayBotMessage(
                quiz.GetQuestion());

            }
            else if (input.Contains("quiz"))
            {
                DisplayBotMessage(
                quiz.GetQuestion());
            }


            else if (input.Contains("add task") ||
                    input.Contains("create task") ||
                    input.Contains("new task"))
            {

                DisplayBotMessage(
                "I detected that you want to create a cybersecurity task.");

            }


            else if (input.Contains("reminder") ||
                    input.Contains("remind") ||
                    input.Contains("remember"))
            {

                DisplayBotMessage(
                "I detected a reminder request. What would you like me to remind you about?");

            }


            else if (input.Contains("password") ||
                    input.Contains("passcode"))
            {

                DisplayBotMessage(
                "For password safety, use strong passwords and enable two-factor authentication.");

            }


            else if (input.Contains("phishing") ||
                    input.Contains("fake email"))
            {

                DisplayBotMessage(
                "Phishing attacks use fake messages to steal information. Never click suspicious links.");

            }


            else if (input.Contains("show activity log") ||
                    input.Contains("what have you done"))
            {

                DisplayBotMessage(
                logger.GetActivityLog());

            }


            else
            {

                DisplayBotMessage(
                "Could you rephrase that? I can help with passwords, phishing, tasks, reminders and quizzes.");

            }
        }

        // RANDOM RESPONSE METHOD
        private string GetRandomResponse(List<string> responses)
        {
            int index = random.Next(responses.Count);

            return responses[index];
        }

        // DISPLAY BOT MESSAGE
        private void DisplayBotMessage(string message)
        {
            rtbConversation.AppendText("Bot: " + message + Environment.NewLine);
        }

        // DISPLAY USER MESSAGE
        private void DisplayUserMessage(string message)
        {
            rtbConversation.AppendText("You: " + message + Environment.NewLine);
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbConversation.Clear();
        }

        // EXIT BUTTON
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtUserInput_TextChanged(object sender, EventArgs e)
        {

        }
    }
}