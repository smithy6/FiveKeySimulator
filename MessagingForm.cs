namespace FiveKeySimulator;

public sealed class MessagingForm : Form
{
    private readonly int key;
    private readonly TextBox input = new();
    private TextBox plain = new();
    private TextBox cipher = new();
    private TextBox decrypted = new();
    private readonly Label keyLabel = new();

    public MessagingForm(int finalKey)
    {
        key = finalKey;
        Text = "Five-Key Simulator — Encrypted Messaging";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 720);
        MinimumSize = new Size(850, 650);
        BackColor = Color.FromArgb(15, 23, 42);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        BuildInterface();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 4 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill };
        var title = Label("Encrypted messaging", 22, FontStyle.Bold, Color.White);
        title.Location = new Point(0, 0); title.AutoSize = true;
        var subtitle = Label("Stage 2  /  Send a message from Computer A to Computer B", 10, FontStyle.Regular, Color.FromArgb(148, 163, 184));
        subtitle.Location = new Point(2, 40); subtitle.AutoSize = true;
        header.Controls.Add(title); header.Controls.Add(subtitle);
        root.Controls.Add(header, 0, 0);

        var keyPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(15) };
        keyLabel.Text = $"ACTIVE DEMONSTRATION KEY: {key}";
        keyLabel.Font = new Font("Consolas", 17, FontStyle.Bold); keyLabel.ForeColor = Color.FromArgb(74, 222, 128);
        keyLabel.Location = new Point(15, 14); keyLabel.AutoSize = true;
        var explanation = Label($"Toy cipher rule: shift each letter forward by key mod 26 ({key % 26}). Decryption shifts it backwards.", 9, FontStyle.Regular, Color.FromArgb(203, 213, 225));
        explanation.Location = new Point(17, 55); explanation.AutoSize = true;
        keyPanel.Controls.Add(keyLabel); keyPanel.Controls.Add(explanation);
        root.Controls.Add(keyPanel, 0, 1);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(0, 15, 0, 0) };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

        var send = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(12) };
        var prompt = Label("MESSAGE FROM COMPUTER A", 9, FontStyle.Bold, Color.FromArgb(56, 189, 248));
        prompt.Location = new Point(12, 9); prompt.AutoSize = true;
        input.Location = new Point(12, 35); input.Width = 690; input.Height = 32; input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        input.BackColor = Color.FromArgb(15, 23, 42); input.ForeColor = Color.White; input.BorderStyle = BorderStyle.FixedSingle;
        var sendButton = new Button { Text = "Send to B  →", Width = 150, Height = 32, Location = new Point(715, 34), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        StyleButton(sendButton, Color.FromArgb(74, 222, 128), Color.FromArgb(5, 46, 22));
        sendButton.Click += (_, _) => SendMessage();
        input.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { SendMessage(); e.SuppressKeyPress = true; } };
        send.Controls.Add(prompt); send.Controls.Add(input); send.Controls.Add(sendButton);
        content.Controls.Add(send, 0, 0);

        plain = CreateOutputBox();
        cipher = CreateOutputBox();
        decrypted = CreateOutputBox();
        content.Controls.Add(OutputCard("1  /  ORIGINAL PLAINTEXT — what A typed", plain, Color.FromArgb(56, 189, 248)), 0, 1);
        content.Controls.Add(OutputCard("2  /  CIPHERTEXT — what travels across the link", cipher, Color.FromArgb(251, 191, 36)), 0, 2);
        content.Controls.Add(OutputCard("3  /  DECRYPTED PLAINTEXT — what B receives", decrypted, Color.FromArgb(74, 222, 128)), 0, 3);
        root.Controls.Add(content, 0, 2);

        var footer = new Panel { Dock = DockStyle.Fill };
        var note = Label("Demonstration only — this Caesar-style shift is not secure encryption.", 9, FontStyle.Italic, Color.FromArgb(248, 113, 113));
        note.Location = new Point(0, 20); note.AutoSize = true;
        footer.Controls.Add(note);
        root.Controls.Add(footer, 0, 3);
    }

    private static TextBox CreateOutputBox() => new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 11),
        WordWrap = true
    };

    private static Panel OutputCard(string heading, TextBox box, Color accent)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(12), Margin = new Padding(0, 4, 0, 4) };
        var h = Label(heading, 9, FontStyle.Bold, accent);
        h.Dock = DockStyle.Top; h.Height = 24;
        box.Dock = DockStyle.Fill;
        p.Controls.Add(box); p.Controls.Add(h);
        return p;
    }

    private void SendMessage()
    {
        string message = input.Text;
        if (string.IsNullOrWhiteSpace(message)) return;

        plain.Text = message;
        cipher.Text = Transform(message, key % 26);
        decrypted.Text = Transform(cipher.Text, -(key % 26));
        input.Clear();
    }

    // Caesar-style shift: letters rotate; spaces, digits and punctuation remain unchanged.
    private static string Transform(string text, int shift)
    {
        return new string(text.Select(c =>
        {
            if (c is >= 'a' and <= 'z') return (char)('a' + Mod(c - 'a' + shift, 26));
            if (c is >= 'A' and <= 'Z') return (char)('A' + Mod(c - 'A' + shift, 26));
            return c;
        }).ToArray());
    }

    private static int Mod(int value, int modulus) => (value % modulus + modulus) % modulus;

    private static Label Label(string text, float size, FontStyle style, Color color) =>
        new() { Text = text, Font = new Font("Segoe UI", size, style), ForeColor = color, BackColor = Color.Transparent };

    private static void StyleButton(Button b, Color back, Color fore)
    {
        b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
        b.BackColor = back; b.ForeColor = fore; b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
    }
}
