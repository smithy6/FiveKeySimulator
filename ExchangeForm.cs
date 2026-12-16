using System.Drawing.Drawing2D;

namespace FiveKeySimulator;

public sealed class ExchangeForm : Form
{
    private readonly System.Windows.Forms.Timer animationTimer = new() { Interval = 35 };
    private readonly Label statusLabel = new();
    private readonly Label animationLabel = new();
    private readonly Label finalKeyValue = new();
    private readonly Label finalKeyStatus = new();
    private readonly Label[] exchangeStatus = new Label[5];
    private readonly Label[] exchangeDetails = new Label[5];
    private readonly Panel[] exchangeCards = new Panel[5];
    private readonly Button runButton = new();
    private readonly Button resetButton = new();
    private readonly Button messagingButton = new();
    private readonly CheckBox injectFailure = new();
    private readonly ProgressBar overallProgress = new();
    private readonly Random random = new();

    private readonly int[] publicA = new int[5];
    private readonly int[] publicB = new int[5];
    private readonly int[] secrets = new int[5];
    private int currentExchange;
    private int animationStep;
    private bool running;
    private bool generated;
    private int finalKey;

    private readonly Color background = Color.FromArgb(15, 23, 42);
    private readonly Color panel = Color.FromArgb(30, 41, 59);
    private readonly Color muted = Color.FromArgb(148, 163, 184);
    private readonly Color cyan = Color.FromArgb(56, 189, 248);
    private readonly Color green = Color.FromArgb(74, 222, 128);
    private readonly Color red = Color.FromArgb(248, 113, 113);

