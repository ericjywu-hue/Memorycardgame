using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;

namespace Memorycardgame
{
    public partial class frmMemorycard : Form
    {
        // ═══════════════════════════════════════════════
        //  遊戲常數
        // ═══════════════════════════════════════════════
        private const int GRID_ROWS = 4;
        private const int GRID_COLS = 4;
        private const int TOTAL_CARDS = GRID_ROWS * GRID_COLS; // 16
        private const int FLIP_DELAY = 700; // ms，翻回等待時間

        // 8 對 Emoji（不需要外部圖片）
        private readonly string[] SYMBOLS = {
            "🍎", "🍊", "🍋", "🍇",
            "🐶", "🐱", "🐸", "🦊"
        };

        // ═══════════════════════════════════════════════
        //  遊戲狀態
        // ═══════════════════════════════════════════════
        private Button[] cards;        // 16 張牌的按鈕
        private int[] cardValue;    // 每張牌對應的符號索引 0~7
        private bool[] cardMatched;  // 是否已配對成功

        private Button firstCard = null;
        private Button secondCard = null;
        private bool isLocked = false; // 翻回動畫期間封鎖輸入

        private int score = 0;
        private int attempts = 0;
        private int matchedPairs = 0;
        private int timeLeft = 60;

        // ═══════════════════════════════════════════════
        //  UI 元件（程式碼建立）
        // ═══════════════════════════════════════════════
        private TableLayoutPanel gridPanel;
        private Panel topPanel;
        private Label lblTitle, lblScore, lblAttempts, lblTime;
        private Button btnRestart;

        // ═══════════════════════════════════════════════
        //  計時器
        // ═══════════════════════════════════════════════
        private Timer flipBackTimer = new Timer();
        private Timer countdownTimer = new Timer();

        // ═══════════════════════════════════════════════
        //  音效
        // ═══════════════════════════════════════════════
        private SoundPlayer spFlip, spMatch, spFail, spWin;

        // ────────────────────────────────────────────────
        public frmMemorycard()
        {
            InitializeComponent(); // Designer 產生的初始化
            BuildUI();             // 動態建立所有控制項
            LoadSounds();
            StartNewGame();
        }

        // ═══════════════════════════════════════════════
        //  動態建立 UI
        // ═══════════════════════════════════════════════
        private void BuildUI()
        {
            this.Text = "🃏 記憶翻牌遊戲";
            this.Size = new Size(540, 680);
            this.MinimumSize = new Size(500, 640);
            this.BackColor = Color.FromArgb(18, 24, 48);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // ── 頂部資訊列 ────────────────────────────
            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = Color.FromArgb(28, 36, 72),
                Padding = new Padding(10, 6, 10, 6)
            };

            lblTitle = new Label
            {
                Text = "✨ Memory Card Game ✨",
                Font = new Font("Segoe UI Emoji", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            var infoRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 0, 0)
            };

            lblScore = MakeStatLabel("⭐ 分數：0");
            lblAttempts = MakeStatLabel("🔄 次數：0");
            lblTime = MakeStatLabel("⏱ 時間：60");

            btnRestart = new Button
            {
                Text = "🔁 重新開始",
                Font = new Font("Segoe UI Emoji", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(50, 110, 200),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(134, 34),
                Cursor = Cursors.Hand,
                Margin = new Padding(18, 2, 0, 0)
            };
            btnRestart.FlatAppearance.BorderSize = 0;
            btnRestart.Click += (s, e) => StartNewGame();

            infoRow.Controls.Add(lblScore);
            infoRow.Controls.Add(lblAttempts);
            infoRow.Controls.Add(lblTime);
            infoRow.Controls.Add(btnRestart);

            topPanel.Controls.Add(infoRow);
            topPanel.Controls.Add(lblTitle);

            // ── 卡牌 4×4 網格 ─────────────────────────
            gridPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = GRID_ROWS,
                ColumnCount = GRID_COLS,
                Padding = new Padding(14),
                BackColor = Color.FromArgb(18, 24, 48)
            };

