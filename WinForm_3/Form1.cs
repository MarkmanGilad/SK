using Microsoft.Extensions.AI;
namespace WinForm_3
{
    public partial class Form1 : Form
    {
        private readonly FormConversation chat;
        private string activePrompt = "";
        public Form1(IChatClient client, string modelName)
        {
            InitializeComponent();
            chat = new FormConversation(client, modelName);
            FormClosed += (_, _) => chat.Dispose();
            txtInput.KeyDown += TxtInput_KeyDown;
            cmbProvider.Items.Add(chat.Name);
            cmbProvider.SelectedIndex = 0;
            cmbProvider.Enabled = false;
        }

        private async void TxtInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessageAsync();
            }
        }

        private async void BtnSend_Click(object? sender, EventArgs e) =>
            await SendMessageAsync();

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            rtbChat.Clear();
            chat.Clear();
            lblStatus.Text = "Ready";
        }

        private async Task SendMessageAsync()
        {
            var userMessage = txtInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(userMessage)) return;

            SetUiBusy(true);
            AppendMessage("You", userMessage, Color.Blue);
            txtInput.Clear();

            try
            {
                string prompt = txtSystemPrompt.Text.Trim();
                if (activePrompt != prompt) chat.Clear();
                activePrompt = prompt;
                StartAssistantMessage(chat.Name, Color.DarkGreen);
                await foreach (var chunk in chat.Stream(userMessage, prompt)) AppendAssistantChunk(chunk);
                EndAssistantMessage();
            }
            catch (Exception ex)
            {
                EndAssistantMessage();
                AppendMessage("Error", ex.Message, Color.Red);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        private void StartAssistantMessage(string sender, Color color)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = color;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText($"{sender}:\n");
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.SelectionColor = Color.Black;
        }

        private void AppendAssistantChunk(string chunk)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = Color.Black;
            rtbChat.AppendText(chunk);
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void EndAssistantMessage()
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = Color.Black;
            rtbChat.AppendText("\n\n");
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = color;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText($"{sender}:\n");
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.SelectionColor = Color.Black;
            rtbChat.AppendText($"{message}\n\n");
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void SetUiBusy(bool busy)
        {
            btnSend.Enabled = !busy;
            txtInput.Enabled = !busy;
            txtSystemPrompt.Enabled = !busy;
            progressBar.Visible = busy;
            progressBar.Style = busy ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
            lblStatus.Text = busy ? "Streaming..." : "Ready";
        }
    }
}
