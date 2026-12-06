using Microsoft.Extensions.AI;
namespace WinForm_5
{
    public partial class Form1 : Form
    {
        private readonly FormConversation chat;
        public Form1(IChatClient client, string modelName)
        {
            InitializeComponent();
            chat = new FormConversation(client, modelName);
            FormClosed += (_, _) => chat.Dispose();
            txtInput.KeyDown += TxtInput_KeyDown;
        }

        private void TxtInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend_Click(sender, e);
            }
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            var userMessage = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
                return;

            txtInput.Clear();
            btnSend.Enabled = false;
            txtInput.Enabled = false;

            AppendMessage("אתה: ", userMessage, System.Drawing.Color.Blue);

            try
            {
                var response = await chat.Ask(userMessage);
                AppendMessage(chat.Name + ": ", response, System.Drawing.Color.Green);
            }
            catch (Exception ex)
            {
                AppendMessage("שגיאה: ", ex.Message, System.Drawing.Color.Red);
            }
            finally
            {
                btnSend.Enabled = true;
                txtInput.Enabled = true;
                txtInput.Focus();
            }
        }

        private void AppendMessage(string prefix, string message, System.Drawing.Color color)
        {
            txtChat.SelectionStart = txtChat.TextLength;
            txtChat.SelectionLength = 0;

            txtChat.SelectionColor = color;
            txtChat.SelectionFont = new Font(txtChat.Font, FontStyle.Bold);
            txtChat.AppendText(prefix);

            txtChat.SelectionFont = new Font(txtChat.Font, FontStyle.Regular);
            txtChat.AppendText(message + Environment.NewLine + Environment.NewLine);

            txtChat.SelectionColor = txtChat.ForeColor;
            txtChat.ScrollToCaret();
        }
    }
}