            for (int c = 0; c < GRID_COLS; c++)
                gridPanel.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / GRID_COLS));
            for (int r = 0; r < GRID_ROWS; r++)
                gridPanel.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / GRID_ROWS));

            cards = new Button[TOTAL_CARDS];
            for (int i = 0; i < TOTAL_CARDS; i++)
            {
                var btn = new Button
                {
                    Tag = i,
                    Text = "?",
                    Font = new Font("Segoe UI Emoji", 26, FontStyle.Bold),
                    BackColor = Color.FromArgb(45, 60, 120),
                    ForeColor = Color.FromArgb(100, 150, 230),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(5)
                };
                btn.FlatAppearance.BorderColor = Color.FromArgb(70, 100, 200);
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += CardButton_Click;

                cards[i] = btn;
                gridPanel.Controls.Add(btn, i % GRID_COLS, i / GRID_COLS);
            }

            this.Controls.Add(gridPanel);
            this.Controls.Add(topPanel);

            // ── Timer 設定 ────────────────────────────
            flipBackTimer.Interval = FLIP_DELAY;
            flipBackTimer.Tick += FlipBackTimer_Tick;

            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        // 統一樣式的資訊 Label
        private Label MakeStatLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Emoji", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 210, 255),
                AutoSize = false,
                Size = new Size(112, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(4, 2, 4, 2)
            };
        }

        // ═══════════════════════════════════════════════
        //  遊戲初始化
        // ═══════════════════════════════════════════════
        private void StartNewGame()
        {
            flipBackTimer.Stop();
            countdownTimer.Stop();

            score = 0;
            attempts = 0;
            matchedPairs = 0;
            timeLeft = 60;
            firstCard = null;
            secondCard = null;
            isLocked = false;

            // 產生牌值並洗牌（Fisher-Yates）
            cardValue = new int[TOTAL_CARDS];
            cardMatched = new bool[TOTAL_CARDS];

            for (int i = 0; i < TOTAL_CARDS; i++)
                cardValue[i] = i % (TOTAL_CARDS / 2);

            FisherYatesShuffle(cardValue);

            // 重設所有按鈕
            foreach (var btn in cards)
            {
                btn.Text = "?";
                btn.Font = new Font("Segoe UI Emoji", 26, FontStyle.Bold);
                btn.BackColor = Color.FromArgb(45, 60, 120);
                btn.ForeColor = Color.FromArgb(100, 150, 230);
                btn.FlatAppearance.BorderColor = Color.FromArgb(70, 100, 200);
                btn.Enabled = true;
            }

            UpdateLabels();
            lblTime.ForeColor = Color.FromArgb(180, 210, 255);
            countdownTimer.Start();
        }

        // ═══════════════════════════════════════════════
        //  點擊事件
        // ═══════════════════════════════════════════════
        private void CardButton_Click(object sender, EventArgs e)
        {
            if (isLocked) return;

            var btn = (Button)sender;
            int idx = (int)btn.Tag;

            // 不能點已配對或已翻開的牌
            if (cardMatched[idx] || btn == firstCard) return;

            PlaySound(spFlip);
            FlipOpen(btn, idx);

            if (firstCard == null)
            {
                // 翻第一張
                firstCard = btn;
            }
            else
            {
                // 翻第二張，判斷是否配對
                secondCard = btn;
                attempts++;

                int id1 = (int)firstCard.Tag;
                int id2 = (int)secondCard.Tag;

                if (cardValue[id1] == cardValue[id2])
                {
                    // ✅ 配對成功
                    PlaySound(spMatch);
                    cardMatched[id1] = true;
                    cardMatched[id2] = true;
                    SetMatchedStyle(firstCard);
                    SetMatchedStyle(secondCard);
                    score += 10;
                    matchedPairs++;
                    firstCard = secondCard = null;
                    UpdateLabels();

                    if (matchedPairs == TOTAL_CARDS / 2)
                        GameWon();
                }
                else
                {
                    // ❌ 配對失敗，啟動 Timer 翻回
                    PlaySound(spFail);
                    score = Math.Max(0, score - 2);
                    UpdateLabels();
                    isLocked = true;
                    flipBackTimer.Start();
                }
            }
        }

        // ═══════════════════════════════════════════════
        //  Timer 事件
        // ═══════════════════════════════════════════════
        private void FlipBackTimer_Tick(object sender, EventArgs e)
        {
            flipBackTimer.Stop();
            FlipClose(firstCard);
            FlipClose(secondCard);
            firstCard = null;
            secondCard = null;
            isLocked = false;
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTime.Text = $"⏱ 時間：{timeLeft}";

            if (timeLeft <= 10)
                lblTime.ForeColor = Color.FromArgb(255, 70, 70);  // 紅色警告

            if (timeLeft <= 0)
                GameOver();
        }

        // ═══════════════════════════════════════════════
        //  遊戲結果
        // ═══════════════════════════════════════════════
        private void GameWon()
        {
            countdownTimer.Stop();
            PlaySound(spWin);
            int elapsed = 60 - timeLeft;
            MessageBox.Show(
                $"🎉 恭喜通關！\n\n" +
                $"⭐ 最終得分：{score} 分\n" +
                $"⏱ 花費時間：{elapsed} 秒\n" +
                $"🔄 翻牌次數：{attempts} 次",
                "遊戲結束 — 勝利！",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void GameOver()
        {
            countdownTimer.Stop();
            flipBackTimer.Stop();
            isLocked = true;
            foreach (var btn in cards) btn.Enabled = false;

            MessageBox.Show(
                $"⏰ 時間到！\n\n" +
                $"⭐ 得分：{score} 分\n" +
                $"✅ 配對成功：{matchedPairs} 對 / {TOTAL_CARDS / 2} 對",
                "遊戲結束",
                MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
        }

        // ═══════════════════════════════════════════════
        //  按鈕外觀
        // ═══════════════════════════════════════════════
        private void FlipOpen(Button btn, int idx)
        {
            btn.Text = SYMBOLS[cardValue[idx]];
            btn.Font = new Font("Segoe UI Emoji", 28, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(235, 240, 255);
            btn.ForeColor = Color.FromArgb(20, 20, 60);
        }

        private void FlipClose(Button btn)
        {
            if (btn == null) return;
            btn.Text = "?";
            btn.Font = new Font("Segoe UI Emoji", 26, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(45, 60, 120);
            btn.ForeColor = Color.FromArgb(100, 150, 230);
            btn.FlatAppearance.BorderColor = Color.FromArgb(70, 100, 200);
        }

        private void SetMatchedStyle(Button btn)
        {
            btn.BackColor = Color.FromArgb(25, 130, 75);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(50, 220, 110);
            btn.Enabled = false;
        }

        // ═══════════════════════════════════════════════
        //  更新資訊列
        // ═══════════════════════════════════════════════
        private void UpdateLabels()
        {
            lblScore.Text = $"⭐ 分數：{score}";
            lblAttempts.Text = $"🔄 次數：{attempts}";
            lblTime.Text = $"⏱ 時間：{timeLeft}";
        }

        // ═══════════════════════════════════════════════
        //  Fisher-Yates 洗牌
        // ═══════════════════════════════════════════════
        private void FisherYatesShuffle(int[] arr)
        {
            Random rng = new Random();
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                int tmp = arr[i];
                arr[i] = arr[j];
                arr[j] = tmp;
            }
        }

        // ═══════════════════════════════════════════════
        //  音效載入與播放
        // ═══════════════════════════════════════════════
        private void LoadSounds()
        {
            // 把 TTSMAKER 下載的 .wav 放在 Sounds\ 資料夾即可自動載入
            spFlip = TryLoad(@"Sounds\flip.wav");
            spMatch = TryLoad(@"Sounds\match.wav");
            spFail = TryLoad(@"Sounds\fail.wav");
            spWin = TryLoad(@"Sounds\win.wav");
        }

        private SoundPlayer TryLoad(string path)
        {
            try
            {
                if (System.IO.File.Exists(path))
                    return new SoundPlayer(path);
            }
            catch { }
            return null;
        }

        private void PlaySound(SoundPlayer sp)
        {
            try { sp?.Play(); }
            catch { }
        }
    }
}