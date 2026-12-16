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
    private readonly ToolTip detailToolTip = new();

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
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(700, 600);
        Size = new Size(1080, 850);
        WindowState = FormWindowState.Maximized;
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
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, AutoScrollMinSize = new Size(0, 700), ColumnCount = 1, RowCount = 5, Padding = new Padding(12), BackColor = background };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Header
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));  // Computers
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));   // Progress
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Five exchanges (fixed height per panel)
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // Final key and controls
        Controls.Add(root);

        var heading = new Panel { Dock = DockStyle.Fill, AutoSize = true };
        var title = MakeLabel("Five-Key Exchange Simulator", 18, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Top;
        title.AutoSize = true;
        heading.Controls.Add(title);
        var subtitle = MakeLabel("Stage 1  /  Generate a shared demonstration key", 10, FontStyle.Regular, muted);
        subtitle.Dock = DockStyle.Top;
        subtitle.AutoSize = true;
        subtitle.TextAlign = ContentAlignment.TopLeft;
        heading.Controls.Add(subtitle);
        root.Controls.Add(heading, 0, 0);

        var computers = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, BackColor = background, Padding = new Padding(0, 3, 0, 3) };
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16));
        computers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        computers.Controls.Add(ComputerCard("COMPUTER A", "Creates five random public values", "A", cyan), 0, 0);
        var link = new Panel { Dock = DockStyle.Fill };
        var linkTitle = MakeLabel("PUBLIC VALUE EXCHANGE", 7, FontStyle.Bold, muted);
        linkTitle.AutoSize = false; linkTitle.TextAlign = ContentAlignment.MiddleCenter; linkTitle.Dock = DockStyle.Top; linkTitle.Height = 22;
        var arrow = MakeLabel("⇄", 28, FontStyle.Regular, cyan);
        arrow.Dock = DockStyle.Fill; arrow.TextAlign = ContentAlignment.MiddleCenter;
        link.Controls.Add(arrow); link.Controls.Add(linkTitle);
        computers.Controls.Add(link, 1, 0);
        computers.Controls.Add(ComputerCard("COMPUTER B", "Creates five random public values", "B", green), 2, 0);
        root.Controls.Add(computers, 0, 1);

        var progressPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = background };
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));   // Title
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));   // Status
        progressPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 10));   // Progress bar
        overallProgress.Dock = DockStyle.Bottom;
        overallProgress.Height = 10;
        overallProgress.Style = ProgressBarStyle.Continuous;
        overallProgress.Maximum = 5;
        var progressTitle = MakeLabel("EXCHANGE PROGRESS", 9, FontStyle.Bold, muted);
        progressTitle.Dock = DockStyle.Fill; progressTitle.TextAlign = ContentAlignment.MiddleLeft; progressTitle.AutoSize = false;
        statusLabel.Dock = DockStyle.Fill; statusLabel.AutoSize = false; statusLabel.AutoEllipsis = false; statusLabel.ForeColor = Color.White; statusLabel.Height = 18;
        progressPanel.Controls.Add(progressTitle, 0, 0);
        progressPanel.Controls.Add(statusLabel, 0, 1);
        progressPanel.Controls.Add(overallProgress, 0, 2);
        root.Controls.Add(progressPanel, 0, 2);

        var exchanges = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = background, AutoScroll = false };
        for (int i = 0; i < 5; i++)
        {
            exchanges.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            var card = new Panel { Dock = DockStyle.Fill, BackColor = panel, Margin = new Padding(0, 1, 0, 1), Padding = new Padding(5), Height = 95 };
            exchangeCards[i] = card;
            var cardLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = Color.Transparent };
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78));
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var number = MakeLabel($"EXCHANGE {i + 1}", 9, FontStyle.Bold, cyan);
            number.Dock = DockStyle.Fill;
            number.TextAlign = ContentAlignment.MiddleLeft;
            var detail = MakeLabel("Waiting for the exchange to start", 8, FontStyle.Regular, muted);
            detail.Dock = DockStyle.Fill;
            detail.AutoSize = false;
            detail.AutoEllipsis = false;
            detail.TextAlign = ContentAlignment.MiddleLeft;
            var state = MakeLabel("WAITING", 9, FontStyle.Bold, muted);
            state.Dock = DockStyle.Fill;
            state.TextAlign = ContentAlignment.MiddleRight;
            cardLayout.Controls.Add(number, 0, 0);
            cardLayout.Controls.Add(detail, 0, 1);
            cardLayout.Controls.Add(state, 1, 0);
            cardLayout.SetRowSpan(state, 2);
            card.Controls.Add(cardLayout);
            exchangeDetails[i] = detail; exchangeStatus[i] = state;
            detailToolTip.SetToolTip(detail, detail.Text);
            exchanges.Controls.Add(card, 0, i);
        }
        root.Controls.Add(exchanges, 0, 3);

        var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = background, Padding = new Padding(0, 8, 0, 0) };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
        var keyCard = new Panel { Dock = DockStyle.Fill, BackColor = panel, Padding = new Padding(8) };
        var keyLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent };
        keyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        keyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        keyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        var keyTitle = MakeLabel("FINAL COMBINED KEY", 9, FontStyle.Bold, muted);
        keyTitle.Dock = DockStyle.Fill;
        keyTitle.AutoSize = true;
        keyTitle.TextAlign = ContentAlignment.MiddleLeft;
        finalKeyValue.Text = "Not generated";
        finalKeyValue.Font = new Font("Consolas", 16, FontStyle.Bold);
        finalKeyValue.ForeColor = muted; finalKeyValue.Dock = DockStyle.Fill; finalKeyValue.AutoSize = false; finalKeyValue.Height = 38;
        finalKeyValue.TextAlign = ContentAlignment.MiddleLeft;
        finalKeyStatus.Text = "Five successful exchanges required";
        finalKeyStatus.Font = new Font("Segoe UI", 9); finalKeyStatus.ForeColor = muted;
        finalKeyStatus.Dock = DockStyle.Fill; finalKeyStatus.AutoSize = false; finalKeyStatus.Height = 50;
        finalKeyStatus.AutoEllipsis = false; finalKeyStatus.TextAlign = ContentAlignment.TopLeft;
        keyLayout.Controls.Add(keyTitle, 0, 0);
        keyLayout.Controls.Add(finalKeyValue, 0, 1);
        keyLayout.Controls.Add(finalKeyStatus, 0, 2);
        keyCard.Controls.Add(keyLayout);
        bottom.Controls.Add(keyCard, 0, 0);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(8, 0, 0, 0) };
        runButton.Text = "Start five exchanges"; runButton.AutoSize = true; runButton.MinimumSize = new Size(200, 30);
        StyleButton(runButton, cyan, Color.FromArgb(8, 47, 73));
        runButton.Click += (_, _) => StartExchanges();
        resetButton.Text = "Reset simulation"; resetButton.AutoSize = true; resetButton.MinimumSize = new Size(200, 30);
        StyleButton(resetButton, Color.FromArgb(71, 85, 105), Color.White);
        resetButton.Click += (_, _) => ResetSimulation();
        messagingButton.Text = "Open messaging window  →"; messagingButton.AutoSize = true; messagingButton.MinimumSize = new Size(200, 30);
        StyleButton(messagingButton, green, Color.FromArgb(5, 46, 22));
        messagingButton.Click += (_, _) => OpenMessaging();
        injectFailure.Text = "Force next exchange to fail (testing)";
        injectFailure.ForeColor = muted; injectFailure.AutoSize = false; injectFailure.Width = 250; injectFailure.Height = 28;
        injectFailure.Margin = new Padding(2, 3, 0, 0);
        actions.Controls.Add(runButton); actions.Controls.Add(resetButton); actions.Controls.Add(messagingButton); actions.Controls.Add(injectFailure);
        bottom.Controls.Add(actions, 1, 0);
        root.Controls.Add(bottom, 0, 4);
    }

    private Panel ComputerCard(string name, string description, string letter, Color accent)
    {
        var p = new Panel { Dock = DockStyle.Fill, BackColor = panel, Padding = new Padding(8), Height = 110 };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 36));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var icon = MakeLabel("▣", 24, FontStyle.Regular, accent);
        icon.Dock = DockStyle.Fill; icon.TextAlign = ContentAlignment.MiddleCenter;
        var n = MakeLabel(name, 9, FontStyle.Bold, Color.White);
        n.Dock = DockStyle.Top; n.Height = 20;
        var d = MakeLabel(description, 7, FontStyle.Regular, muted);
        d.Dock = DockStyle.Fill; d.AutoEllipsis = true;
        var info = new Panel { Dock = DockStyle.Fill };
        info.Controls.Add(d); info.Controls.Add(n);
        layout.Controls.Add(icon, 0, 0);
        layout.Controls.Add(info, 1, 0);
        p.Controls.Add(layout);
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
            detailToolTip.SetToolTip(exchangeDetails[i], exchangeDetails[i].Text);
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
        detailToolTip.SetToolTip(exchangeDetails[i], exchangeDetails[i].Text);

        if (animationStep >= 60)
        {
            animationTimer.Stop();
            if (injectFailure.Checked && i == 0)
            {
                exchangeStatus[i].Text = "FAILED";
                exchangeStatus[i].ForeColor = red;
                exchangeCards[i].BackColor = Color.FromArgb(70, 35, 43);
                exchangeDetails[i].Text = "TEST FAILURE: simulated communication error. No shared secret was accepted.";
                detailToolTip.SetToolTip(exchangeDetails[i], exchangeDetails[i].Text);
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
        detailToolTip.SetToolTip(exchangeDetails[i], exchangeDetails[i].Text);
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
