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
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 720);
        MinimumSize = new Size(700, 600);
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(15, 23, 42);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        BuildInterface();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, AutoScrollMinSize = new Size(0, 700), Padding = new Padding(12), ColumnCount = 1, RowCount = 5 };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Header
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Key panel
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Send input
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // Three output boxes
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Footer
        Controls.Add(root);

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var title = Label("Encrypted messaging", 18, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Top; title.AutoSize = true; title.TextAlign = ContentAlignment.MiddleLeft;
        var subtitle = Label("Stage 2  /  Send a message from Computer A to Computer B", 10, FontStyle.Regular, Color.FromArgb(148, 163, 184));
        subtitle.Dock = DockStyle.Fill; subtitle.AutoSize = false; subtitle.Height = 25; subtitle.TextAlign = ContentAlignment.TopLeft;
        header.Controls.Add(title, 0, 0); header.Controls.Add(subtitle, 0, 1);
        root.Controls.Add(header, 0, 0);

        var keyPanel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(8), ColumnCount = 1, RowCount = 2, AutoSize = true };
        keyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        keyPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        keyLabel.Text = $"ACTIVE DEMONSTRATION KEY: {key}";
        keyLabel.Font = new Font("Consolas", 14, FontStyle.Bold); keyLabel.ForeColor = Color.FromArgb(74, 222, 128);
        keyLabel.Dock = DockStyle.Fill; keyLabel.AutoSize = true; keyLabel.AutoEllipsis = false; keyLabel.TextAlign = ContentAlignment.MiddleLeft;
        var explanation = Label($"Toy cipher rule: shift each letter forward by key mod 26 ({key % 26}). Decryption shifts it backwards.", 9, FontStyle.Regular, Color.FromArgb(203, 213, 225));
        explanation.Dock = DockStyle.Fill; explanation.AutoSize = false; explanation.Height = 35; explanation.AutoEllipsis = false; explanation.TextAlign = ContentAlignment.TopLeft;
        keyPanel.Controls.Add(keyLabel, 0, 0); keyPanel.Controls.Add(explanation, 0, 1);
        root.Controls.Add(keyPanel, 0, 1);

        var send = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(8), ColumnCount = 2, RowCount = 2, AutoSize = true };
        send.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        send.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        send.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        send.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var prompt = Label("MESSAGE FROM COMPUTER A", 9, FontStyle.Bold, Color.FromArgb(56, 189, 248));
        prompt.Dock = DockStyle.Fill; prompt.TextAlign = ContentAlignment.MiddleLeft;
        input.Dock = DockStyle.Fill; input.Margin = new Padding(0, 2, 8, 0); input.MinimumSize = new Size(0, 30);
        input.BackColor = Color.FromArgb(15, 23, 42); input.ForeColor = Color.White; input.BorderStyle = BorderStyle.FixedSingle;
        var sendButton = new Button { Text = "Send to B  →", Dock = DockStyle.Fill, AutoSize = true, MinimumSize = new Size(150, 30), Margin = new Padding(0, 2, 0, 0) };
        StyleButton(sendButton, Color.FromArgb(74, 222, 128), Color.FromArgb(5, 46, 22));
        sendButton.Click += (_, _) => SendMessage();
        input.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { SendMessage(); e.SuppressKeyPress = true; } };
        send.Controls.Add(prompt, 0, 0); send.SetColumnSpan(prompt, 2);
        send.Controls.Add(input, 0, 1); send.Controls.Add(sendButton, 1, 1);
        root.Controls.Add(send, 0, 2);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 8, 0, 0) };
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

        plain = CreateOutputBox();
        cipher = CreateOutputBox();
        decrypted = CreateOutputBox();
        content.Controls.Add(OutputCard("1  /  ORIGINAL PLAINTEXT — what A typed", plain, Color.FromArgb(56, 189, 248)), 0, 0);
        content.Controls.Add(OutputCard("2  /  CIPHERTEXT — what travels across the link", cipher, Color.FromArgb(251, 191, 36)), 0, 1);
        content.Controls.Add(OutputCard("3  /  DECRYPTED PLAINTEXT — what B receives", decrypted, Color.FromArgb(74, 222, 128)), 0, 2);
        root.Controls.Add(content, 0, 3);

        var footer = new Panel { Dock = DockStyle.Fill, AutoSize = true };
        var note = Label("Demonstration only — this Caesar-style shift is not secure encryption.", 9, FontStyle.Italic, Color.FromArgb(248, 113, 113));
        note.Dock = DockStyle.Fill; note.AutoSize = false; note.AutoEllipsis = false; note.TextAlign = ContentAlignment.MiddleLeft; note.Height = 25;
        footer.Controls.Add(note);
        root.Controls.Add(footer, 0, 4);
    }

    private static TextBox CreateOutputBox() => new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
        BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle, Font = new Font("Consolas", 10),
        WordWrap = true
    };

    private static Panel OutputCard(string heading, TextBox box, Color accent)
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, MinimumSize = new Size(0, 90), BackColor = Color.FromArgb(30, 41, 59), Padding = new Padding(8), Margin = new Padding(0, 2, 0, 2), ColumnCount = 1, RowCount = 2 };
        p.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var h = Label(heading, 9, FontStyle.Bold, accent);
        h.Dock = DockStyle.Fill; h.AutoSize = true; h.AutoEllipsis = false; h.TextAlign = ContentAlignment.MiddleLeft;
        box.Dock = DockStyle.Fill; box.Margin = new Padding(0);
        p.Controls.Add(h, 0, 0); p.Controls.Add(box, 0, 1);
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
