using System;
using System.Drawing;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace CyberSecurityAwarenessBot
{
    public partial class MainForm : Form
    {
        private RichTextBox chatBox;

        private TextBox inputBox;

        private Button sendButton;

        private Button clearButton;

        private Button quizButton;

        private Button taskButton;

        private Button logButton;

        private Label titleLabel;

        private Label asciiLabel;

        private ChatbotEngine bot;

        private SpeechSynthesizer speaker;

        public MainForm()
        {
            BuildGUI();

            bot = new ChatbotEngine();

            speaker = new SpeechSynthesizer();

            WelcomeUser();
        }

        private void BuildGUI()
        {
            this.Text =
                "Cybersecurity Awareness Assistant";

            this.Size =
                new Size(1200, 800);

            this.BackColor =
                Color.FromArgb(10, 10, 25);

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.FormBorderStyle =
                FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            titleLabel = new Label();

            titleLabel.Text =
                "CYBERSECURITY AWARENESS BOT";

            titleLabel.Font =
                new Font("Consolas",
                24,
                FontStyle.Bold);

            titleLabel.ForeColor =
                Color.Cyan;

            titleLabel.AutoSize = true;

            titleLabel.Location =
                new Point(250, 20);

            asciiLabel = new Label();

            asciiLabel.Text =
@" ██████╗██╗   ██╗██████╗ ███████╗██████╗
██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
╚██████╗   ██║   ██████╔╝███████╗██║  ██║
 ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝";

            asciiLabel.Font =
                new Font("Consolas",
                10,
                FontStyle.Bold);

            asciiLabel.ForeColor =
                Color.Lime;

            asciiLabel.AutoSize = true;

            asciiLabel.Location =
                new Point(290, 80);

            chatBox = new RichTextBox();

            chatBox.Location =
                new Point(170, 230);

            chatBox.Size =
                new Size(820, 430);

            chatBox.BackColor =
                Color.Black;

            chatBox.ForeColor =
                Color.Lime;

            chatBox.Font =
                new Font("Consolas", 11);

            chatBox.ReadOnly = true;

            inputBox = new TextBox();

            inputBox.Location =
                new Point(170, 690);

            inputBox.Size =
                new Size(600, 40);

            inputBox.Font =
                new Font("Segoe UI", 12);

            sendButton =
                MakeButton("SEND",
                790,
                685);

            clearButton =
                MakeButton("CLEAR",
                920,
                685);

            quizButton =
                MakeButton("QUIZ",
                20,
                250);

            taskButton =
                MakeButton("TASKS",
                20,
                330);

            logButton =
                MakeButton("LOG",
                20,
                410);

            sendButton.Click +=
                SendButton_Click;

            clearButton.Click +=
                ClearButton_Click;

            quizButton.Click +=
                QuizButton_Click;

            taskButton.Click +=
                TaskButton_Click;

            logButton.Click +=
                LogButton_Click;

            this.Controls.Add(titleLabel);

            this.Controls.Add(asciiLabel);

            this.Controls.Add(chatBox);

            this.Controls.Add(inputBox);

            this.Controls.Add(sendButton);

            this.Controls.Add(clearButton);

            this.Controls.Add(quizButton);

            this.Controls.Add(taskButton);

            this.Controls.Add(logButton);
        }

        private Button MakeButton(
            string text,
            int x,
            int y)
        {
            Button button =
                new Button();

            button.Text = text;

            button.Size =
                new Size(120, 50);

            button.Location =
                new Point(x, y);

            button.BackColor =
                Color.Cyan;

            button.ForeColor =
                Color.Black;

            button.Font =
                new Font("Segoe UI",
                10,
                FontStyle.Bold);

            return button;
        }

        private void WelcomeUser()
        {
            string greeting =
                "Welcome to the Cybersecurity Awareness Assistant.";

            AddBotMessage(greeting);

            speaker.SpeakAsync(greeting);
        }

        private void SendButton_Click(
            object sender,
            EventArgs e)
        {
            string input =
                inputBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return;

            AddUserMessage(input);

            string response =
                bot.GetResponse(input);

            AddBotMessage(response);

            inputBox.Clear();
        }

        private void ClearButton_Click(
            object sender,
            EventArgs e)
        {
            chatBox.Clear();
        }

        private void QuizButton_Click(
            object sender,
            EventArgs e)
        {
            AddBotMessage(
                bot.Quiz.StartQuiz());
        }

        private void TaskButton_Click(
            object sender,
            EventArgs e)
        {
            AddBotMessage(
                bot.Tasks.ShowTasks());
        }

        private void LogButton_Click(
            object sender,
            EventArgs e)
        {
            AddBotMessage(
                bot.Logger.GetLogs());
        }

        private void AddUserMessage(
            string message)
        {
            chatBox.SelectionColor =
                Color.Cyan;

            chatBox.AppendText(
                "\nYOU: "
                + message + "\n");
        }

        private void AddBotMessage(
            string message)
        {
            chatBox.SelectionColor =
                Color.Lime;

            chatBox.AppendText(
                "\nBOT: "
                + message + "\n");
        }
    }
}
