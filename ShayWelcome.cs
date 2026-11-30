using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace ShayWelcome
{
    public class SplashScreenForm : Form
    {
        private enum AppStage
        {
            IntroWelcome,   // Screen 1: Executive Welcome ("תודה שבחרת בנו לרכוש את מחשבך החדש")
            MainBrand,      // Screen 2: Executive Brand Presentation ("שי גבעוני • הטכנאים")
            FadingOut
        }

        private AppStage currentStage = AppStage.IntroWelcome;
        private System.Windows.Forms.Timer mainTimer;
        private System.Windows.Forms.Timer animTimer;

        private float globalOpacity = 0f;
        private int stageElapsedMs = 0;
        private const int INTRO_DURATION_MS = 5000;
        private const int MAIN_DURATION_MS = 7000;

        private Image signatureImg = null;
        private float animPhase = 0f;

        private Button btnNextOrClose;
        private Button btnToggleStartup;

        // Custom High-End Font Engine (Assistant / SecularOne / Rubik)
        private static PrivateFontCollection pfcTitle = new PrivateFontCollection();
        private static PrivateFontCollection pfcBody = new PrivateFontCollection();
        private static FontFamily titleFontFamily = null;
        private static FontFamily bodyFontFamily = null;

        public SplashScreenForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.ShowInTaskbar = false;
            this.BackColor = Color.FromArgb(4, 6, 12);
            this.DoubleBuffered = true;
            this.Opacity = 0.0;
            this.Cursor = Cursors.Hand;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            InitCustomFonts();
            LoadSignatureImage();
            InitializeButtons();

            this.Click += (s, e) => HandleUserNext();
            this.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Right)
                {
                    HandleUserNext();
                }
            };

            mainTimer = new System.Windows.Forms.Timer();
            mainTimer.Interval = 25;
            mainTimer.Tick += OnMainTimerTick;

            animTimer = new System.Windows.Forms.Timer();
            animTimer.Interval = 35;
            animTimer.Tick += (s, e) => {
                animPhase += 0.03f;
                if (animPhase > (float)(Math.PI * 2)) animPhase = 0f;
                this.Invalidate();
            };

            this.Load += (s, e) => {
                PositionButtons();
                mainTimer.Start();
                animTimer.Start();
            };

            this.Resize += (s, e) => PositionButtons();
        }

        private static void InitCustomFonts()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;

                string[] titleCandidates = new string[] {
                    Path.Combine(appDir, "SecularOne.ttf"),
                    @"C:\Users\User\Desktop\SHAY APP\SecularOne.ttf",
                    Path.Combine(appDir, "Assistant.ttf"),
                    @"C:\Users\User\Desktop\SHAY APP\Assistant.ttf"
                };

                foreach (var path in titleCandidates)
                {
                    if (File.Exists(path))
                    {
                        pfcTitle.AddFontFile(path);
                        if (pfcTitle.Families.Length > 0)
                        {
                            titleFontFamily = pfcTitle.Families[pfcTitle.Families.Length - 1];
                            break;
                        }
                    }
                }

                string[] bodyCandidates = new string[] {
                    Path.Combine(appDir, "Assistant.ttf"),
                    @"C:\Users\User\Desktop\SHAY APP\Assistant.ttf",
                    Path.Combine(appDir, "Rubik.ttf"),
                    @"C:\Users\User\Desktop\SHAY APP\Rubik.ttf"
                };

                foreach (var path in bodyCandidates)
                {
                    if (File.Exists(path))
                    {
                        pfcBody.AddFontFile(path);
                        if (pfcBody.Families.Length > 0)
                        {
                            bodyFontFamily = pfcBody.Families[pfcBody.Families.Length - 1];
                            break;
                        }
                    }
                }
            }
            catch { }
        }

        private static Font GetTitleFont(float size, FontStyle style = FontStyle.Bold)
        {
            if (titleFontFamily != null)
            {
                try { return new Font(titleFontFamily, size, style); } catch { }
            }
            if (bodyFontFamily != null)
            {
                try { return new Font(bodyFontFamily, size, style); } catch { }
            }
            return new Font("Segoe UI", size, style);
        }

        private static Font GetBodyFont(float size, FontStyle style = FontStyle.Regular)
        {
            if (bodyFontFamily != null)
            {
                try { return new Font(bodyFontFamily, size, style); } catch { }
            }
            return new Font("Segoe UI", size, style);
        }

        private void InitializeButtons()
        {
            btnNextOrClose = new Button();
            btnNextOrClose.Text = "המשך לעבודה ➔";
            btnNextOrClose.Font = GetBodyFont(10.5f, FontStyle.Bold);
            btnNextOrClose.ForeColor = Color.FromArgb(203, 213, 225);
            btnNextOrClose.BackColor = Color.FromArgb(15, 23, 42);
            btnNextOrClose.FlatStyle = FlatStyle.Flat;
            btnNextOrClose.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnNextOrClose.FlatAppearance.BorderSize = 1;
            btnNextOrClose.Size = new Size(165, 42);
            btnNextOrClose.Cursor = Cursors.Hand;
            btnNextOrClose.Click += (s, e) => HandleUserNext();

            btnToggleStartup = new Button();
            UpdateStartupButtonText();
            btnToggleStartup.Font = GetBodyFont(9.5f, FontStyle.Regular);
            btnToggleStartup.BackColor = Color.FromArgb(10, 15, 29);
            btnToggleStartup.FlatStyle = FlatStyle.Flat;
            btnToggleStartup.FlatAppearance.BorderSize = 1;
            btnToggleStartup.Size = new Size(240, 42);
            btnToggleStartup.Cursor = Cursors.Hand;
            btnToggleStartup.Click += (s, e) => ToggleStartupRegistration();

            this.Controls.Add(btnNextOrClose);
            this.Controls.Add(btnToggleStartup);
        }

        private void PositionButtons()
        {
            int margin = Math.Max(25, (int)(this.ClientSize.Width * 0.03f));
            int bottomMargin = Math.Max(25, (int)(this.ClientSize.Height * 0.04f));

            if (btnNextOrClose != null)
            {
                btnNextOrClose.Location = new Point(margin, this.ClientSize.Height - btnNextOrClose.Height - bottomMargin);
            }
            if (btnToggleStartup != null)
            {
                btnToggleStartup.Location = new Point(this.ClientSize.Width - btnToggleStartup.Width - margin, this.ClientSize.Height - btnToggleStartup.Height - bottomMargin);
            }
        }

        private void HandleUserNext()
        {
            if (currentStage == AppStage.IntroWelcome)
            {
                SwitchToMainBrandStage();
            }
            else if (currentStage == AppStage.MainBrand)
            {
                StartFadeOutAndClose();
            }
        }

        private void SwitchToMainBrandStage()
        {
            currentStage = AppStage.MainBrand;
            stageElapsedMs = 0;
            if (btnNextOrClose != null)
            {
                btnNextOrClose.Text = "כניסה למערכת ➔";
            }
            this.Invalidate();
        }

        private void StartFadeOutAndClose()
        {
            currentStage = AppStage.FadingOut;
        }

        private void OnMainTimerTick(object sender, EventArgs e)
        {
            if (globalOpacity < 1f && currentStage != AppStage.FadingOut)
            {
                globalOpacity += 0.04f;
                if (globalOpacity > 1f) globalOpacity = 1f;
                this.Opacity = globalOpacity;
            }

            if (currentStage == AppStage.IntroWelcome)
            {
                stageElapsedMs += mainTimer.Interval;
                if (stageElapsedMs >= INTRO_DURATION_MS)
                {
                    SwitchToMainBrandStage();
                }
            }
            else if (currentStage == AppStage.MainBrand)
            {
                stageElapsedMs += mainTimer.Interval;
                if (stageElapsedMs >= MAIN_DURATION_MS)
                {
                    StartFadeOutAndClose();
                }
            }
            else if (currentStage == AppStage.FadingOut)
            {
                globalOpacity -= 0.05f;
                if (globalOpacity <= 0f)
                {
                    globalOpacity = 0f;
                    this.Opacity = 0f;
                    mainTimer.Stop();
                    animTimer.Stop();
                    this.Close();
                }
                else
                {
                    this.Opacity = globalOpacity;
                }
            }

            this.Invalidate();
        }

        private bool IsRegisteredInStartup()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (rk != null)
                    {
                        return rk.GetValue("ShayWelcomeScreen") != null;
                    }
                }
            }
            catch { }
            return false;
        }

        private void UpdateStartupButtonText()
        {
            bool isReg = IsRegisteredInStartup();
            if (isReg)
            {
                btnToggleStartup.Text = "✓ מוגדר בעליית המערכת (בטל)";
                btnToggleStartup.ForeColor = Color.FromArgb(52, 211, 153);
                btnToggleStartup.FlatAppearance.BorderColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                btnToggleStartup.Text = "הפעל בעליית המחשב";
                btnToggleStartup.ForeColor = Color.FromArgb(148, 163, 184);
                btnToggleStartup.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            }
        }

        private void ToggleStartupRegistration()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (rk != null)
                    {
                        if (IsRegisteredInStartup())
                        {
                            rk.DeleteValue("ShayWelcomeScreen", false);
                            MessageBox.Show("מסך הפתיחה הוסר מעליית המחשב.", "בקרת עלייה", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            rk.SetValue("ShayWelcomeScreen", "\"" + exePath + "\"");
                            MessageBox.Show("מסך הפתיחה הוגדר בהצלחה ויוצג בעליית המחשב!", "הוגדר בהצלחה", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                UpdateStartupButtonText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בהגדרת עליית המחשב: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSignatureImage()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] possiblePaths = new string[] {
                    Path.Combine(appDir, "signature.jpg"),
                    Path.Combine(appDir, "signature.png"),
                    @"C:\Users\User\Desktop\SHAY APP\signature.jpg"
                };

                foreach (var p in possiblePaths)
                {
                    if (File.Exists(p))
                    {
                        using (FileStream fs = new FileStream(p, FileMode.Open, FileAccess.Read))
                        {
                            Image img = Image.FromStream(fs);
                            signatureImg = new Bitmap(img);
                        }
                        break;
                    }
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // 1. Deep Obsidian & Carbon Background
            using (SolidBrush baseBg = new SolidBrush(Color.FromArgb(4, 6, 12)))
            {
                g.FillRectangle(baseBg, 0, 0, w, h);
            }

            // 2. Soft Executive Radial Champagne Light
            float pulseOffset = (float)(Math.Sin(animPhase) * 25);
            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(w * 0.5f - (w * 0.35f), h * 0.45f - (h * 0.30f) + pulseOffset, w * 0.70f, h * 0.60f);
                using (PathGradientBrush pgb = new PathGradientBrush(glowPath))
                {
                    pgb.CenterColor = Color.FromArgb(18, 212, 175, 55);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillPath(pgb, glowPath);
                }
            }

            // Calculate Dynamic Scale for Any Screen Resolution
            float scale = Math.Min(w / 1920f, h / 1080f);
            scale = Math.Max(0.72f, Math.Min(1.6f, scale));

            // 3. Render Stage
            if (currentStage == AppStage.IntroWelcome)
            {
                DrawScreen1_ExecutiveWelcome(g, w, h, scale);
            }
            else
            {
                DrawScreen2_ExecutiveBrand(g, w, h, scale);
            }
        }

        // ==========================================
        // SCREEN 1: EXECUTIVE WELCOME
        // ==========================================
        private void DrawScreen1_ExecutiveWelcome(Graphics g, int w, int h, float scale)
        {
            int cardW = (int)Math.Min(w - 60, 1100 * scale);
            int cardH = (int)Math.Min(h - 120, 580 * scale);
            if (cardW < 500) cardW = w - 40;
            if (cardH < 400) cardH = h - 90;

            int cardX = (w - cardW) / 2;
            int cardY = (h - cardH) / 2;

            DrawExecutiveMonolithCard(g, new Rectangle(cardX, cardY, cardW, cardH));

            StringFormat sfCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = 0
            };

            int curY = cardY + (int)(36 * scale);

            // 1. Minimalist Luxury Tagline
            float tagFontSize = Math.Max(9.5f, 12f * scale);
            using (Font fTag = GetBodyFont(tagFontSize, FontStyle.Bold))
            using (SolidBrush bTag = new SolidBrush(Color.FromArgb(212, 175, 55))) // Champagne Gold
            {
                g.DrawString("P R E M I U M   C O M P U T I N G   E X P E R I E N C E", fTag, bTag, new RectangleF(cardX + 20, curY, cardW - 40, 24 * scale), sfCenter);
            }

            curY += (int)(38 * scale);

            // 2. Main Executive Title with Dynamic Font Sizing (NEVER CLIPS!)
            string mainTitleText = "תודה שבחרת בנו לרכוש את מחשבך החדש";
            float titleFontSize = Math.Max(20f, 32f * scale);

            using (Font fMainTest = GetTitleFont(titleFontSize, FontStyle.Bold))
            {
                SizeF sz = g.MeasureString(mainTitleText, fMainTest);
                if (sz.Width > cardW - 60)
                {
                    titleFontSize = titleFontSize * ((cardW - 60) / sz.Width) * 0.95f;
                }
            }

            int titleBoxH = (int)(68 * scale);
            using (Font fMain = GetTitleFont(titleFontSize, FontStyle.Bold))
            using (SolidBrush bWhite = new SolidBrush(Color.FromArgb(252, 252, 254)))
            {
                RectangleF titleRect = new RectangleF(cardX + 20, curY, cardW - 40, titleBoxH);
                g.DrawString(mainTitleText, fMain, bWhite, titleRect, sfCenter);
            }

            curY += titleBoxH + (int)(6 * scale);

            // 3. Subtle Gold Hairline Divider
            int divMargin = (int)(cardW * 0.18f);
            DrawGoldHairline(g, cardX + divMargin, cardX + cardW - divMargin, curY);

            curY += (int)(26 * scale);

            // 4. Refined Body Paragraphs
            float body1FontSize = Math.Max(12f, 15f * scale);
            float body2FontSize = Math.Max(10.5f, 13f * scale);

            using (Font fBody1 = GetBodyFont(body1FontSize, FontStyle.Regular))
            using (SolidBrush bBody1 = new SolidBrush(Color.FromArgb(226, 232, 240)))
            {
                int p1H = (int)(32 * scale);
                RectangleF p1Rect = new RectangleF(cardX + 30, curY, cardW - 60, p1H);
                g.DrawString("המחשב שלך נבנה, הותקן ונבדק בקפידה כדי להבטיח רמת ביצועים ואמינות ללא פשרות.", fBody1, bBody1, p1Rect, sfCenter);
                curY += p1H + (int)(6 * scale);
            }

            using (Font fBody2 = GetBodyFont(body2FontSize, FontStyle.Regular))
            using (SolidBrush bBody2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
            {
                int p2H = (int)(30 * scale);
                RectangleF p2Rect = new RectangleF(cardX + 30, curY, cardW - 60, p2H);
                g.DrawString("אנו מעמידים לרשותך 30 שנה של ניסיון מקצועי, ליווי אישי ומחויבות מלאה לשביעות רצונך.", fBody2, bBody2, p2Rect, sfCenter);
                curY += p2H + (int)(24 * scale);
            }

            // 5. Signature Image
            if (signatureImg != null)
            {
                int maxSigW = (int)Math.Min(cardW - 100, 600 * scale);
                int maxSigH = (int)Math.Min((cardY + cardH - curY - 35), 90 * scale);
                if (maxSigH > 35)
                {
                    int sigW = Math.Min(maxSigW, (int)(signatureImg.Width * ((float)maxSigH / signatureImg.Height)));
                    int sigH = Math.Min(maxSigH, (int)(signatureImg.Height * ((float)sigW / signatureImg.Width)));
                    int sigX = cardX + (cardW - sigW) / 2;
                    DrawFramedSignature(g, sigX, curY, sigW, sigH);
                }
            }

            // 6. Minimalist Laser Progress Bar
            int pbMargin = (int)(cardW * 0.08f);
            DrawLaserProgressBar(g, cardX + pbMargin, cardY + cardH - (int)(20 * scale), cardW - (pbMargin * 2), 3, (float)stageElapsedMs / INTRO_DURATION_MS);
        }

        // ==========================================
        // SCREEN 2: EXECUTIVE BRAND PRESENTATION (CLEAN & ACCURATE SERVICES)
        // ==========================================
        private void DrawScreen2_ExecutiveBrand(Graphics g, int w, int h, float scale)
        {
            int cardW = (int)Math.Min(w - 50, 1140 * scale);
            int cardH = (int)Math.Min(h - 110, 680 * scale);
            if (cardW < 500) cardW = w - 40;
            if (cardH < 420) cardH = h - 90;

            int cardX = (w - cardW) / 2;
            int cardY = (h - cardH) / 2;

            DrawExecutiveMonolithCard(g, new Rectangle(cardX, cardY, cardW, cardH));

            StringFormat sfCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = 0
            };

            int curY = cardY + (int)(28 * scale);

            // 1. Executive Crest / Monogram
            int crestSize = (int)(36 * scale);
            DrawExecutiveGoldCrest(g, cardX + (cardW - crestSize) / 2, curY, crestSize, crestSize);
            curY += crestSize + (int)(10 * scale);

            // 2. Brand Title - Secular One Bold
            float brandFontSize = Math.Max(22f, 36f * scale);
            using (Font fMainTitle = GetTitleFont(brandFontSize, FontStyle.Bold))
            using (SolidBrush bWhite = new SolidBrush(Color.FromArgb(255, 255, 255)))
            {
                int titleH = (int)(52 * scale);
                g.DrawString("שי גבעוני", fMainTitle, bWhite, new RectangleF(cardX, curY, cardW, titleH), sfCenter);
                curY += titleH + (int)(4 * scale);
            }

            // 3. Tagline: הטכנאים | 30 שנות מצוינות
            float tagFontSize = Math.Max(11f, 15f * scale);
            using (Font fSub = GetBodyFont(tagFontSize, FontStyle.Bold))
            using (SolidBrush bGold = new SolidBrush(Color.FromArgb(212, 175, 55)))
            {
                int tagH = (int)(28 * scale);
                g.DrawString("ה ט כ נ א י ם   •   30 שנות מצוינות ואיכות", fSub, bGold, new RectangleF(cardX, curY, cardW, tagH), sfCenter);
                curY += tagH + (int)(12 * scale);
            }

            // 4. Gold Hairline Divider
            int divMargin = (int)(cardW * 0.12f);
            DrawGoldHairline(g, cardX + divMargin, cardX + cardW - divMargin, curY);
            curY += (int)(20 * scale);

            // 5. 3 Accurate Architectural Service Columns (WITHOUT 'תיקון לוחות' OR 'מעבדת מומחים')
            int gap = (int)(12 * scale);
            int colPadding = (int)(24 * scale);
            int totalColsW = cardW - (colPadding * 2);
            int colW = (totalColsW - (gap * 2)) / 3;
            int colH = (int)(98 * scale);

            string[] headers = new string[] {
                "תיקון ומכירת מחשבים",
                "התקנת מערכות",
                "הקמת ותיקון רשתות"
            };
            string[] lines = new string[] {
                "מחשבים ניידים ונייחים\nמכירה ושדרוג חומרה",
                "התקנת מערכות הפעלה\nהתקנת תוכנות והגדרות",
                "הקמת תשתיות תקשורת\nתיקון והגדרת רשתות"
            };

            float hFontSize = Math.Max(10.5f, 13.5f * scale);
            float dFontSize = Math.Max(8.5f, 10f * scale);

            for (int i = 0; i < 3; i++)
            {
                int colX = cardX + colPadding + ((2 - i) * (colW + gap)); // RTL Order
                Rectangle colRect = new Rectangle(colX, curY, colW, colH);

                using (GraphicsPath colPath = RoundedRect(colRect, 10))
                using (SolidBrush colBg = new SolidBrush(Color.FromArgb(14, 20, 36)))
                using (Pen colBorder = new Pen(Color.FromArgb(32, 45, 68), 1f))
                {
                    g.FillPath(colBg, colPath);
                    g.DrawPath(colBorder, colPath);
                }

                using (Font fH = GetBodyFont(hFontSize, FontStyle.Bold))
                using (SolidBrush bH = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.DrawString(headers[i], fH, bH, new RectangleF(colX + 4, curY + (int)(12 * scale), colW - 8, 24 * scale), sfCenter);
                }

                using (Font fD = GetBodyFont(dFontSize, FontStyle.Regular))
                using (SolidBrush bD = new SolidBrush(Color.FromArgb(148, 163, 184)))
                {
                    g.DrawString(lines[i], fD, bD, new RectangleF(colX + 4, curY + (int)(40 * scale), colW - 8, 50 * scale), sfCenter);
                }
            }

            curY += colH + (int)(20 * scale);

            // 6. Signature Image (Centered & Proportionally Scaled)
            if (signatureImg != null)
            {
                int maxSigW = (int)Math.Min(cardW - 80, 640 * scale);
                int maxSigH = (int)Math.Min((cardY + cardH - curY - 35), 105 * scale);
                if (maxSigH > 35)
                {
                    int sigW = Math.Min(maxSigW, (int)(signatureImg.Width * ((float)maxSigH / signatureImg.Height)));
                    int sigH = Math.Min(maxSigH, (int)(signatureImg.Height * ((float)sigW / signatureImg.Width)));
                    int sigX = cardX + (cardW - sigW) / 2;
                    DrawFramedSignature(g, sigX, curY, sigW, sigH);
                }
            }

            // 7. Minimalist Laser Progress Bar
            int pbMargin = (int)(cardW * 0.08f);
            DrawLaserProgressBar(g, cardX + pbMargin, cardY + cardH - (int)(20 * scale), cardW - (pbMargin * 2), 3, (float)stageElapsedMs / MAIN_DURATION_MS);
        }

        // ==========================================
        // SOPHISTICATED DRAWING HELPERS
        // ==========================================
        private void DrawFramedSignature(Graphics g, int x, int y, int w, int h)
        {
            Rectangle frameRect = new Rectangle(x - 4, y - 4, w + 8, h + 8);
            using (GraphicsPath fp = RoundedRect(frameRect, 8))
            {
                using (SolidBrush sb = new SolidBrush(Color.FromArgb(18, 24, 42)))
                {
                    g.FillPath(sb, fp);
                }

                using (Pen p = new Pen(Color.FromArgb(60, 212, 175, 55), 1.2f))
                {
                    g.DrawPath(p, fp);
                }
            }

            g.DrawImage(signatureImg, new Rectangle(x, y, w, h));
        }

        private void DrawExecutiveMonolithCard(Graphics g, Rectangle rect)
        {
            using (GraphicsPath cardPath = RoundedRect(rect, 22))
            {
                using (LinearGradientBrush cardBg = new LinearGradientBrush(
                    new Point(rect.X, rect.Y), new Point(rect.Right, rect.Bottom),
                    Color.FromArgb(245, 11, 16, 29), Color.FromArgb(250, 7, 10, 20)))
                {
                    g.FillPath(cardBg, cardPath);
                }

                Rectangle topSheen = new Rectangle(rect.X, rect.Y, rect.Width, Math.Min(rect.Height / 3, 140));
                using (GraphicsPath sheenPath = RoundedRect(topSheen, 22))
                using (LinearGradientBrush sheenBrush = new LinearGradientBrush(
                    new Point(rect.X, rect.Y), new Point(rect.X, rect.Y + topSheen.Height),
                    Color.FromArgb(14, 255, 255, 255), Color.Transparent))
                {
                    g.FillPath(sheenBrush, sheenPath);
                }

                using (LinearGradientBrush borderGrad = new LinearGradientBrush(
                    new Point(rect.X, rect.Y), new Point(rect.Right, rect.Bottom),
                    Color.FromArgb(90, 212, 175, 55), Color.FromArgb(30, 148, 163, 184)))
                using (Pen borderPen = new Pen(borderGrad, 1.2f))
                {
                    g.DrawPath(borderPen, cardPath);
                }
            }
        }

        private void DrawExecutiveGoldCrest(Graphics g, int x, int y, int w, int h)
        {
            PointF[] diamond = new PointF[] {
                new PointF(x + w / 2f, y),
                new PointF(x + w, y + h / 2f),
                new PointF(x + w / 2f, y + h),
                new PointF(x, y + h / 2f)
            };

            using (Pen p = new Pen(Color.FromArgb(212, 175, 55), 1.5f))
            {
                g.DrawPolygon(p, diamond);
            }

            using (SolidBrush b = new SolidBrush(Color.FromArgb(212, 175, 55)))
            {
                g.FillEllipse(b, x + w / 2f - 3.5f, y + h / 2f - 3.5f, 7, 7);
            }
        }

        private void DrawGoldHairline(Graphics g, int x1, int x2, int y)
        {
            using (LinearGradientBrush lineGrad = new LinearGradientBrush(
                new Point(x1, y), new Point(x2, y),
                Color.Transparent, Color.FromArgb(212, 175, 55)))
            {
                ColorBlend cb = new ColorBlend(3);
                cb.Colors = new Color[] { Color.Transparent, Color.FromArgb(180, 212, 175, 55), Color.Transparent };
                cb.Positions = new float[] { 0f, 0.5f, 1f };
                lineGrad.InterpolationColors = cb;

                using (Pen p = new Pen(lineGrad, 1f))
                {
                    g.DrawLine(p, x1, y, x2, y);
                }
            }
        }

        private void DrawLaserProgressBar(Graphics g, int x, int y, int w, int h, float progress)
        {
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(20, 30, 48)))
            {
                g.FillRectangle(bg, x, y, w, h);
            }

            float clamped = Math.Max(0f, Math.Min(1f, progress));
            int fillW = (int)(w * clamped);
            if (fillW > 0)
            {
                using (LinearGradientBrush fill = new LinearGradientBrush(
                    new Point(x, y), new Point(x + w, y),
                    Color.FromArgb(180, 140, 40), Color.FromArgb(245, 210, 110)))
                {
                    g.FillRectangle(fill, x, y, fillW, h);
                }
            }
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length > 0)
            {
                string arg = args[0].ToLower().Trim();
                if (arg == "--install" || arg == "-i" || arg == "/install")
                {
                    try
                    {
                        using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                        {
                            rk.SetValue("ShayWelcomeScreen", "\"" + Application.ExecutablePath + "\"");
                        }
                        MessageBox.Show("מסך הפתיחה של שי גבעוני הוגדר בהצלחה להפעלה בעליית המחשב!", "התקנה הושלמה", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("שגיאה בהגדרה: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }
                else if (arg == "--uninstall" || arg == "-u" || arg == "/uninstall")
                {
                    try
                    {
                        using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                        {
                            rk.DeleteValue("ShayWelcomeScreen", false);
                        }
                        MessageBox.Show("מסך הפתיחה הוסר בהצלחה מעליית המחשב.", "הסרה הושלמה", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("שגיאה בהסרה: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SplashScreenForm());
        }
    }
}