    public ExchangeForm()
    {
        Text = "Five-Key Exchange Simulator";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 760);
        Size = new Size(1080, 850);
        BackColor = background;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);
        DoubleBuffered = true;

        BuildInterface();
        animationTimer.Tick += AnimationTimer_Tick;
        ResetSimulation();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(24), BackColor = background };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        Controls.Add(root);

        var heading = new Panel { Dock = DockStyle.Fill };
        var title = MakeLabel("Five-Key Exchange Simulator", 22, FontStyle.Bold, Color.White);
        title.Location = new Point(0, 0);
        title.AutoSize = true;
        heading.Controls.Add(title);
        var subtitle = MakeLabel("Stage 1  /  Generate a shared demonstration key", 10, FontStyle.Regular, muted);
        subtitle.Location = new Point(2, 39);
        subtitle.AutoSize = true;
        heading.Controls.Add(subtitle);
        root.Controls.Add(heading, 0, 0);

        var computers = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, BackColor = background, Padding = new Padding(0, 5, 0, 5) };
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        computers.Controls.Add(ComputerCard("COMPUTER A", "Creates five random public values", "A", cyan), 0, 0);
        var link = new Panel { Dock = DockStyle.Fill };
        var linkTitle = MakeLabel("PUBLIC VALUE EXCHANGE", 8, FontStyle.Bold, muted);
        linkTitle.AutoSize = false; linkTitle.TextAlign = ContentAlignment.MiddleCenter; linkTitle.Dock = DockStyle.Top; linkTitle.Height = 34;
        var arrow = MakeLabel("⇄", 42, FontStyle.Regular, cyan);
        arrow.Dock = DockStyle.Fill; arrow.TextAlign = ContentAlignment.MiddleCenter;
        link.Controls.Add(arrow); link.Controls.Add(linkTitle);
        computers.Controls.Add(link, 1, 0);
        computers.Controls.Add(ComputerCard("COMPUTER B", "Creates five random public values", "B", green), 2, 0);
        root.Controls.Add(computers, 0, 1);

        var progressPanel = new Panel { Dock = DockStyle.Fill };
        overallProgress.Dock = DockStyle.Bottom;
        overallProgress.Height = 13;
        overallProgress.Style = ProgressBarStyle.Continuous;
        overallProgress.Maximum = 5;
        var progressTitle = MakeLabel("EXCHANGE PROGRESS", 9, FontStyle.Bold, muted);
        progressTitle.Location = new Point(0, 0); progressTitle.AutoSize = true;
        statusLabel.Location = new Point(0, 22); statusLabel.AutoSize = true; statusLabel.ForeColor = Color.White;
        progressPanel.Controls.Add(overallProgress); progressPanel.Controls.Add(statusLabel); progressPanel.Controls.Add(progressTitle);
        root.Controls.Add(progressPanel, 0, 2);

        var exchanges = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = background };
        for (int i = 0; i < 5; i++)
        {
            exchanges.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            var card = new Panel { Dock = DockStyle.Fill, BackColor = panel, Margin = new Padding(0, 4, 0, 4), Padding = new Padding(15) };
            exchangeCards[i] = card;
            var number = MakeLabel($"EXCHANGE {i + 1}", 9, FontStyle.Bold, cyan);
            number.Location = new Point(14, 11); number.AutoSize = true;
            var detail = MakeLabel("Waiting for the exchange to start", 10, FontStyle.Regular, muted);
            detail.Location = new Point(14, 34); detail.AutoSize = true;
            var state = MakeLabel("WAITING", 9, FontStyle.Bold, muted);
            state.AutoSize = true; state.TextAlign = ContentAlignment.MiddleRight; state.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            state.Location = new Point(Width - 170, 19);
            card.Resize += (_, _) => state.Location = new Point(card.ClientSize.Width - state.Width - 15, 19);
            card.Controls.Add(number); card.Controls.Add(detail); card.Controls.Add(state);
            exchangeDetails[i] = detail; exchangeStatus[i] = state;
            exchanges.Controls.Add(card, 0, i);
        }
        root.Controls.Add(exchanges, 0, 3);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = background, Padding = new Padding(0, 10, 0, 0) };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        var keyCard = new Panel { Dock = DockStyle.Fill, BackColor = panel, Padding = new Padding(15) };
        var keyTitle = MakeLabel("FINAL COMBINED KEY", 9, FontStyle.Bold, muted);
        keyTitle.Location = new Point(14, 10); keyTitle.AutoSize = true;
        finalKeyValue.Text = "Not generated";
        finalKeyValue.Font = new Font("Consolas", 20, FontStyle.Bold);
        finalKeyValue.ForeColor = muted; finalKeyValue.Location = new Point(14, 35); finalKeyValue.AutoSize = true;
        finalKeyStatus.Text = "Five successful exchanges required";
        finalKeyStatus.Font = new Font("Segoe UI", 9); finalKeyStatus.ForeColor = muted;
        finalKeyStatus.Location = new Point(16, 77); finalKeyStatus.AutoSize = true;
        keyCard.Controls.Add(keyTitle); keyCard.Controls.Add(finalKeyValue); keyCard.Controls.Add(finalKeyStatus);
        bottom.Controls.Add(keyCard, 0, 0);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14, 0, 0, 0) };
        runButton.Text = "Start five exchanges"; runButton.Width = 230; runButton.Height = 36;
        StyleButton(runButton, cyan, Color.FromArgb(8, 47, 73));
        runButton.Click += (_, _) => StartExchanges();
        resetButton.Text = "Reset simulation"; resetButton.Width = 230; resetButton.Height = 32;
        StyleButton(resetButton, Color.FromArgb(71, 85, 105), Color.White);
        resetButton.Click += (_, _) => ResetSimulation();
        messagingButton.Text = "Open messaging window  →"; messagingButton.Width = 230; messagingButton.Height = 36;
        StyleButton(messagingButton, green, Color.FromArgb(5, 46, 22));
        messagingButton.Click += (_, _) => OpenMessaging();
        injectFailure.Text = "  Force next exchange to fail (testing)";
        injectFailure.ForeColor = muted; injectFailure.AutoSize = true; injectFailure.Margin = new Padding(2, 7, 0, 0);
        actions.Controls.Add(runButton); actions.Controls.Add(resetButton); actions.Controls.Add(messagingButton); actions.Controls.Add(injectFailure);
        bottom.Controls.Add(actions, 1, 0);
        root.Controls.Add(bottom, 0, 4);
    }

    private Panel ComputerCard(string name, string description, string letter, Color accent)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = panel, Padding = new Padding(14) };
        var icon = MakeLabel("▣", 34, FontStyle.Regular, accent);
        icon.Location = new Point(12, 14); icon.AutoSize = true;
        var n = MakeLabel(name, 11, FontStyle.Bold, Color.White);
        n.Location = new Point(62, 17); n.AutoSize = true;
        var d = MakeLabel(description, 8, FontStyle.Regular, muted);
        d.Location = new Point(62, 43); d.AutoSize = true;
        p.Controls.Add(icon); p.Controls.Add(n); p.Controls.Add(d);
        return p;
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color) =>
        new() { Text = text, Font = new Font("Segoe UI", size, style), ForeColor = color, BackColor = Color.Transparent };

    private static void StyleButton(Button b, Color back, Color fore)
    {
        b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
        b.BackColor = back; b.ForeColor = fore; b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
    }

    private void ResetSimulation()
    {
        animationTimer.Stop();
        running = false; generated = false; currentExchange = 0; animationStep = 0; finalKey = 0;
        Array.Clear(publicA); Array.Clear(publicB); Array.Clear(secrets);
        overallProgress.Value = 0;
        statusLabel.Text = "Ready. Start the exchange to generate five independent toy secrets.";
        finalKeyValue.Text = "Not generated"; finalKeyValue.ForeColor = muted;
        finalKeyStatus.Text = "Five successful exchanges required"; finalKeyStatus.ForeColor = muted;
        messagingButton.Enabled = false;
        runButton.Enabled = true; runButton.Text = "Start five exchanges";
        for (int i = 0; i < 5; i++)
        {
            exchangeCards[i].BackColor = panel;
            exchangeStatus[i].Text = "WAITING"; exchangeStatus[i].ForeColor = muted;
            exchangeDetails[i].Text = "Waiting for the exchange to start";
            exchangeDetails[i].ForeColor = muted;
        }
        injectFailure.Enabled = true;
    }

    private void StartExchanges()
    {
        if (running || generated) return;
        running = true; runButton.Enabled = false; injectFailure.Enabled = false;
        statusLabel.Text = "Starting exchange 1 of 5...";
        currentExchange = 0; animationStep = 0;
        animationTimer.Start();
    }

    private void AnimationTimer_Tick(object? sender, EventArgs e)
    {
        if (!running) return;
        animationStep++;
        int i = currentExchange;
        exchangeCards[i].BackColor = Color.FromArgb(35, 57, 78);
        exchangeStatus[i].Text = animationStep < 20 ? "SENDING..." : "CALCULATING...";
        exchangeStatus[i].ForeColor = cyan;

        string stage = animationStep switch
        {
            < 20 => $"Computer A → Computer B: sending public value   •   {Math.Min(100, animationStep * 5)}%",
            < 40 => $"Computer B → Computer A: sending public value   •   {Math.Min(100, (animationStep - 20) * 5)}%",
            _ => "Both computers calculate the same shared number..."
        };
        statusLabel.Text = stage;
        exchangeDetails[i].Text = animationStep < 20
            ? "A public number is travelling to Computer B..."
            : animationStep < 40
                ? "B public number is travelling back to Computer A..."
                : "Calculating: (A public number × B public number) mod 101";

        if (animationStep >= 60)
        {
            animationTimer.Stop();
            if (injectFailure.Checked && i == 0)
            {
                exchangeStatus[i].Text = "FAILED";
                exchangeStatus[i].ForeColor = red;
                exchangeCards[i].BackColor = Color.FromArgb(70, 35, 43);
                exchangeDetails[i].Text = "TEST FAILURE: simulated communication error. No shared secret was accepted.";
                statusLabel.Text = "Exchange failed. The final key was NOT generated.";
                running = false; runButton.Enabled = true; runButton.Text = "Retry exchanges";
                finalKeyStatus.Text = "Blocked: one or more exchanges failed"; finalKeyStatus.ForeColor = red;
                return;
            }

            GenerateOneExchange(i);
            currentExchange++;
            overallProgress.Value = currentExchange;
            if (currentExchange >= 5)
            {
                CompleteGeneration();
            }
            else
            {
                animationStep = 0;
                statusLabel.Text = $"Exchange {currentExchange} complete. Preparing exchange {currentExchange + 1}...";
                animationTimer.Start();
            }
        }
    }

    private void GenerateOneExchange(int i)
    {
        // Toy demonstration only: both public values are visible to both simulated computers.
        // The shared value is deliberately easy to calculate by hand.
        int secret;
        do
        {
            publicA[i] = random.Next(1, 101);
            publicB[i] = random.Next(1, 101);
            secret = (publicA[i] * publicB[i]) % 101;
        } while (secrets.Take(i).Contains(secret));

        secrets[i] = secret;
        exchangeStatus[i].Text = "SUCCESS";
        exchangeStatus[i].ForeColor = green;
        exchangeCards[i].BackColor = Color.FromArgb(25, 60, 53);
        exchangeDetails[i].ForeColor = Color.FromArgb(187, 247, 208);
        exchangeDetails[i].Text = $"A public = {publicA[i]}     B public = {publicB[i]}     Shared secret = ({publicA[i]} × {publicB[i]}) mod 101 = {secret}";
    }

    private void CompleteGeneration()
    {
        running = false; generated = true;
        finalKey = secrets.Sum() % 101;
        finalKeyValue.Text = finalKey.ToString();
        finalKeyValue.ForeColor = green;
        finalKeyStatus.Text = $"Generated by adding all five secrets and taking mod 101";
        finalKeyStatus.ForeColor = green;
        statusLabel.Text = "All five exchanges succeeded. The combined demonstration key is ready.";
        runButton.Text = "Key generated"; runButton.Enabled = false;
        messagingButton.Enabled = true;
    }

    private void OpenMessaging()
    {
        if (!generated) return;
        using var form = new MessagingForm(finalKey);
        form.ShowDialog(this);
    }
}
