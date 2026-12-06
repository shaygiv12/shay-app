using System;
using System.IO;
using System.Net;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Automation;
using Microsoft.Win32;

[assembly: AssemblyTitle("SHAY APP - מנהל התקנות תוכנות")]
[assembly: AssemblyDescription("כלי להתקנה אוטומטית של תוכנות בסיס למחשב")]
[assembly: AssemblyProduct("SHAY APP")]
[assembly: AssemblyCompany("Shay Givoni")]
[assembly: AssemblyCopyright("© Shay Givoni")]
[assembly: AssemblyVersion("2.0.3.0")]
[assembly: AssemblyFileVersion("2.0.3.0")]

namespace ShayApp
{
    public class SoftwareItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string DownloadUrl { get; set; }
        public string SilentArgs { get; set; }
        public bool IsLocal { get; set; }
        public bool IsStoreApp { get; set; }
        public bool IsWingetApp { get; set; }
        public string WingetId { get; set; }
        public bool IsMsi { get; set; }
        public string StoreId { get; set; }
        public string LocalSubFolder { get; set; }
        public string DetectedFilePath { get; set; }
        public bool IsDiskImage { get; set; }
        public long DetectedFileSize { get; set; }
        public bool IsChecked { get; set; }
        public string[] DetectPaths { get; set; }       // program file(s) that prove the program is installed
        public string ShortcutName { get; set; }        // desktop icon name
        public string ShortcutKeyword { get; set; }     // an existing desktop icon containing this text counts as present
        public int InstallTimeoutSec { get; set; }      // max time to wait for the installer
        public int PostInstallWaitSec { get; set; }     // time to wait for the program file after the installer ends

        // UI controls
        public Panel CardPanel { get; set; }
        public CheckBox CheckBoxCtrl { get; set; }
        public PictureBox IconBox { get; set; }
        public Label TitleLabel { get; set; }
        public Label StatusBadge { get; set; }
        public RoundProgress MiniProgress { get; set; }
        public Label DetailLabel { get; set; }
    }

    public static class AppIcons
    {
        public static Image CreateChromeIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                RectangleF rect = new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f);
                using (SolidBrush red = new SolidBrush(Color.FromArgb(234, 67, 53)))
                using (SolidBrush yellow = new SolidBrush(Color.FromArgb(251, 188, 5)))
                using (SolidBrush green = new SolidBrush(Color.FromArgb(52, 168, 83)))
                {
                    g.FillPie(red, rect.X, rect.Y, rect.Width, rect.Height, 150, 120);
                    g.FillPie(yellow, rect.X, rect.Y, rect.Width, rect.Height, 270, 120);
                    g.FillPie(green, rect.X, rect.Y, rect.Width, rect.Height, 30, 120);
                }

                float ringR = s * 0.46f;
                float ringOffset = (s - ringR) / 2f;
                using (SolidBrush white = new SolidBrush(Color.White))
                {
                    g.FillEllipse(white, ringOffset, ringOffset, ringR, ringR);
                }

                float blueR = s * 0.36f;
                float blueOffset = (s - blueR) / 2f;
                using (SolidBrush blue = new SolidBrush(Color.FromArgb(66, 133, 244)))
                {
                    g.FillEllipse(blue, blueOffset, blueOffset, blueR, blueR);
                }
            }
            return bmp;
        }

        public static Image CreateAdobeIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (SolidBrush red = new SolidBrush(Color.FromArgb(235, 16, 38)))
                {
                    g.FillPath(red, path);
                }

                using (Pen p = new Pen(Color.White, s * 0.10f))
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    p.LineJoin = LineJoin.Round;

                    GraphicsPath ribbon = new GraphicsPath();
                    ribbon.AddBezier(s * 0.22f, s * 0.76f, s * 0.26f, s * 0.38f, s * 0.45f, s * 0.24f, s * 0.50f, s * 0.24f);
                    ribbon.AddBezier(s * 0.50f, s * 0.24f, s * 0.55f, s * 0.24f, s * 0.74f, s * 0.38f, s * 0.78f, s * 0.76f);
                    g.DrawPath(p, ribbon);

                    using (Pen p2 = new Pen(Color.White, s * 0.08f))
                    {
                        p2.StartCap = LineCap.Round;
                        p2.EndCap = LineCap.Round;
                        g.DrawBezier(p2, s * 0.32f, s * 0.58f, s * 0.42f, s * 0.74f, s * 0.58f, s * 0.74f, s * 0.68f, s * 0.58f);
                    }
                }
            }
            return bmp;
        }

        public static Image CreatePdfgearIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (LinearGradientBrush lgb = new LinearGradientBrush(new PointF(0, 0), new PointF(0, s), Color.FromArgb(245, 158, 11), Color.FromArgb(217, 119, 6)))
                {
                    g.FillPath(lgb, path);
                }

                using (GraphicsPath doc = new GraphicsPath())
                {
                    float left = s * 0.24f;
                    float top = s * 0.20f;
                    float right = s * 0.76f;
                    float bottom = s * 0.80f;
                    float fold = s * 0.16f;

                    doc.AddLine(left, top, right - fold, top);
                    doc.AddLine(right, top + fold, right, bottom);
                    doc.AddLine(right, bottom, left, bottom);
                    doc.CloseFigure();

                    using (SolidBrush white = new SolidBrush(Color.White))
                    {
                        g.FillPath(white, doc);
                    }

                    using (SolidBrush foldBrush = new SolidBrush(Color.FromArgb(254, 240, 138)))
                    {
                        g.FillPolygon(foldBrush, new PointF[] {
                            new PointF(right - fold, top),
                            new PointF(right, top + fold),
                            new PointF(right - fold, top + fold)
                        });
                    }
                }

                using (SolidBrush orangeDark = new SolidBrush(Color.FromArgb(217, 119, 6)))
                using (Font f = new Font("Arial", s * 0.18f, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("PDF", f, orangeDark, new RectangleF(s * 0.15f, s * 0.44f, s * 0.70f, s * 0.32f), sf);
                }
            }
            return bmp;
        }

        public static Image CreateWinrarIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                Color[] bookColors = new Color[] {
                    Color.FromArgb(37, 99, 235),
                    Color.FromArgb(22, 163, 74),
                    Color.FromArgb(147, 51, 234)
                };

                float bookW = s * 0.74f;
                float bookH = s * 0.20f;
                float startX = s * 0.13f;

                for (int i = 0; i < 3; i++)
                {
                    float startY = s * 0.16f + (i * (bookH + s * 0.04f));
                    using (GraphicsPath bp = RoundedRect(new RectangleF(startX, startY, bookW, bookH), s * 0.05f))
                    using (SolidBrush bb = new SolidBrush(bookColors[i]))
                    {
                        g.FillPath(bb, bp);
                    }
                    using (SolidBrush pageB = new SolidBrush(Color.FromArgb(243, 244, 246)))
                    {
                        g.FillRectangle(pageB, startX + bookW - s * 0.08f, startY + s * 0.03f, s * 0.05f, bookH - s * 0.06f);
                    }
                }

                float beltW = s * 0.18f;
                float beltX = s * 0.36f;
                using (SolidBrush beltB = new SolidBrush(Color.FromArgb(67, 56, 202)))
                {
                    g.FillRectangle(beltB, beltX, s * 0.12f, beltW, s * 0.76f);
                }
                using (Pen bp = new Pen(Color.FromArgb(234, 179, 8), s * 0.05f))
                {
                    g.DrawRectangle(bp, beltX - s * 0.02f, s * 0.42f, beltW + s * 0.04f, s * 0.16f);
                }
            }
            return bmp;
        }

        public static Image CreateZoomIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.24f))
                using (SolidBrush blue = new SolidBrush(Color.FromArgb(45, 140, 255)))
                {
                    g.FillPath(blue, path);
                }

                using (SolidBrush white = new SolidBrush(Color.White))
                {
                    using (GraphicsPath body = RoundedRect(new RectangleF(s * 0.22f, s * 0.33f, s * 0.36f, s * 0.34f), s * 0.06f))
                    {
                        g.FillPath(white, body);
                    }

                    PointF[] lens = new PointF[] {
                        new PointF(s * 0.58f, s * 0.42f),
                        new PointF(s * 0.78f, s * 0.30f),
                        new PointF(s * 0.78f, s * 0.70f),
                        new PointF(s * 0.58f, s * 0.58f)
                    };
                    g.FillPolygon(white, lens);
                }
            }
            return bmp;
        }

        public static Image CreateAnyDeskIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (SolidBrush dark = new SolidBrush(Color.FromArgb(15, 23, 42)))
                {
                    g.FillPath(dark, path);
                }

                PointF[] r1 = new PointF[] {
                    new PointF(s * 0.40f, s * 0.26f),
                    new PointF(s * 0.56f, s * 0.44f),
                    new PointF(s * 0.40f, s * 0.62f),
                    new PointF(s * 0.24f, s * 0.44f)
                };
                using (SolidBrush red = new SolidBrush(Color.FromArgb(239, 68, 68)))
                {
                    g.FillPolygon(red, r1);
                }

                PointF[] r2 = new PointF[] {
                    new PointF(s * 0.58f, s * 0.38f),
                    new PointF(s * 0.74f, s * 0.56f),
                    new PointF(s * 0.58f, s * 0.74f),
                    new PointF(s * 0.42f, s * 0.56f)
                };
                using (SolidBrush redLight = new SolidBrush(Color.FromArgb(248, 113, 113)))
                {
                    g.FillPolygon(redLight, r2);
                }
            }
            return bmp;
        }

        public static Image CreateAvgIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 41, 59)))
                {
                    g.FillPath(bg, path);
                }

                float tileW = s * 0.25f;
                float gap = s * 0.06f;
                float cx = s * 0.50f;
                float cy = s * 0.50f;

                using (SolidBrush red = new SolidBrush(Color.FromArgb(239, 68, 68)))
                using (SolidBrush green = new SolidBrush(Color.FromArgb(34, 197, 94)))
                using (SolidBrush yellow = new SolidBrush(Color.FromArgb(234, 179, 8)))
                using (SolidBrush blue = new SolidBrush(Color.FromArgb(59, 130, 246)))
                {
                    g.FillRectangle(yellow, cx - gap / 2 - tileW, cy - gap / 2 - tileW, tileW, tileW);
                    g.FillRectangle(red, cx + gap / 2, cy - gap / 2 - tileW, tileW, tileW);
                    g.FillRectangle(green, cx - gap / 2 - tileW, cy + gap / 2, tileW, tileW);
                    g.FillRectangle(blue, cx + gap / 2, cy + gap / 2, tileW, tileW);
                }
            }
            return bmp;
        }

        public static Image CreateWhatsappIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (SolidBrush green = new SolidBrush(Color.FromArgb(37, 211, 102)))
                {
                    g.FillEllipse(green, s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f);
                }

                using (SolidBrush white = new SolidBrush(Color.White))
                {
                    using (Pen p = new Pen(Color.White, s * 0.12f))
                    {
                        p.StartCap = LineCap.Round;
                        p.EndCap = LineCap.Round;
                        g.DrawArc(p, s * 0.28f, s * 0.28f, s * 0.44f, s * 0.44f, 135, 90);
                    }
                    g.FillEllipse(white, s * 0.27f, s * 0.45f, s * 0.16f, s * 0.16f);
                    g.FillEllipse(white, s * 0.45f, s * 0.27f, s * 0.16f, s * 0.16f);
                }
            }
            return bmp;
        }

        public static Image CreateOfficeIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (LinearGradientBrush lgb = new LinearGradientBrush(new PointF(0, 0), new PointF(0, s), Color.FromArgb(235, 60, 0), Color.FromArgb(200, 30, 0)))
                {
                    g.FillPath(lgb, path);
                }

                using (SolidBrush white = new SolidBrush(Color.White))
                using (Font f = new Font("Segoe UI", s * 0.42f, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("O", f, white, new RectangleF(0, s * 0.02f, s, s), sf);
                }
            }
            return bmp;
        }

        public static Image CreateCrystalDiskInfoIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (LinearGradientBrush lgb = new LinearGradientBrush(new PointF(0, 0), new PointF(0, s), Color.FromArgb(2, 132, 199), Color.FromArgb(14, 116, 144)))
                {
                    g.FillPath(lgb, path);
                }

                RectangleF hddRect = new RectangleF(s * 0.20f, s * 0.16f, s * 0.60f, s * 0.68f);
                using (GraphicsPath hddPath = RoundedRect(hddRect, s * 0.08f))
                using (SolidBrush hddBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (Pen hddPen = new Pen(Color.FromArgb(15, 23, 42), s * 0.03f))
                {
                    g.FillPath(hddBrush, hddPath);
                    g.DrawPath(hddPen, hddPath);
                }

                using (SolidBrush darkCircle = new SolidBrush(Color.FromArgb(51, 65, 85)))
                {
                    g.FillEllipse(darkCircle, s * 0.32f, s * 0.24f, s * 0.36f, s * 0.36f);
                }
                using (SolidBrush innerCircle = new SolidBrush(Color.FromArgb(248, 250, 252)))
                {
                    g.FillEllipse(innerCircle, s * 0.44f, s * 0.36f, s * 0.12f, s * 0.12f);
                }

                PointF[] pulse = new PointF[] {
                    new PointF(s * 0.24f, s * 0.67f),
                    new PointF(s * 0.38f, s * 0.67f),
                    new PointF(s * 0.45f, s * 0.54f),
                    new PointF(s * 0.52f, s * 0.76f),
                    new PointF(s * 0.58f, s * 0.63f),
                    new PointF(s * 0.64f, s * 0.67f),
                    new PointF(s * 0.76f, s * 0.67f)
                };
                using (Pen pulsePen = new Pen(Color.FromArgb(16, 185, 129), s * 0.065f))
                {
                    pulsePen.StartCap = LineCap.Round;
                    pulsePen.EndCap = LineCap.Round;
                    pulsePen.LineJoin = LineJoin.Round;
                    g.DrawLines(pulsePen, pulse);
                }
            }
            return bmp;
        }

        public static Image CreateHWInfoIcon(int size = 44)
        {
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                float s = size;

                using (GraphicsPath path = RoundedRect(new RectangleF(s * 0.04f, s * 0.04f, s * 0.92f, s * 0.92f), s * 0.22f))
                using (LinearGradientBrush lgb = new LinearGradientBrush(new PointF(0, 0), new PointF(0, s), Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59)))
                {
                    g.FillPath(lgb, path);
                }

                RectangleF chipRect = new RectangleF(s * 0.20f, s * 0.20f, s * 0.60f, s * 0.60f);
                using (GraphicsPath chipPath = RoundedRect(chipRect, s * 0.10f))
                using (LinearGradientBrush chipBrush = new LinearGradientBrush(chipRect, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), 45f))
                {
                    g.FillPath(chipBrush, chipPath);
                    using (Pen borderPen = new Pen(Color.FromArgb(96, 165, 250), s * 0.04f))
                    {
                        g.DrawPath(borderPen, chipPath);
                    }
                }

                using (SolidBrush pinBrush = new SolidBrush(Color.FromArgb(245, 158, 11)))
                {
                    float[] pinOffsets = new float[] { 0.28f, 0.42f, 0.56f, 0.70f };
                    foreach (float ox in pinOffsets)
                    {
                        g.FillRectangle(pinBrush, s * ox, s * 0.12f, s * 0.05f, s * 0.07f);
                        g.FillRectangle(pinBrush, s * ox, s * 0.81f, s * 0.05f, s * 0.07f);
                    }
                }

                using (Font font = new Font("Segoe UI", s * 0.26f, FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("HW", font, textBrush, chipRect, sf);
                }
            }
            return bmp;
        }

        public static Image GetAppIcon(string id, int size = 44)
        {
            switch (id.ToLower())
            {
                case "chrome": return CreateChromeIcon(size);
                case "reader": return CreateAdobeIcon(size);
                case "pdfgear": return CreatePdfgearIcon(size);
                case "winrar": return CreateWinrarIcon(size);
                case "zoom": return CreateZoomIcon(size);
                case "anydesk": return CreateAnyDeskIcon(size);
                case "avg": return CreateAvgIcon(size);
                case "crystaldiskinfo": return CreateCrystalDiskInfoIcon(size);
                case "hwinfo": return CreateHWInfoIcon(size);
                case "whatsapp": return CreateWhatsappIcon(size);
                case "office":
                case "office_hb":
                case "office_en": return CreateOfficeIcon(size);
                default: return CreateChromeIcon(size);
            }
        }

        private static GraphicsPath RoundedRect(RectangleF bounds, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class MainForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);
        private const uint MOUSEEVENTF_LEFTDOWN = 0x02;
        private const uint MOUSEEVENTF_LEFTUP = 0x04;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        private static string RunPowerShellEncoded(string script)
        {
            try
            {
                byte[] bytes = System.Text.Encoding.Unicode.GetBytes(script);
                string b64 = Convert.ToBase64String(bytes);

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "powershell.exe";
                psi.Arguments = "-NoProfile -ExecutionPolicy Bypass -EncodedCommand " + b64;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = false;
                psi.CreateNoWindow = true;

                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit();
                    return output;
                }
            }
            catch (Exception ex)
            {
                return "ERROR:" + ex.Message;
            }
        }

        private string GetOrExtractWhatsappIcon()
        {
            try
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ShayApp");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string icoPath = Path.Combine(dir, "whatsapp.ico");
                if (!File.Exists(icoPath) || new FileInfo(icoPath).Length == 0)
                {
                    using (Bitmap bmp = (Bitmap)AppIcons.CreateWhatsappIcon(64))
                    {
                        IntPtr hIcon = bmp.GetHicon();
                        try
                        {
                            using (Icon icon = Icon.FromHandle(hIcon))
                            using (FileStream fs = new FileStream(icoPath, FileMode.Create))
                            {
                                icon.Save(fs);
                            }
                        }
                        finally
                        {
                            DestroyIcon(hIcon);
                        }
                    }
                }
                return icoPath;
            }
            catch
            {
                return "";
            }
        }

        private List<SoftwareItem> softwareList;
        private Button btnStart;
        private Button btnSelectAll;
        private Button btnDeselectAll;
        private Button btnUpdate;
        private Button btnDisableUac;
        private Button btnOpenOffice;
        private Button btnCleanTemp;
        private Button btnRefresh;
        private Button btnToggleLog;
        private RoundProgress overallProgress;
        private Label lblOverallStatus;
        private Label lblCountBadge;
        private Label lblTempPathInfo;
        private PictureBox picSignature;
        private Panel footerSignaturePanel;
        private TextBox txtLog;
        private Panel listContainer;
        private Panel logPanel;
        private bool isInstalling = false;
        private string tempDownloadDir;
        private FileSystemWatcher officeWatcher;

        public MainForm()
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch { }

            tempDownloadDir = Path.Combine(Path.GetTempPath(), "ShayApp_Installers");
            try
            {
                if (!Directory.Exists(tempDownloadDir))
                {
                    Directory.CreateDirectory(tempDownloadDir);
                }
            }
            catch { }

            EnsureOfficeDirectory();
            InitializeData();
            InitializeComponent();
            LoadSignatureImage();

            this.Load += (s, e) => {
                SetupOfficeWatcher();
                CheckLocalOfficeFiles();
                LayoutCards();
                PositionSignature();
                // Mark programs that are already installed on this computer
                Task.Run(() => {
                    foreach (var it in softwareList)
                    {
                        if (it.IsLocal || it.IsStoreApp) continue;
                        if (IsAlreadyInstalled(it)) StatusOk(it, "✅ כבר מותקן");
                    }
                });
                // Check GitHub for a newer version (silent)
                Task.Run(() => { Thread.Sleep(1500); CheckForUpdates(false); });
            };

            this.Resize += (s, e) => {
                LayoutCards();
                PositionSignature();
            };
        }

        public void SafeInvoke(Action action)
        {
            if (this.IsDisposed) return;
            try
            {
                if (!this.IsHandleCreated)
                {
                    action();
                }
                else if (this.InvokeRequired)
                {
                    this.BeginInvoke(action);
                }
                else
                {
                    action();
                }
            }
            catch { }
        }

        private void EnsureOfficeDirectory()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string officeDir = Path.Combine(appDir, "Office");
                if (!Directory.Exists(officeDir))
                {
                    Directory.CreateDirectory(officeDir);
                }
            }
            catch { }
        }

        private void SetupOfficeWatcher()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] watchDirs = new string[] { Path.Combine(appDir, "OFFICE_2019"), Path.Combine(appDir, "Office") };

                foreach (var dir in watchDirs)
                {
                    if (Directory.Exists(dir))
                    {
                        officeWatcher = new FileSystemWatcher(dir);
                        officeWatcher.IncludeSubdirectories = true;
                        officeWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
                        officeWatcher.Created += (s, e) => SafeInvoke(CheckLocalOfficeFiles);
                        officeWatcher.Deleted += (s, e) => SafeInvoke(CheckLocalOfficeFiles);
                        officeWatcher.Renamed += (s, e) => SafeInvoke(CheckLocalOfficeFiles);
                        officeWatcher.Changed += (s, e) => SafeInvoke(CheckLocalOfficeFiles);
                        officeWatcher.EnableRaisingEvents = true;
                        break;
                    }
                }
            }
            catch { }
        }

        private void InitializeData()
        {
            softwareList = new List<SoftwareItem>
            {
                new SoftwareItem
                {
                    Id = "chrome",
                    Name = "Google Chrome",
                    Description = "דפדפן האינטרנט המוביל - הורדה מהשרת הרשמי של Google והתקנה שקטה",
                    Category = "דפדפן אינטרנט",
                    DownloadUrl = "https://dl.google.com/chrome/install/latest/chrome_installer.exe",
                    SilentArgs = "/silent /install",
                    WingetId = "Google.Chrome",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\Google\Chrome\Application\chrome.exe",
                        @"%ProgramFiles(x86)%\Google\Chrome\Application\chrome.exe",
                        @"%LOCALAPPDATA%\Google\Chrome\Application\chrome.exe" },
                    ShortcutName = "Google Chrome", ShortcutKeyword = "Chrome",
                    InstallTimeoutSec = 600,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "reader",
                    Name = "Adobe Acrobat Reader",
                    Description = "צפייה, הדפסה וחתימה על קובצי PDF - הגרסה העדכנית ביותר מהשרת הרשמי של Adobe",
                    Category = "מסמכים ו-PDF",
                    DownloadUrl = "https://ardownload2.adobe.com/pub/adobe/acrobat/win/AcrobatDC/2600322110/AcroRdrDCx642600322110_MUI.exe",
                    SilentArgs = "/sAll /rs /msi /norestart EULA_ACCEPT=YES",
                    WingetId = "Adobe.Acrobat.Reader.64-bit",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\Adobe\Acrobat DC\Acrobat\Acrobat.exe",
                        @"%ProgramFiles(x86)%\Adobe\Acrobat DC\Acrobat\Acrobat.exe",
                        @"%ProgramFiles(x86)%\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe",
                        @"%ProgramFiles%\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe" },
                    ShortcutName = "Adobe Acrobat", ShortcutKeyword = "Acrobat",
                    InstallTimeoutSec = 1200,
                    PostInstallWaitSec = 90,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "pdfgear",
                    Name = "PDFgear",
                    Description = "עריכה, המרה, חתימה וצפייה במסמכי PDF - חינמית לגמרי",
                    Category = "מסמכים ו-PDF",
                    DownloadUrl = "https://downloadfiles.pdfgear.com/releases/windows/pdfgear_setup_v3.0.1.exe",
                    SilentArgs = "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP-",
                    WingetId = "PDFgear.PDFgear",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\PDFgear\pdfgear.exe",
                        @"%ProgramFiles(x86)%\PDFgear\pdfgear.exe" },
                    ShortcutName = "PDFgear", ShortcutKeyword = "PDFgear",
                    InstallTimeoutSec = 600,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "winrar",
                    Name = "WinRAR x64",
                    Description = "פתיחה ודחיסה של קבצי ZIP / RAR / 7Z - הגרסה העדכנית ביותר",
                    Category = "כלי מערכת ודחיסה",
                    DownloadUrl = "https://www.rarlab.com/rar/winrar-x64-723.exe",
                    SilentArgs = "/s",
                    WingetId = "RARLab.WinRAR",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\WinRAR\WinRAR.exe",
                        @"%ProgramFiles(x86)%\WinRAR\WinRAR.exe" },
                    ShortcutName = "WinRAR", ShortcutKeyword = "WinRAR",
                    InstallTimeoutSec = 300,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "zoom",
                    Name = "Zoom Workplace",
                    Description = "פגישות וידאו ושיחות ועידה - התקנה שקטה",
                    Category = "תקשורת ופגישות",
                    DownloadUrl = "https://zoom.us/client/latest/ZoomInstallerFull.msi",
                    SilentArgs = "/qn /norestart ZoomAutoUpdate=1",
                    IsMsi = true,
                    WingetId = "Zoom.Zoom",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\Zoom\bin\Zoom.exe",
                        @"%ProgramFiles(x86)%\Zoom\bin\Zoom.exe",
                        @"%APPDATA%\Zoom\bin\Zoom.exe" },
                    ShortcutName = "Zoom", ShortcutKeyword = "Zoom",
                    InstallTimeoutSec = 600,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "anydesk",
                    Name = "AnyDesk",
                    Description = "שליטה ותמיכה מרחוק - מהירה ומאובטחת",
                    Category = "שליטה ותמיכה מרחוק",
                    DownloadUrl = "https://download.anydesk.com/AnyDesk.exe",
                    SilentArgs = "--install \"C:\\Program Files (x86)\\AnyDesk\" --start-with-win --silent --create-shortcuts --create-desktop-icon",
                    WingetId = "AnyDesk.AnyDesk",
                    DetectPaths = new string[] {
                        @"%ProgramFiles(x86)%\AnyDesk\AnyDesk.exe",
                        @"%ProgramFiles%\AnyDesk\AnyDesk.exe" },
                    ShortcutName = "AnyDesk", ShortcutKeyword = "AnyDesk",
                    InstallTimeoutSec = 300,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "avg",
                    Name = "AVG AntiVirus Free",
                    Description = "אנטי-וירוס חינמי עם הגנה בזמן אמת",
                    Category = "אבטחה והגנה",
                    DownloadUrl = "https://bits.avcdn.net/productfamily_ANTIVIRUS/insttype_FREE/platform_WIN_AVG/installertype_ONLINE/build_RELEASE/cookie_mmm_bav_998_999_000_m:dlid_FREEGSR-FAD?alt=en-us",
                    SilentArgs = "/silent",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\AVG\Antivirus\AVGUI.exe",
                        @"%ProgramFiles(x86)%\AVG\Antivirus\AVGUI.exe" },
                    ShortcutName = "AVG AntiVirus", ShortcutKeyword = "AVG",
                    InstallTimeoutSec = 1200,
                    PostInstallWaitSec = 300,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "crystaldiskinfo",
                    Name = "CrystalDiskInfo",
                    Description = "בריאות הכוננים: טמפרטורה, שעות עבודה ונתוני S.M.A.R.T ל-SSD ו-HDD",
                    Category = "כלי אבחון ובריאות דיסק",
                    DownloadUrl = "https://sourceforge.net/projects/crystaldiskinfo/files/9.9.5/CrystalDiskInfo9_9_5.exe/download",
                    SilentArgs = "/VERYSILENT /NORESTART /SUPPRESSMSGBOXES /SP-",
                    IsWingetApp = true,
                    WingetId = "CrystalDewWorld.CrystalDiskInfo",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\CrystalDiskInfo\DiskInfo64.exe",
                        @"%ProgramFiles%\CrystalDiskInfo\DiskInfo32.exe",
                        @"%ProgramFiles(x86)%\CrystalDiskInfo\DiskInfo32.exe" },
                    ShortcutName = "CrystalDiskInfo", ShortcutKeyword = "CrystalDiskInfo",
                    InstallTimeoutSec = 300,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "hwinfo",
                    Name = "HWiNFO64",
                    Description = "ניטור חומרה מתקדם: טמפרטורות, מעבד, כרטיס מסך ושאר הרכיבים",
                    Category = "כלי אבחון ובריאות דיסק",
                    DownloadUrl = "https://www.sac.sk/download/utildiag/hwi_860x.exe",
                    SilentArgs = "/VERYSILENT /NORESTART /SUPPRESSMSGBOXES /SP-",
                    WingetId = "REALiX.HWiNFO",
                    DetectPaths = new string[] {
                        @"%ProgramFiles%\HWiNFO64\HWiNFO64.EXE",
                        @"%ProgramFiles(x86)%\HWiNFO64\HWiNFO64.EXE",
                        @"%ProgramFiles%\HWiNFO\HWiNFO64.EXE" },
                    ShortcutName = "HWiNFO64", ShortcutKeyword = "HWiNFO",
                    InstallTimeoutSec = 300,
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "whatsapp",
                    Name = "WhatsApp Desktop",
                    Description = "התקנה שקטה מ-Microsoft Store (Winget) + אייקון על שולחן העבודה",
                    Category = "תקשורת והודעות",
                    DownloadUrl = "",
                    IsStoreApp = true,
                    StoreId = "9NKSQGP7F2NH",
                    ShortcutName = "WhatsApp", ShortcutKeyword = "WhatsApp",
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "office_hb",
                    Name = "Microsoft Office 2019 (עברית)",
                    Description = "התקנה מקומית בעברית מתוך תיקיית OFFICE_2019 (קובץ HB)",
                    Category = "חבילת משרד ועבודה",
                    DownloadUrl = "",
                    SilentArgs = "",
                    IsLocal = true,
                    LocalSubFolder = "OFFICE_2019",
                    IsChecked = true
                },
                new SoftwareItem
                {
                    Id = "office_en",
                    Name = "Microsoft Office 2019 (English)",
                    Description = "Local installation in English from OFFICE_2019 folder (EN file)",
                    Category = "חבילת משרד ועבודה",
                    DownloadUrl = "",
                    SilentArgs = "",
                    IsLocal = true,
                    LocalSubFolder = "OFFICE_2019",
                    IsChecked = false
                }
            };
        }

        private void InitializeComponent()
        {
            this.Text = "SHAY APP - מנהל התקנות אוטומטי למחשב";

            // Dynamic adaptive window size matching any screen resolution (laptops & desktops)
            Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
            int desiredWidth = Math.Min(1020, Math.Max(800, workingArea.Width - 30));
            int desiredHeight = Math.Min(980, Math.Max(580, workingArea.Height - 30));

            this.Size = new Size(desiredWidth, desiredHeight);
            this.MinimumSize = new Size(780, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.ForeColor = Color.FromArgb(15, 23, 42);

            // 1. Header Panel
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 72;
            headerPanel.BackColor = Color.FromArgb(15, 23, 42);
            headerPanel.Padding = new Padding(20, 8, 20, 8);
            typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(headerPanel, true, null);
            headerPanel.Paint += (s, e) => {
                Rectangle hr = headerPanel.ClientRectangle;
                if (hr.Width <= 0 || hr.Height <= 0) return;
                using (LinearGradientBrush lgb = new LinearGradientBrush(hr, Color.FromArgb(30, 64, 175), Color.FromArgb(15, 23, 42), LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(lgb, hr);
                }
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(16, 185, 129)))
                {
                    e.Graphics.FillRectangle(accent, 0, hr.Height - 3, hr.Width, 3);
                }
            };
            headerPanel.Resize += (s, e) => headerPanel.Invalidate();

            Label lblTitle = new Label();
            lblTitle.Text = "SHAY APP - התקנת תוכנות אוטומטית ⚡";
            lblTitle.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.RightToLeft = RightToLeft.Yes;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(600, 26);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
            lblTitle.Location = new Point(headerPanel.ClientSize.Width - 620, 8);
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Label lblSubtitle = new Label();
            lblSubtitle.Text = "הורדה והתקנה שקטה של הגרסאות העדכניות + Office מקומי + אייקונים על שולחן העבודה";
            lblSubtitle.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(191, 219, 254);
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.RightToLeft = RightToLeft.Yes;
            lblSubtitle.AutoSize = false;
            lblSubtitle.Size = new Size(600, 20);
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
            lblSubtitle.Location = new Point(headerPanel.ClientSize.Width - 620, 38);
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Label lblVersion = new Label();
            lblVersion.Text = "v" + AppVersion + " Pro";
            lblVersion.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblVersion.ForeColor = Color.FromArgb(110, 231, 183);
            lblVersion.BackColor = Color.Transparent;
            lblVersion.Padding = new Padding(6, 3, 6, 3);
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(20, 22);
            lblVersion.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblVersion);

            // 2. Action Bar Panel
            Panel actionBar = new Panel();
            actionBar.Dock = DockStyle.Top;
            actionBar.Height = 44;
            actionBar.BackColor = Color.White;
            actionBar.Padding = new Padding(12, 5, 12, 5);
            actionBar.Paint += (s, e) => {
                using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawLine(p, 0, actionBar.Height - 1, actionBar.Width, actionBar.Height - 1);
                }
            };

            btnSelectAll = CreateSecondaryButton("✓ בחר הכל", 90);
            btnSelectAll.Click += (s, e) => SetAllChecked(true);

            btnDeselectAll = CreateSecondaryButton("✗ נקה הכל", 90);
            btnDeselectAll.Click += (s, e) => SetAllChecked(false);

            btnOpenOffice = CreateSecondaryButton("📁 תיקיית Office", 125);
            btnOpenOffice.BackColor = Color.FromArgb(238, 242, 255);
            btnOpenOffice.ForeColor = Color.FromArgb(67, 56, 202);
            btnOpenOffice.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnOpenOffice.Click += (s, e) => OpenOfficeFolder();

            btnCleanTemp = CreateSecondaryButton("🧹 נקה TEMP", 115);
            btnCleanTemp.BackColor = Color.FromArgb(254, 242, 242);
            btnCleanTemp.ForeColor = Color.FromArgb(185, 28, 28);
            btnCleanTemp.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnCleanTemp.Click += (s, e) => CleanTempFolder();

            btnRefresh = CreateSecondaryButton("🔄 רענן", 90);
            btnRefresh.Click += (s, e) => {
                CheckLocalOfficeFiles();
                LogMessage("בוצע רענון קבצים מקומיים.");
            };

            btnToggleLog = CreateSecondaryButton("📋 יומן", 90);
            btnToggleLog.Click += (s, e) => {
                logPanel.Visible = !logPanel.Visible;
                btnToggleLog.Text = logPanel.Visible ? "📋 הסתר" : "📋 יומן";
            };

            btnUpdate = CreateSecondaryButton("⬆️ בדוק עדכון", 115);
            btnUpdate.BackColor = Color.FromArgb(236, 253, 245);
            btnUpdate.ForeColor = Color.FromArgb(4, 120, 87);
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(167, 243, 208);
            btnUpdate.Click += (s, e) => Task.Run(() => CheckForUpdates(true));

            btnDisableUac = CreateSecondaryButton("🛡️ בקרת UAC ל-0", 135);
            btnDisableUac.BackColor = Color.FromArgb(254, 243, 199);
            btnDisableUac.ForeColor = Color.FromArgb(180, 83, 9);
            btnDisableUac.FlatAppearance.BorderColor = Color.FromArgb(253, 230, 138);
            btnDisableUac.Click += (s, e) => SetUacToZero();

            actionBar.Resize += (s, e) => {
                int curX = actionBar.ClientSize.Width - 12;

                Button[] btns = new Button[] { btnSelectAll, btnDeselectAll, btnDisableUac, btnOpenOffice, btnCleanTemp, btnRefresh, btnToggleLog, btnUpdate };
                foreach (var b in btns)
                {
                    curX -= b.Width;
                    b.Location = new Point(curX, 7);
                    curX -= 6;
                }
            };

            actionBar.Controls.Add(btnSelectAll);
            actionBar.Controls.Add(btnDeselectAll);
            actionBar.Controls.Add(btnDisableUac);
            actionBar.Controls.Add(btnOpenOffice);
            actionBar.Controls.Add(btnCleanTemp);
            actionBar.Controls.Add(btnRefresh);
            actionBar.Controls.Add(btnToggleLog);
            actionBar.Controls.Add(btnUpdate);

            // 3. Signature Footer Panel
            footerSignaturePanel = new Panel();
            footerSignaturePanel.Dock = DockStyle.Bottom;
            footerSignaturePanel.Height = 100;
            footerSignaturePanel.BackColor = Color.FromArgb(248, 250, 252);
            footerSignaturePanel.Padding = new Padding(6);
            footerSignaturePanel.Paint += (s, e) => {
                using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, footerSignaturePanel.Width, 0);
                }
            };

            picSignature = new PictureBox();
            picSignature.SizeMode = PictureBoxSizeMode.Zoom;
            picSignature.Size = new Size(680, 88);
            picSignature.BackColor = Color.Transparent;
            footerSignaturePanel.Controls.Add(picSignature);

            // 4. Main Control Panel
            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 82;
            bottomPanel.BackColor = Color.White;
            bottomPanel.Padding = new Padding(16, 8, 16, 8);
            bottomPanel.Paint += (s, e) => {
                using (Pen p = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, bottomPanel.Width, 0);
                }
            };

            btnStart = new RoundButton();
            btnStart.Text = "🚀 התחל התקנה";
            btnStart.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            btnStart.BackColor = Color.FromArgb(16, 185, 129);
            btnStart.ForeColor = Color.White;
            btnStart.Size = new Size(190, 50);
            btnStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += async (s, e) => await StartInstallationProcess();

            lblCountBadge = new Label();
            lblCountBadge.Text = string.Format("{0} נבחרו", softwareList.Count);
            lblCountBadge.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblCountBadge.ForeColor = Color.FromArgb(14, 116, 144);
            lblCountBadge.BackColor = Color.FromArgb(207, 250, 254);
            lblCountBadge.Padding = new Padding(6, 2, 6, 2);
            lblCountBadge.AutoSize = true;
            lblCountBadge.RightToLeft = RightToLeft.Yes;
            lblCountBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            lblOverallStatus = new Label();
            lblOverallStatus.Text = "מוכן להתקנה. סמן תוכנות ולחץ על 'התחל התקנה'.";
            lblOverallStatus.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblOverallStatus.ForeColor = Color.FromArgb(30, 41, 59);
            lblOverallStatus.AutoSize = false;
            lblOverallStatus.RightToLeft = RightToLeft.Yes;
            lblOverallStatus.Size = new Size(480, 20);
            lblOverallStatus.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
            lblOverallStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            overallProgress = new RoundProgress();
            overallProgress.Value = 0;
            overallProgress.Height = 16;
            overallProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblTempPathInfo = new Label();
            lblTempPathInfo.Text = "📁 נתיב הורדה זמני: " + tempDownloadDir;
            lblTempPathInfo.Font = new Font("Segoe UI", 8f, FontStyle.Regular);
            lblTempPathInfo.ForeColor = Color.FromArgb(100, 116, 139);
            lblTempPathInfo.AutoSize = false;
            lblTempPathInfo.RightToLeft = RightToLeft.Yes;
            lblTempPathInfo.Size = new Size(580, 16);
            lblTempPathInfo.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
            lblTempPathInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            bottomPanel.Resize += (s, e) => {
                int bw = bottomPanel.ClientSize.Width;
                btnStart.Location = new Point(bw - 208, 14);

                lblCountBadge.Location = new Point(bw - 220 - lblCountBadge.Width, 10);
                lblOverallStatus.Location = new Point(bw - 220 - lblCountBadge.Width - 490, 10);
                overallProgress.Location = new Point(20, 34);
                overallProgress.Width = bw - 240;
                lblTempPathInfo.Location = new Point(bw - 240 - 580, 56);
                if (lblTempPathInfo.Location.X < 20) lblTempPathInfo.Location = new Point(20, 56);
            };

            bottomPanel.Controls.Add(btnStart);
            bottomPanel.Controls.Add(lblCountBadge);
            bottomPanel.Controls.Add(lblOverallStatus);
            bottomPanel.Controls.Add(overallProgress);
            bottomPanel.Controls.Add(lblTempPathInfo);

            // 5. Log Panel
            logPanel = new Panel();
            logPanel.Dock = DockStyle.Bottom;
            logPanel.Height = 120;
            logPanel.BackColor = Color.FromArgb(15, 23, 42);
            logPanel.Padding = new Padding(10);
            logPanel.Visible = false;

            txtLog = new TextBox();
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Dock = DockStyle.Fill;
            txtLog.BackColor = Color.FromArgb(15, 23, 42);
            txtLog.ForeColor = Color.FromArgb(226, 232, 240);
            txtLog.Font = new Font("Consolas", 9f);
            txtLog.BorderStyle = BorderStyle.None;
            logPanel.Controls.Add(txtLog);

            // 6. Middle Container for Cards
            listContainer = new Panel();
            listContainer.Dock = DockStyle.Fill;
            listContainer.AutoScroll = true;
            listContainer.Padding = new Padding(10, 4, 10, 4);
            listContainer.BackColor = Color.FromArgb(248, 250, 252);
            listContainer.Resize += (s, e) => LayoutCards();

            BuildSoftwareCards();

            // Assemble Form
            this.Controls.Add(listContainer);
            this.Controls.Add(logPanel);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(footerSignaturePanel);
            this.Controls.Add(actionBar);
            this.Controls.Add(headerPanel);

            this.Resize += (s, e) => {
                LayoutCards();
                PositionSignature();
            };

            LogMessage("מערכת SHAY APP הופעלה בהצלחה.");
        }

        private void SetUacToZero()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", true))
                {
                    if (key != null)
                    {
                        key.SetValue("ConsentPromptBehaviorAdmin", 0, RegistryValueKind.DWord);
                        key.SetValue("PromptOnSecureDesktop", 0, RegistryValueKind.DWord);
                    }
                }

                LogMessage("🛡️ רמת בקרת חשבון משתמש (UAC) הוגדרה בהצלחה ל-0 (ללא התראות / Never Notify).");

                DialogResult res = MessageBox.Show(
                    "בקרת חשבון משתמש (UAC) הוגדרה בהצלחה לרמה 0 (אל תודיע לעולם - Never Notify)!\n\nהאם ברצונך לפתוח את חלון הגדרות בקרת המשתמש כדי לראות את השינוי?",
                    "הגדרת UAC הושלמה",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (res == DialogResult.Yes)
                {
                    try { Process.Start("UserAccountControlSettings.exe"); } catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעת עדכון הגדרת UAC: " + ex.Message + "\n\nודא שהתוכנה מופעלת כמנהל מערכת (Run as administrator).", "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogMessage("❌ שגיאה בהגדרת UAC: " + ex.Message);
            }
        }

        private void LoadSignatureImage()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string sigPath = Path.Combine(appDir, "signature.jpg");

                if (File.Exists(sigPath))
                {
                    using (FileStream fs = new FileStream(sigPath, FileMode.Open, FileAccess.Read))
                    {
                        Image orig = Image.FromStream(fs);
                        picSignature.Image = new Bitmap(orig);
                    }
                    footerSignaturePanel.Visible = true;
                    PositionSignature();
                    LogMessage("נטענה תמונת החתימה signature.jpg לתחתית המסך.");
                }
                else
                {
                    footerSignaturePanel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                LogMessage("הערה: לא נטענה חתימה - " + ex.Message);
            }
        }

        private void PositionSignature()
        {
            if (picSignature != null && footerSignaturePanel != null && picSignature.Image != null)
            {
                int targetWidth = Math.Min(footerSignaturePanel.ClientSize.Width - 30, 800);
                if (targetWidth > 200) picSignature.Width = targetWidth;

                int x = (footerSignaturePanel.ClientSize.Width - picSignature.Width) / 2;
                int y = (footerSignaturePanel.ClientSize.Height - picSignature.Height) / 2;
                picSignature.Location = new Point(Math.Max(10, x), Math.Max(4, y));
            }
        }

        private Button CreateSecondaryButton(string text, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, 34);
            btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btn.BackColor = Color.FromArgb(248, 250, 252);
            btn.ForeColor = Color.FromArgb(51, 65, 85);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;
            btn.RightToLeft = RightToLeft.Yes;
            return btn;
        }

        private void BuildSoftwareCards()
        {
            listContainer.Controls.Clear();
            int yPos = 4;

            foreach (var item in softwareList)
            {
                Panel card = new Panel();
                card.Height = CardHeight;
                card.Location = new Point(8, yPos);
                card.BackColor = Color.FromArgb(248, 250, 252);
                card.Cursor = Cursors.Hand;
                typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(card, true, null);

                bool isHovered = false;
                card.MouseEnter += (s, e) => { isHovered = true; card.Invalidate(); };
                card.MouseLeave += (s, e) => { isHovered = false; card.Invalidate(); };
                card.Click += (s, e) => {
                    if (item.CheckBoxCtrl != null && item.CheckBoxCtrl.Enabled)
                    {
                        item.CheckBoxCtrl.Checked = !item.CheckBoxCtrl.Checked;
                    }
                };

                card.Paint += (s, e) => {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    RectangleF r = new RectangleF(0.5f, 0.5f, card.Width - 2f, card.Height - 2f);
                    float rad = 18f;
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddArc(r.X, r.Y, rad, rad, 180, 90);
                        path.AddArc(r.Right - rad, r.Y, rad, rad, 270, 90);
                        path.AddArc(r.Right - rad, r.Bottom - rad, rad, rad, 0, 90);
                        path.AddArc(r.X, r.Bottom - rad, rad, rad, 90, 90);
                        path.CloseFigure();
                        using (SolidBrush fill = new SolidBrush(Color.White)) g.FillPath(fill, path);

                        GraphicsState st = g.Save();
                        g.SetClip(path);

                        // Accent stripe on the right side when the program is selected
                        if (item.IsChecked)
                        {
                            using (SolidBrush accent = new SolidBrush(Color.FromArgb(16, 185, 129)))
                                g.FillRectangle(accent, r.Right - 5, r.Y, 5, r.Height);
                        }

                        // Rounded tinted tile behind the program icon
                        float tileSize = 50f;
                        float tileX = card.Width - 84 - 5;
                        float tileY = (CardHeight - tileSize) / 2f;
                        Color tileColor = item.IsChecked ? Color.FromArgb(236, 253, 245) : Color.FromArgb(241, 245, 249);
                        using (GraphicsPath tile = new GraphicsPath())
                        {
                            float td = 14f;
                            tile.AddArc(tileX, tileY, td, td, 180, 90);
                            tile.AddArc(tileX + tileSize - td, tileY, td, td, 270, 90);
                            tile.AddArc(tileX + tileSize - td, tileY + tileSize - td, td, td, 0, 90);
                            tile.AddArc(tileX, tileY + tileSize - td, td, td, 90, 90);
                            tile.CloseFigure();
                            using (SolidBrush tb = new SolidBrush(tileColor)) g.FillPath(tb, tile);
                        }
                        g.Restore(st);

                        Color borderColor = isHovered ? Color.FromArgb(59, 130, 246) : Color.FromArgb(226, 232, 240);
                        using (Pen pen = new Pen(borderColor, isHovered ? 1.6f : 1f)) g.DrawPath(pen, path);
                    }
                };

                // 1. CheckBox (Far Right)
                CheckBox chk = new CheckBox();
                chk.Checked = item.IsChecked;
                chk.Size = new Size(18, 18);
                chk.BackColor = Color.White;
                chk.CheckedChanged += (s, e) => {
                    item.IsChecked = chk.Checked;
                    UpdateStatusSummary();
                    card.Invalidate();
                };
                item.CheckBoxCtrl = chk;

                // 2. High-Quality Program Logo (Next to CheckBox)
                PictureBox pbIcon = new PictureBox();
                pbIcon.Size = new Size(40, 40);
                pbIcon.SizeMode = PictureBoxSizeMode.Zoom;
                pbIcon.Image = AppIcons.GetAppIcon(item.Id, 44);
                pbIcon.BackColor = Color.Transparent;
                pbIcon.Click += (s, e) => { card.PerformControlClick(); };
                item.IconBox = pbIcon;

                // 3. Title (Right aligned)
                Label lblTitle = new Label();
                lblTitle.Text = item.Name;
                lblTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
                lblTitle.BackColor = Color.White;
                lblTitle.RightToLeft = RightToLeft.Yes;
                lblTitle.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
                lblTitle.AutoSize = false;
                lblTitle.Click += (s, e) => { card.PerformControlClick(); };
                item.TitleLabel = lblTitle;

                // 4. Description (Right aligned under title)
                Label lblDesc = new Label();
                lblDesc.Text = item.Description;
                lblDesc.Font = new Font("Segoe UI", 9f);
                lblDesc.ForeColor = Color.FromArgb(100, 116, 139);
                lblDesc.BackColor = Color.White;
                lblDesc.RightToLeft = RightToLeft.Yes;
                lblDesc.TextAlign = ContentAlignment.MiddleLeft; // RTL: shown on the right
                lblDesc.AutoSize = false;
                lblDesc.Click += (s, e) => { card.PerformControlClick(); };
                item.DetailLabel = lblDesc;

                // 5. Status Badge (Far Left)
                PillLabel lblStatus = new PillLabel();
                lblStatus.Text = "⏳ ממתין";
                lblStatus.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                lblStatus.ForeColor = Color.FromArgb(100, 116, 139);
                lblStatus.BackColor = Color.FromArgb(241, 245, 249);
                lblStatus.AutoSize = false;
                lblStatus.Size = new Size(170, 24);
                lblStatus.TextAlign = ContentAlignment.MiddleCenter;
                item.StatusBadge = lblStatus;

                // 6. Mini Progress Bar (Far Left under status badge)
                RoundProgress miniPb = new RoundProgress();
                miniPb.Size = new Size(170, 8);
                miniPb.Visible = false;
                item.MiniProgress = miniPb;

                card.Controls.Add(chk);
                card.Controls.Add(pbIcon);
                card.Controls.Add(lblTitle);
                card.Controls.Add(lblDesc);
                card.Controls.Add(lblStatus);
                card.Controls.Add(miniPb);

                item.CardPanel = card;
                listContainer.Controls.Add(card);

                yPos += CardHeight + 8;
            }

            UpdateStatusSummary();
            LayoutCards();
        }

        private const int CardHeight = 64;

        private void LayoutCards()
        {
            if (listContainer == null) return;
            int cardWidth = listContainer.ClientSize.Width - 14;
            if (cardWidth < 380) cardWidth = 380;

            foreach (var item in softwareList)
            {
                if (item.CardPanel != null)
                {
                    item.CardPanel.Width = cardWidth;
                    item.CardPanel.Height = CardHeight;

                    if (item.CheckBoxCtrl != null)
                    {
                        item.CheckBoxCtrl.Location = new Point(cardWidth - 34, (CardHeight - 18) / 2);
                    }
                    if (item.IconBox != null)
                    {
                        item.IconBox.Location = new Point(cardWidth - 84, (CardHeight - 40) / 2);
                    }
                    if (item.TitleLabel != null)
                    {
                        item.TitleLabel.Location = new Point(196, 9);
                        item.TitleLabel.Size = new Size(Math.Max(100, cardWidth - 292), 24);
                    }
                    if (item.DetailLabel != null)
                    {
                        item.DetailLabel.Location = new Point(196, 34);
                        item.DetailLabel.Size = new Size(Math.Max(100, cardWidth - 292), 20);
                    }

                    if (item.StatusBadge != null)
                    {
                        item.StatusBadge.Location = new Point(14, 12);
                    }
                    if (item.MiniProgress != null)
                    {
                        item.MiniProgress.Location = new Point(14, 42);
                    }
                }
            }
        }

        private void SetAllChecked(bool state)
        {
            foreach (var item in softwareList)
            {
                if (item.CheckBoxCtrl != null && item.CheckBoxCtrl.Enabled)
                {
                    item.CheckBoxCtrl.Checked = state;
                    item.IsChecked = state;
                }
            }
            UpdateStatusSummary();
        }

        private void UpdateStatusSummary()
        {
            int selectedCount = 0;
            foreach (var item in softwareList)
            {
                if (item.IsChecked) selectedCount++;
            }

            if (lblCountBadge != null)
            {
                lblCountBadge.Text = string.Format("{0} מתוך {1} נבחרו", selectedCount, softwareList.Count);
            }

            if (!isInstalling && lblOverallStatus != null && btnStart != null)
            {
                lblOverallStatus.Text = selectedCount > 0 ? "מוכן להתקנה. סמן תוכנות ולחץ על 'התחל התקנה'." : "נא לבחור לפחות תוכנה אחת להתקנה.";
                btnStart.Enabled = (selectedCount > 0);
            }
        }

        private void OpenOfficeFolder()
        {
            try
            {
                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string officeDir = Path.Combine(appDir, "OFFICE_2019");
                if (!Directory.Exists(officeDir))
                {
                    officeDir = Path.Combine(appDir, "Office");
                }
                if (!Directory.Exists(officeDir))
                {
                    Directory.CreateDirectory(officeDir);
                }
                Process.Start("explorer.exe", officeDir);
                LogMessage("נפתחה תיקיית Office: " + officeDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בפתיחת התיקייה: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CleanTempFolder()
        {
            try
            {
                long freedBytes = 0;
                int deletedCount = 0;

                if (Directory.Exists(tempDownloadDir))
                {
                    string[] appTempFiles = Directory.GetFiles(tempDownloadDir, "*.*", SearchOption.AllDirectories);
                    foreach (var f in appTempFiles)
                    {
                        try
                        {
                            FileInfo fi = new FileInfo(f);
                            freedBytes += fi.Length;
                            File.Delete(f);
                            deletedCount++;
                        }
                        catch { }
                    }
                }

                string userTemp = Path.GetTempPath();
                if (Directory.Exists(userTemp))
                {
                    string[] tempFiles = Directory.GetFiles(userTemp, "*.*", SearchOption.TopDirectoryOnly);
                    foreach (var f in tempFiles)
                    {
                        try
                        {
                            FileInfo fi = new FileInfo(f);
                            freedBytes += fi.Length;
                            File.Delete(f);
                            deletedCount++;
                        }
                        catch { }
                    }
                }

                string freedStr = FormatBytes(freedBytes);
                string msg = string.Format("ניקוי קבצים זמניים הושלם בהצלחה!\n\nנמחקו {0} קבצים זמניים.\nנפח ששוחרר בדיסק: {1}", deletedCount, freedStr);
                LogMessage(string.Format("🧹 נוקתה תיקיית TEMP. נמחקו {0} קבצים ({1} שוחררו).", deletedCount, freedStr));

                MessageBox.Show(msg, "ניקוי TEMP הושלם", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה בעת ניקוי קבצי TEMP: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckOfficeItemFile(SoftwareItem item, string filePattern, string preferredFileName, string langName)
        {
            if (item == null) return;

            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidateDirs = new string[] {
                Path.Combine(appDir, "OFFICE_2019"),
                Path.Combine(appDir, "Office"),
                appDir
            };

            string foundPath = null;
            bool isImg = false;
            long fileSize = 0;

            foreach (var dir in candidateDirs)
            {
                if (!Directory.Exists(dir)) continue;

                string pref = Path.Combine(dir, preferredFileName);
                if (File.Exists(pref))
                {
                    foundPath = pref;
                    isImg = pref.EndsWith(".img", StringComparison.OrdinalIgnoreCase) || pref.EndsWith(".iso", StringComparison.OrdinalIgnoreCase);
                    break;
                }

                try
                {
                    string[] imgs = Directory.GetFiles(dir, filePattern + ".img");
                    if (imgs.Length > 0)
                    {
                        foundPath = imgs[0];
                        isImg = true;
                        break;
                    }

                    string[] isos = Directory.GetFiles(dir, filePattern + ".iso");
                    if (isos.Length > 0)
                    {
                        foundPath = isos[0];
                        isImg = true;
                        break;
                    }
                }
                catch { }
            }

            item.DetectedFilePath = foundPath;
            item.IsDiskImage = isImg;

            if (foundPath != null)
            {
                try
                {
                    FileInfo fi = new FileInfo(foundPath);
                    fileSize = fi.Length;
                    item.DetectedFileSize = fileSize;
                }
                catch { }

                string sizeStr = FormatBytes(fileSize);
                string fileName = Path.GetFileName(foundPath);

                SetItemStatus(item, "📁 קובץ נמצא (מוכן)", Color.FromArgb(16, 185, 129), Color.FromArgb(236, 253, 245));
                if (item.DetailLabel != null)
                {
                    SafeInvoke(new Action(() => {
                        string kind = isImg ? "תמונת דיסק מוכנה" : "קובץ התקנה";
                        item.DetailLabel.Text = string.Format("זוהה {0}: {1} ({2})", kind, fileName, sizeStr);
                        item.DetailLabel.ForeColor = Color.FromArgb(16, 185, 129);
                    }));
                }
            }
            else
            {
                SetItemStatus(item, "⚠️ חסר קובץ", Color.FromArgb(234, 88, 12), Color.FromArgb(255, 247, 237));
                if (item.DetailLabel != null)
                {
                    SafeInvoke(new Action(() => {
                        item.DetailLabel.Text = string.Format("העתק קובץ {0} לתיקיית OFFICE_2019 ({1})", langName, preferredFileName);
                        item.DetailLabel.ForeColor = Color.FromArgb(234, 88, 12);
                    }));
                }
            }
        }

        public void CheckLocalOfficeFiles()
        {
            var hb = softwareList.Find(x => x.Id == "office_hb");
            if (hb != null) CheckOfficeItemFile(hb, "*hb*", "ProPlus2019Retail_hb.img", "עברית (HB)");

            var en = softwareList.Find(x => x.Id == "office_en");
            if (en != null) CheckOfficeItemFile(en, "*en*", "ProPlus2019Retail_en.img", "English (EN)");
        }

        private string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "";
            if (bytes >= 1024 * 1024 * 1024)
                return string.Format("{0:0.0} GB", (double)bytes / (1024 * 1024 * 1024));
            if (bytes >= 1024 * 1024)
                return string.Format("{0:0.0} MB", (double)bytes / (1024 * 1024));
            if (bytes >= 1024)
                return string.Format("{0:0} KB", (double)bytes / 1024);
            return bytes + " Bytes";
        }

        private void SetItemStatus(SoftwareItem item, string text, Color foreColor, Color backColor)
        {
            if (item.StatusBadge != null)
            {
                SafeInvoke(new Action(() => {
                    item.StatusBadge.Text = text;
                    item.StatusBadge.ForeColor = foreColor;
                    item.StatusBadge.BackColor = backColor;
                }));
            }
        }

        private void SetOverallProgress(int currentItemIndex, int totalItems, int itemDownloadPercent)
        {
            if (totalItems <= 0) return;
            double itemSlice = 100.0 / totalItems;
            double progress = (currentItemIndex * itemSlice) + (itemSlice * (itemDownloadPercent / 100.0));
            int intVal = (int)Math.Round(progress);
            int safeVal = Math.Max(0, Math.Min(100, intVal));
            SafeInvoke(new Action(() => {
                overallProgress.Value = safeVal;
            }));
        }

        private void LogMessage(string msg)
        {
            string timeStamp = DateTime.Now.ToString("HH:mm:ss");
            string line = string.Format("[{0}] {1}\r\n", timeStamp, msg);

            if (txtLog == null) return;
            SafeInvoke(new Action(() => {
                txtLog.AppendText(line);
            }));
        }

        private async Task StartInstallationProcess()
        {
            if (isInstalling) return;

            CheckLocalOfficeFiles();

            List<SoftwareItem> queue = new List<SoftwareItem>();
            foreach (var item in softwareList)
            {
                if (item.IsChecked)
                {
                    if (item.IsLocal && string.IsNullOrEmpty(item.DetectedFilePath))
                    {
                        var res = MessageBox.Show(
                            string.Format("לא זוהה קובץ התקנה עבור {0}.\n\nהאם ברצונך לפתוח כעת את תיקיית Office כדי להעתיק לשם את קובץ ההתקנה?", item.Name),
                            "קובץ התקנה חסר",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (res == DialogResult.Yes)
                        {
                            OpenOfficeFolder();
                            return;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    queue.Add(item);
                }
            }

            if (queue.Count == 0)
            {
                MessageBox.Show("לא נבחרו תוכנות להתקנה.", "מידע", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isInstalling = true;
            btnStart.Enabled = false;
            btnStart.Text = "⏳ מתקין כעת...";
            btnStart.BackColor = Color.FromArgb(100, 116, 139);
            btnSelectAll.Enabled = false;
            btnDeselectAll.Enabled = false;
            btnRefresh.Enabled = false;
            btnCleanTemp.Enabled = false;
            overallProgress.Value = 0;

            LogMessage(string.Format("החל תהליך התקנה עבור {0} תוכנות נבחרות...", queue.Count));

            int completedCount = 0;
            int errorCount = 0;

            await Task.Run(() => {
                for (int i = 0; i < queue.Count; i++)
                {
                    var item = queue[i];

                    SafeInvoke(new Action(() => {
                        lblOverallStatus.Text = string.Format("מעבד: {0} ({1} מתוך {2})...", item.Name, i + 1, queue.Count);
                    }));

                    bool success = ProcessSingleSoftware(item, i, queue.Count);
                    if (success) completedCount++;
                    else errorCount++;

                    SetOverallProgress(i + 1, queue.Count, 0);
                }
            });

            isInstalling = false;
            btnStart.Enabled = true;
            btnStart.Text = "🚀 התחל התקנה";
            btnStart.BackColor = Color.FromArgb(16, 185, 129);
            btnSelectAll.Enabled = true;
            btnDeselectAll.Enabled = true;
            btnRefresh.Enabled = true;
            btnCleanTemp.Enabled = true;

            string summaryMsg = string.Format("התהליך הסתיים! הושלמו בהצלחה: {0} | שגיאות: {1}", completedCount, errorCount);
            lblOverallStatus.Text = summaryMsg;
            LogMessage("=== " + summaryMsg + " ===");

            if (errorCount > 0 && !logPanel.Visible)
            {
                logPanel.Visible = true;
                btnToggleLog.Text = "📋 הסתר";
            }

            MessageBox.Show(
                summaryMsg + "\nכל התוכנות הנבחרות עובדו.",
                "סיום התקנה",
                MessageBoxButtons.OK,
                errorCount == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );
        }

        // ===================== Status helpers =====================
        private void StatusWorking(SoftwareItem item, string text) { SetItemStatus(item, text, Color.FromArgb(3, 105, 161), Color.FromArgb(224, 242, 254)); }
        private void StatusOk(SoftwareItem item, string text) { SetItemStatus(item, text, Color.FromArgb(4, 120, 87), Color.FromArgb(209, 250, 229)); }
        private void StatusWarn(SoftwareItem item, string text) { SetItemStatus(item, text, Color.FromArgb(180, 83, 9), Color.FromArgb(254, 243, 199)); }
        private void StatusError(SoftwareItem item, string text) { SetItemStatus(item, text, Color.FromArgb(185, 28, 28), Color.FromArgb(254, 226, 226)); }

        private void ShowMiniProgress(SoftwareItem item, bool visible, int value)
        {
            if (item.MiniProgress == null) return;
            SafeInvoke(new Action(() => {
                item.MiniProgress.Value = Math.Max(0, Math.Min(100, value));
                item.MiniProgress.Visible = visible;
            }));
        }

        // Returns the path of the main program file if it is installed, otherwise null
        private string DetectInstalled(SoftwareItem item)
        {
            if (item.DetectPaths == null) return null;
            foreach (var p in item.DetectPaths)
            {
                try
                {
                    string full = Environment.ExpandEnvironmentVariables(p);
                    if (File.Exists(full)) return full;
                }
                catch { }
            }
            return null;
        }

        private bool IsAlreadyInstalled(SoftwareItem item)
        {
            if (item.Id == "whatsapp") return IsAppxInstalled("WhatsApp");
            if (item.Id.StartsWith("office")) return CheckOfficeInstalled();
            if (item.Id == "reader") return DetectInstalled(item) != null || CheckReaderInstalled();
            return DetectInstalled(item) != null;
        }

        private bool FinishSuccess(SoftwareItem item, string statusText)
        {
            ShowMiniProgress(item, false, 0);
            EnsureDesktopShortcuts(item);
            StatusOk(item, statusText);
            LogMessage(string.Format("✅ {0}: {1}", item.Name, statusText.Replace("✅", "").Trim()));
            return true;
        }

        private bool ProcessSingleSoftware(SoftwareItem item, int itemIndex, int totalCount)
        {
            try
            {
                // 1. Already installed? Do not reinstall, only make sure the desktop icon exists.
                if (IsAlreadyInstalled(item))
                {
                    LogMessage(string.Format("{0} כבר מותקן במחשב - מדלג על ההתקנה.", item.Name));
                    return FinishSuccess(item, "✅ כבר מותקן");
                }

                // 2. Microsoft Store apps (WhatsApp)
                if (item.IsStoreApp)
                {
                    return InstallStoreApp(item);
                }

                // 3. Local Office image / installer
                if (item.IsLocal)
                {
                    string localPath = item.DetectedFilePath;
                    if (string.IsNullOrEmpty(localPath) || !File.Exists(localPath))
                    {
                        LogMessage(string.Format("❌ שגיאה: קובץ ההתקנה של {0} לא נמצא.", item.Name));
                        StatusError(item, "❌ קובץ חסר");
                        return false;
                    }

                    if (item.IsDiskImage)
                    {
                        return InstallOfficeFromMountedDrive(localPath, item);
                    }

                    LogMessage(string.Format("מתחיל התקנה מקומית עבור {0}: {1}", item.Name, Path.GetFileName(localPath)));
                    StatusWorking(item, "⚙️ מתקין...");
                    if (RunInstallerAndVerify(item, localPath)) return FinishSuccess(item, "✅ הותקן בהצלחה");
                    StatusError(item, "❌ שגיאה בהתקנה");
                    return false;
                }

                // 4. Regular downloadable programs.
                //    Order: direct download from the official server -> silent install -> verify.
                //    If any step fails, fall back to winget (when available).
                bool primaryWinget = item.IsWingetApp && !string.IsNullOrEmpty(item.WingetId);
                if (primaryWinget)
                {
                    LogMessage(string.Format("מתקין את {0} באמצעות Winget...", item.Name));
                    StatusWorking(item, "⚙️ מתקין (Winget)...");
                    if (InstallViaWinget(item.WingetId, "winget", 900) && WaitForDetection(item, 30))
                        return FinishSuccess(item, "✅ הותקן בהצלחה");
                    LogMessage(string.Format("Winget לא השלים את {0}, עובר להורדה ישירה...", item.Name));
                }

                bool installedDirect = false;
                string url = ResolveDownloadUrl(item);
                if (!string.IsNullOrEmpty(url))
                {
                    string ext = item.IsMsi ? ".msi" : ".exe";
                    string installerPath = Path.Combine(tempDownloadDir, item.Id + "_installer" + ext);

                    LogMessage(string.Format("מוריד את {0} מהשרת הרשמי...", item.Name));
                    LogMessage("   " + url);
                    StatusWorking(item, "⬇️ מוריד...");
                    ShowMiniProgress(item, true, 0);

                    bool downloadOk = DownloadFileWithProgress(url, installerPath, item, itemIndex, totalCount);
                    ShowMiniProgress(item, false, 0);

                    if (downloadOk)
                    {
                        LogMessage(string.Format("ההורדה הושלמה. מתקין את {0} בהתקנה שקטה...", item.Name));
                        StatusWorking(item, "⚙️ מתקין...");
                        installedDirect = RunInstallerAndVerify(item, installerPath);
                        try { if (File.Exists(installerPath)) File.Delete(installerPath); } catch { }
                    }
                    else
                    {
                        LogMessage(string.Format("❌ הורדת {0} נכשלה.", item.Name));
                    }
                }

                if (installedDirect) return FinishSuccess(item, "✅ הותקן בהצלחה");

                // 5. Fallback: winget
                if (!primaryWinget && !string.IsNullOrEmpty(item.WingetId))
                {
                    LogMessage(string.Format("מנסה התקנה חלופית של {0} דרך Winget...", item.Name));
                    StatusWorking(item, "⚙️ מתקין (Winget)...");
                    if (InstallViaWinget(item.WingetId, "winget", 1200) && WaitForDetection(item, 60))
                        return FinishSuccess(item, "✅ הותקן בהצלחה");
                }

                if (IsAlreadyInstalled(item)) return FinishSuccess(item, "✅ הותקן בהצלחה");

                StatusError(item, "❌ ההתקנה נכשלה");
                LogMessage(string.Format("❌ {0} לא הותקן. בדוק חיבור לאינטרנט ונסה שוב.", item.Name));
                return false;
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("❌ שגיאה חריגה ב-{0}: {1}", item.Name, ex.Message));
                StatusError(item, "❌ שגיאה");
                return false;
            }
        }

        private bool WaitForDetection(SoftwareItem item, int seconds)
        {
            if (item.DetectPaths == null && item.Id != "reader") return true;
            DateTime start = DateTime.Now;
            while (true)
            {
                if (IsAlreadyInstalled(item)) return true;
                if ((DateTime.Now - start).TotalSeconds >= seconds) return false;
                Thread.Sleep(2000);
            }
        }

        // Copies a disk image from a USB drive / other drive to the local TEMP folder so the
        // installation runs from the fast internal disk and the USB stick is free.
        private string StageImageLocally(string imagePath, SoftwareItem item)
        {
            try
            {
                string srcRoot = Path.GetPathRoot(Path.GetFullPath(imagePath));
                string tmpRoot = Path.GetPathRoot(Path.GetFullPath(tempDownloadDir));
                if (string.Equals(srcRoot, tmpRoot, StringComparison.OrdinalIgnoreCase))
                {
                    return imagePath; // already on the local disk
                }

                long size = new FileInfo(imagePath).Length;
                string dest = Path.Combine(tempDownloadDir, Path.GetFileName(imagePath));
                if (File.Exists(dest) && new FileInfo(dest).Length == size)
                {
                    LogMessage("נמצא עותק מקומי של קובץ ה-Office בתיקיית TEMP - משתמש בו.");
                    return dest;
                }

                long needed = size + 6L * 1024 * 1024 * 1024; // image + room for the Office install itself
                DriveInfo di = new DriveInfo(tmpRoot);
                if (di.AvailableFreeSpace < needed)
                {
                    LogMessage(string.Format("אין מספיק מקום פנוי ב-{0} להעתקת קובץ ה-Office ({1} פנויים) - מתקין ישירות מהכונן החיצוני.", tmpRoot, FormatBytes(di.AvailableFreeSpace)));
                    return imagePath;
                }

                LogMessage(string.Format("מעתיק את {0} ({1}) לתיקיית TEMP המקומית כדי שההתקנה תרוץ מהדיסק הפנימי...", Path.GetFileName(imagePath), FormatBytes(size)));
                StatusWorking(item, "📋 מעתיק 0%");
                ShowMiniProgress(item, true, 0);

                string part = dest + ".part";
                byte[] buffer = new byte[4 * 1024 * 1024];
                long copied = 0;
                int lastPct = -1;
                using (FileStream src = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.Read, buffer.Length, FileOptions.SequentialScan))
                using (FileStream dst = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None, buffer.Length))
                {
                    int read;
                    while ((read = src.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        dst.Write(buffer, 0, read);
                        copied += read;
                        int pct = (int)(copied * 100 / Math.Max(1, size));
                        if (pct != lastPct)
                        {
                            lastPct = pct;
                            StatusWorking(item, string.Format("📋 מעתיק {0}%", pct));
                            ShowMiniProgress(item, true, pct);
                        }
                    }
                }
                if (File.Exists(dest)) File.Delete(dest);
                File.Move(part, dest);
                ShowMiniProgress(item, false, 0);
                LogMessage("✅ ההעתקה הושלמה. אפשר לנתק את הדיסק און קי אחרי סיום כל ההתקנות.");
                return dest;
            }
            catch (Exception ex)
            {
                LogMessage("הערה: העתקת הקובץ ל-TEMP נכשלה (" + ex.Message + ") - מתקין ישירות מהמקור.");
                ShowMiniProgress(item, false, 0);
                return imagePath;
            }
        }

        private bool InstallOfficeFromMountedDrive(string originalImagePath, SoftwareItem item)
        {
            string imagePath = StageImageLocally(originalImagePath, item);
            bool staged = !string.Equals(imagePath, originalImagePath, StringComparison.OrdinalIgnoreCase);
            try
            {
                LogMessage(string.Format("טוען תמונת דיסק (Mount) עבור {0}: {1}...", item.Name, imagePath));
                StatusWorking(item, "⚙️ טוען דיסק...");

                string mountedDrive = MountDiskImage(imagePath);
                if (string.IsNullOrEmpty(mountedDrive))
                {
                    LogMessage("❌ שגיאה בטעינת תמונת הדיסק של Office.");
                    StatusError(item, "❌ שגיאה בטעינה");
                    return false;
                }

                string setupPath = Path.Combine(mountedDrive + @":\", "Setup.exe");
                if (!File.Exists(setupPath))
                {
                    LogMessage(string.Format("❌ לא נמצא Setup.exe בכונן {0}:\\", mountedDrive));
                    StatusError(item, "❌ Setup.exe חסר");
                    return false;
                }

                LogMessage(string.Format("תמונת הדיסק נטענה לכונן {0}:\\ - מפעיל Setup.exe...", mountedDrive));
                StatusWorking(item, "⚙️ מתקין Office...");

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = setupPath;
                psi.WorkingDirectory = mountedDrive + @":\";
                psi.UseShellExecute = true;
                psi.WindowStyle = ProcessWindowStyle.Normal;

                string scenarioBefore = GetC2RInstallScenarioId();
                DateTime officeStart = DateTime.Now;
                LogMessage(string.Format("מצב Office לפני ההתקנה: {0} (מזהה: {1})", GetC2RInstallScenarioState() ?? "(אין)", scenarioBefore ?? "(אין)"));

                using (Process proc = Process.Start(psi))
                {
                    if (proc == null)
                    {
                        LogMessage("❌ שגיאה בהפעלת Setup.exe של Office.");
                        StatusError(item, "❌ שגיאה בהפעלה");
                        return false;
                    }
                }

                // Setup.exe is only a launcher: it hands the work to Office's Click-to-Run engine and exits
                // within seconds. The real progress is in the registry (ClickToRun\Scenario\INSTALL), so we
                // follow that, and never unmount the image while Office is still installing from it.
                LogMessage("התקנת Office פועלת כעת. ממתין לסיום מלא (עד 60 דקות) - אל תסגור את חלון ההתקנה של Office.");
                OfficeWaitResult result = WaitForOfficeInstall(item, scenarioBefore, 3600);

                if (result == OfficeWaitResult.Completed || (result != OfficeWaitResult.StillRunning && CheckOfficeInstalled()))
                {
                    return FinishSuccess(item, "✅ הותקן בהצלחה");
                }

                if (result == OfficeWaitResult.StillRunning)
                {
                    keepImageMounted = true;
                    StatusWarn(item, "⏳ Office עדיין מתקין");
                    LogMessage("ההתקנה של Office עדיין רצה אחרי 60 דקות. הדיסק נשאר טעון כדי לא לקטוע אותה - תן לה להסתיים.");
                    return false;
                }

                StatusError(item, "❌ ההתקנה נכשלה");
                LogMessage(result == OfficeWaitResult.Failed
                    ? "❌ מנוע ההתקנה של Office דיווח על כישלון. ייתכן שגרסת Office אחרת מותקנת במחשב או שחסר מקום בדיסק."
                    : "❌ ההתקנה של Office לא התחילה (לא זוהתה פעילות של מנוע ההתקנה).");
                ReportOfficeFailureDetails(officeStart);
                return false;
            }
            catch (Exception ex)
            {
                LogMessage(string.Format("❌ שגיאה בהתקנת Office: {0}", ex.Message));
                StatusError(item, "❌ שגיאה");
                return false;
            }
            finally
            {
                if (!keepImageMounted)
                {
                    LogMessage(string.Format("פורק את תמונת הדיסק (Dismount) עבור {0}...", Path.GetFileName(imagePath)));
                    DismountDiskImage(imagePath);
                    if (staged)
                    {
                        Thread.Sleep(1500);
                        try { File.Delete(imagePath); LogMessage("🧹 העותק הזמני של קובץ ה-Office נמחק מתיקיית TEMP."); } catch { }
                    }
                }
                keepImageMounted = false;
            }
        }

        // ===================== Office Click-to-Run status =====================
        private enum OfficeWaitResult { Completed, Failed, NeverStarted, StillRunning }
        private bool keepImageMounted;
        private const string C2RScenarioKey = @"SOFTWARE\Microsoft\Office\ClickToRun\Scenario\INSTALL";
        // Overridable only so the waiting logic can be tested against a fake registry key
        private RegistryKey c2rRoot = Registry.LocalMachine;
        private string c2rScenarioKey = C2RScenarioKey;

        private string GetC2RInstallScenarioId()
        {
            try
            {
                using (RegistryKey k = c2rRoot.OpenSubKey(c2rScenarioKey))
                {
                    return k == null ? null : k.GetValue("ScenarioInstanceID") as string;
                }
            }
            catch { return null; }
        }

        // Returns TASKSTATE_* of the whole install scenario (e.g. TASKSTATE_EXECUTING / COMPLETED / FAILED), or null.
        private string GetC2RInstallScenarioState()
        {
            try
            {
                using (RegistryKey k = c2rRoot.OpenSubKey(c2rScenarioKey + @"\TasksState"))
                {
                    if (k == null) return null;
                    foreach (string name in k.GetValueNames())
                    {
                        if (name.StartsWith("SCENARIO:", StringComparison.OrdinalIgnoreCase))
                            return k.GetValue(name) as string;
                    }
                }
            }
            catch { }
            return null;
        }

        private static bool AnyProcessRunning(params string[] names)
        {
            foreach (string n in names)
            {
                Process[] ps = Process.GetProcessesByName(n);
                bool any = ps.Length > 0;
                foreach (var p in ps) p.Dispose();
                if (any) return true;
            }
            return false;
        }

        private static int CountProcesses(string name)
        {
            Process[] ps = Process.GetProcessesByName(name);
            int n = ps.Length;
            foreach (var p in ps) p.Dispose();
            return n;
        }

        // Copies Office's own error lines (from its Click-to-Run log) into our log, and saves our log
        // to the Desktop, so a failure on a customer's computer can be diagnosed afterwards.
        private void ReportOfficeFailureDetails(DateTime since)
        {
            try
            {
                List<FileInfo> logs = new List<FileInfo>();
                foreach (string dir in new string[] { Environment.ExpandEnvironmentVariables(@"%SystemRoot%\Temp"), Path.GetTempPath() })
                {
                    try
                    {
                        foreach (var f in new DirectoryInfo(dir).GetFiles("*-*.log"))
                            if (f.LastWriteTime >= since.AddMinutes(-2) && Regex.IsMatch(f.Name, @"-\d{8}-\d{4}[a-z]?\.log$", RegexOptions.IgnoreCase))
                                logs.Add(f);
                    }
                    catch { }
                }
                logs.Sort((a, b) => b.LastWriteTime.CompareTo(a.LastWriteTime));

                int shown = 0;
                foreach (var f in logs)
                {
                    if (shown >= 15) break;
                    string text;
                    byte[] raw = File.ReadAllBytes(f.FullName);
                    text = (raw.Length > 1 && raw[0] == 0xFF && raw[1] == 0xFE) ? Encoding.Unicode.GetString(raw) : Encoding.UTF8.GetString(raw);
                    List<string> hits = new List<string>();
                    foreach (string line in text.Split('\n'))
                    {
                        string l = line.Trim();
                        if (l.Length == 0) continue;
                        bool bad = Regex.IsMatch(l, @"\t(Unexpected|Error|Critical)\t", RegexOptions.IgnoreCase) ||
                                   Regex.IsMatch(l, @"(ErrorCode""?:\s*""?[1-9]|HResult""?:\s*""?-|TASKSTATE_FAILED|TASKSTATE_CANCELLED|0x8[0-9A-F]{7}|ErrorMessage""?:\s*""[^""]+"")", RegexOptions.IgnoreCase);
                        if (bad) hits.Add(l.Length > 300 ? l.Substring(0, 300) : l);
                    }
                    if (hits.Count == 0) continue;
                    LogMessage("--- שגיאות מתוך יומן Office: " + f.FullName);
                    for (int i = Math.Max(0, hits.Count - (15 - shown)); i < hits.Count; i++) { LogMessage("   " + hits[i].Replace('\t', ' ')); shown++; }
                }
                if (shown == 0) LogMessage("לא נמצאו שורות שגיאה ביומני Office (C:\\Windows\\Temp, %TEMP%).");

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string outFile = Path.Combine(desktop, "SHAY_APP_log_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt");
                string logText = "";
                this.Invoke(new Action(() => { logText = txtLog.Text; }));
                File.WriteAllText(outFile, logText, new UTF8Encoding(true));
                LogMessage("📄 היומן נשמר בשולחן העבודה: " + outFile);
            }
            catch (Exception ex)
            {
                LogMessage("הערה בשמירת פרטי השגיאה: " + ex.Message);
            }
        }

        private OfficeWaitResult WaitForOfficeInstall(SoftwareItem item, string scenarioBefore, int maxSeconds)
        {
            DateTime start = DateTime.Now;
            bool sawActivity = false;
            bool sawExecuting = false;           // this install was seen running in Office's own status
            DateTime? idleWithWordSince = null;
            DateTime? failedIdleSince = null;
            DateTime lastDiag = DateTime.MinValue;
            string lastState = null;
            bool c2rServiceAtStart = AnyProcessRunning("OfficeClickToRun");

            while ((DateTime.Now - start).TotalSeconds < maxSeconds)
            {
                Thread.Sleep(4000);
                int mins = (int)(DateTime.Now - start).TotalMinutes;

                string id = GetC2RInstallScenarioId();
                string state = GetC2RInstallScenarioState() ?? "";
                bool newScenario = id != null && !string.Equals(id, scenarioBefore, StringComparison.OrdinalIgnoreCase);
                // An Office installer window/process is still alive -> never unmount, never call it failed
                bool installerAlive = AnyProcessRunning("OfficeC2RClient", "setup", "integrator") ||
                                      CountProcesses("OfficeClickToRun") >= 2; // service + install worker
                bool c2rServiceNew = !c2rServiceAtStart && AnyProcessRunning("OfficeClickToRun");

                bool executing = state.IndexOf("EXECUTING", StringComparison.OrdinalIgnoreCase) >= 0;
                bool completed = state.IndexOf("COMPLETED", StringComparison.OrdinalIgnoreCase) >= 0;
                bool failed = state.IndexOf("FAILED", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              state.IndexOf("CANCELLED", StringComparison.OrdinalIgnoreCase) >= 0;

                if (executing) sawExecuting = true;
                if (newScenario || installerAlive || c2rServiceNew || executing) sawActivity = true;

                if (state != lastState)
                {
                    lastState = state;
                    LogMessage(string.Format("מצב התקנת Office: {0}{1}", state == "" ? "(אין)" : state, newScenario ? " [התקנה חדשה]" : ""));
                }
                if ((DateTime.Now - lastDiag).TotalSeconds >= 60)
                {
                    lastDiag = DateTime.Now;
                    LogMessage(string.Format("   [{0} דק'] מתקין פעיל: {1} | שירות Office: {2} | Word קיים: {3}",
                        mins, installerAlive ? "כן" : "לא", AnyProcessRunning("OfficeClickToRun") ? "כן" : "לא", CheckOfficeInstalled() ? "כן" : "לא"));
                }

                // Completed: Office's own status says so for THIS install, and Word is there
                if (completed && (sawExecuting || newScenario) && CheckOfficeInstalled())
                {
                    LogMessage("✅ מנוע ההתקנה של Office דיווח שההתקנה הושלמה.");
                    return OfficeWaitResult.Completed;
                }

                // Failed: only if THIS install was seen running, then failed, and no installer window
                // has been open for a full minute. (A "failed" left over from an earlier attempt is ignored -
                // Office writes the new install's ID a moment before it resets the old status.)
                if (failed && sawExecuting && !installerAlive)
                {
                    if (failedIdleSince == null) failedIdleSince = DateTime.Now;
                    else if ((DateTime.Now - failedIdleSince.Value).TotalSeconds > 60) return OfficeWaitResult.Failed;
                }
                else failedIdleSince = null;

                // Fallback in case the registry looks different on this Windows/Office build:
                // Word is installed and no Office installer window has been running for 2 minutes.
                if (!installerAlive && CheckOfficeInstalled())
                {
                    if (idleWithWordSince == null) idleWithWordSince = DateTime.Now;
                    else if ((DateTime.Now - idleWithWordSince.Value).TotalSeconds > 120) return OfficeWaitResult.Completed;
                }
                else idleWithWordSince = null;

                // Nothing at all happened for 10 minutes: the installer never started
                if (!sawActivity && !installerAlive && (DateTime.Now - start).TotalSeconds > 600) return OfficeWaitResult.NeverStarted;

                StatusWorking(item, string.Format("⚙️ מתקין Office... ({0} דק')", mins));
            }
            return OfficeWaitResult.StillRunning;
        }

        // ===================== Desktop shortcuts =====================
        private const string WhatsAppAumidDefault = @"5319275A.WhatsAppDesktop_cv1g1gvanyjgm!App";

        private bool DesktopHasShortcut(string keyword)
        {
            string[] dirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory)
            };
            foreach (var d in dirs)
            {
                try
                {
                    if (string.IsNullOrEmpty(d) || !Directory.Exists(d)) continue;
                    foreach (var f in Directory.GetFiles(d))
                    {
                        string n = Path.GetFileName(f);
                        if ((n.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".url", StringComparison.OrdinalIgnoreCase)) &&
                            n.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                            return true;
                    }
                }
                catch { }
            }
            return false;
        }

        private bool CreateShortcutFile(string lnkPath, string target, string args, string iconLocation, string workDir, string description)
        {
            object shell = null, sc = null;
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                shell = Activator.CreateInstance(shellType);
                sc = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type t = sc.GetType();
                t.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
                if (!string.IsNullOrEmpty(args)) t.InvokeMember("Arguments", BindingFlags.SetProperty, null, sc, new object[] { args });
                if (!string.IsNullOrEmpty(workDir)) t.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { workDir });
                if (!string.IsNullOrEmpty(iconLocation)) t.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { iconLocation });
                if (!string.IsNullOrEmpty(description)) t.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { description });
                t.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
                return File.Exists(lnkPath);
            }
            catch (Exception ex)
            {
                LogMessage("הערה ביצירת קיצור דרך: " + ex.Message);
                return false;
            }
            finally
            {
                try { if (sc != null) Marshal.FinalReleaseComObject(sc); } catch { }
                try { if (shell != null) Marshal.FinalReleaseComObject(shell); } catch { }
            }
        }

        private void EnsureExeShortcut(string displayName, string keyword, string exePath)
        {
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath)) return;
            if (DesktopHasShortcut(keyword)) return;
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string lnk = Path.Combine(desktop, displayName + ".lnk");
            if (CreateShortcutFile(lnk, exePath, null, exePath + ",0", Path.GetDirectoryName(exePath), displayName))
                LogMessage(string.Format("📌 נוצר אייקון על שולחן העבודה: {0}", displayName));
        }

        private string GetWhatsAppAumid()
        {
            try
            {
                string outStr = RunPowerShellEncoded("$a = Get-StartApps | Where-Object { $_.Name -like '*WhatsApp*' } | Select-Object -First 1; if ($a) { 'AUMID:' + $a.AppID }");
                int idx = outStr.IndexOf("AUMID:");
                if (idx >= 0)
                {
                    string id = outStr.Substring(idx + 6).Trim();
                    int nl = id.IndexOfAny(new char[] { '\r', '\n' });
                    if (nl > 0) id = id.Substring(0, nl);
                    if (id.Length > 3) return id;
                }
            }
            catch { }
            return WhatsAppAumidDefault;
        }

        private void EnsureDesktopShortcuts(SoftwareItem item)
        {
            try
            {
                if (item.Id == "whatsapp")
                {
                    if (DesktopHasShortcut("WhatsApp")) return;
                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    string ico = GetOrExtractWhatsappIcon();
                    string lnk = Path.Combine(desktop, "WhatsApp.lnk");
                    string aumid = GetWhatsAppAumid();
                    if (CreateShortcutFile(lnk, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"),
                                           @"shell:AppsFolder\" + aumid, string.IsNullOrEmpty(ico) ? null : ico + ",0", null, "WhatsApp Desktop"))
                        LogMessage("📌 נוצר אייקון WhatsApp על שולחן העבודה.");
                    return;
                }

                if (item.Id.StartsWith("office"))
                {
                    string[] roots = new string[] {
                        Environment.ExpandEnvironmentVariables(@"%ProgramFiles%\Microsoft Office\root\Office16"),
                        Environment.ExpandEnvironmentVariables(@"%ProgramFiles(x86)%\Microsoft Office\root\Office16")
                    };
                    foreach (var r in roots)
                    {
                        if (!Directory.Exists(r)) continue;
                        EnsureExeShortcut("Word", "Word", Path.Combine(r, "WINWORD.EXE"));
                        EnsureExeShortcut("Excel", "Excel", Path.Combine(r, "EXCEL.EXE"));
                        EnsureExeShortcut("PowerPoint", "PowerPoint", Path.Combine(r, "POWERPNT.EXE"));
                        break;
                    }
                    return;
                }

                string exe = DetectInstalled(item);
                if (exe != null)
                {
                    EnsureExeShortcut(item.ShortcutName ?? item.Name, item.ShortcutKeyword ?? item.Name, exe);
                }
            }
            catch (Exception ex)
            {
                LogMessage("הערה ביצירת אייקון: " + ex.Message);
            }
        }

        // ===================== Microsoft Store apps (WhatsApp) =====================
        private bool IsAppxInstalled(string namePart)
        {
            string outStr = RunPowerShellEncoded(string.Format("if (Get-AppxPackage -Name '*{0}*' -ErrorAction SilentlyContinue) {{ 'APPX_YES' }}", namePart.Replace("'", "''")));
            return outStr != null && outStr.Contains("APPX_YES");
        }

        private bool WaitForAppx(string namePart, int seconds, SoftwareItem item, string statusPrefix)
        {
            DateTime start = DateTime.Now;
            while ((DateTime.Now - start).TotalSeconds < seconds)
            {
                if (IsAppxInstalled(namePart)) return true;
                if (item != null && statusPrefix != null)
                    StatusWorking(item, string.Format("{0} ({1} שנ')", statusPrefix, (int)(DateTime.Now - start).TotalSeconds));
                Thread.Sleep(3000);
            }
            return IsAppxInstalled(namePart);
        }

        private bool InstallStoreApp(SoftwareItem item)
        {
            string appxName = item.Id == "whatsapp" ? "WhatsApp" : item.Name;

            // Method 1: winget from the Microsoft Store source - silent, no clicking needed.
            LogMessage(string.Format("מתקין את {0} מ-Microsoft Store באמצעות Winget (שקט)...", item.Name));
            StatusWorking(item, "⚙️ מתקין מהחנות...");
            bool wingetOk = InstallViaWinget(item.StoreId, "msstore", 600);
            if (WaitForAppx(appxName, wingetOk ? 45 : 5, null, null))
            {
                return FinishSuccess(item, "✅ הותקן בהצלחה");
            }

            // Method 2: open the Store page and press "Get/Install" automatically.
            LogMessage("Winget לא השלים - פותח את Microsoft Store ומנסה ללחוץ על 'קבל/התקן' אוטומטית...");
            StatusWorking(item, "🛒 פותח את החנות...");
            try { Process.Start("ms-windows-store://pdp/?ProductId=" + item.StoreId); } catch { }

            bool clicked = AutoClickStoreGetButton(item.Name, 60);
            if (!clicked)
            {
                LogMessage("⚠️ לא נמצא כפתור 'קבל/התקן' בחנות. לחץ עליו ידנית בחלון החנות - התוכנה ממתינה לסיום ההתקנה.");
            }

            if (WaitForAppx(appxName, 300, item, "⏳ ממתין להתקנה"))
            {
                return FinishSuccess(item, "✅ הותקן בהצלחה");
            }

            StatusError(item, "❌ לא הותקן");
            LogMessage(string.Format("❌ {0} לא הותקן תוך 5 דקות. ודא שהחנות פתוחה ומחוברת לחשבון/אינטרנט ונסה שוב.", item.Name));
            return false;
        }

        private bool AutoClickStoreGetButton(string targetAppName, int maxSeconds)
        {
            DateTime startTime = DateTime.Now;
            Thread.Sleep(3000);

            string[] okNames = new string[] { "קבל", "התקן", "התקנה", "Get", "Install", "הורד" };

            while ((DateTime.Now - startTime).TotalSeconds < maxSeconds)
            {
                try
                {
                    HashSet<int> storePids = new HashSet<int>();
                    foreach (string pn in new string[] { "WinStore.App", "Microsoft.WindowsStore", "MicrosoftStore", "winstore" })
                    {
                        foreach (var sp in Process.GetProcessesByName(pn))
                        {
                            storePids.Add(sp.Id);
                            if (sp.MainWindowHandle != IntPtr.Zero)
                            {
                                ShowWindow(sp.MainWindowHandle, 9);
                                SetForegroundWindow(sp.MainWindowHandle);
                            }
                        }
                    }

                    AutomationElement desktop = AutomationElement.RootElement;
                    foreach (AutomationElement win in desktop.FindAll(TreeScope.Children, Condition.TrueCondition))
                    {
                        int pid = 0;
                        string winName = "";
                        try { pid = win.Current.ProcessId; winName = win.Current.Name ?? ""; } catch { }

                        // Only look inside the Store window (store pages are hosted by ApplicationFrameHost on some builds)
                        bool isStore = storePids.Contains(pid) ||
                                       winName.IndexOf("Microsoft Store", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                       winName.IndexOf("חנות", StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!isStore) continue;

                        Condition btnCond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button);
                        foreach (AutomationElement el in win.FindAll(TreeScope.Descendants, btnCond))
                        {
                            string elName = "";
                            try { elName = (el.Current.Name ?? "").Trim(); } catch { }
                            bool match = false;
                            foreach (var n in okNames)
                            {
                                if (elName.Equals(n, StringComparison.OrdinalIgnoreCase)) { match = true; break; }
                            }
                            if (!match) continue;

                            bool enabled = true;
                            try { enabled = el.Current.IsEnabled; } catch { }
                            if (!enabled) continue;

                            object patternObj;
                            if (el.TryGetCurrentPattern(InvokePattern.Pattern, out patternObj))
                            {
                                ((InvokePattern)patternObj).Invoke();
                                LogMessage(string.Format("✅ נלחץ אוטומטית '{0}' עבור {1} ב-Microsoft Store.", elName, targetAppName));
                                return true;
                            }

                            var rect = el.Current.BoundingRectangle;
                            if (rect.Width > 0 && rect.Height > 0)
                            {
                                int cx = (int)(rect.Left + rect.Width / 2);
                                int cy = (int)(rect.Top + rect.Height / 2);
                                Cursor.Position = new Point(cx, cy);
                                mouse_event(MOUSEEVENTF_LEFTDOWN, (uint)cx, (uint)cy, 0, 0);
                                mouse_event(MOUSEEVENTF_LEFTUP, (uint)cx, (uint)cy, 0, 0);
                                LogMessage(string.Format("✅ בוצעה לחיצה על '{0}' עבור {1} ב-Microsoft Store.", elName, targetAppName));
                                return true;
                            }
                        }
                    }
                }
                catch { }

                Thread.Sleep(1000);
            }
            return false;
        }

        private string MountDiskImage(string imagePath)
        {
            try
            {
                string psScript = string.Format(@"
                    $ProgressPreference = 'SilentlyContinue'
                    $img = '{0}'
                    try {{ Dismount-DiskImage -ImagePath $img -ErrorAction SilentlyContinue | Out-Null }} catch {{}}
                    Mount-DiskImage -ImagePath $img -ErrorAction SilentlyContinue | Out-Null
                    Start-Sleep -Seconds 2
                    for ($i = 0; $i -lt 15; $i++) {{
                        $v = Get-DiskImage -ImagePath $img | Get-Volume
                        if ($v -and $v.DriveLetter) {{
                            $letter = [string]$v.DriveLetter
                            if ($letter.Length -eq 1 -and (Test-Path ($letter + ':\'))) {{
                                Write-Output ('DRIVE_LETTER:' + $letter)
                                break
                            }}
                        }}
                        Start-Sleep -Milliseconds 800
                    }}
                ", imagePath.Replace("'", "''"));

                string output = RunPowerShellEncoded(psScript);

                if (output.Contains("DRIVE_LETTER:"))
                {
                    int idx = output.IndexOf("DRIVE_LETTER:") + "DRIVE_LETTER:".Length;
                    string letterPart = output.Substring(idx).Trim();
                    if (letterPart.Length >= 1 && char.IsLetter(letterPart[0]))
                    {
                        return letterPart[0].ToString().ToUpper();
                    }
                }

                // C# Direct Fallback
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.DriveType == DriveType.CDRom && drive.IsReady && File.Exists(Path.Combine(drive.Name, "Setup.exe")))
                    {
                        return drive.Name.Substring(0, 1).ToUpper();
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage("שגיאה בפקודת Mount: " + ex.Message);
            }
            return null;
        }

        private void DismountDiskImage(string imagePath)
        {
            try
            {
                string psScript = string.Format(@"
                    $ProgressPreference = 'SilentlyContinue'
                    $img = '{0}'
                    try {{ Dismount-DiskImage -ImagePath $img -ErrorAction SilentlyContinue | Out-Null }} catch {{}}
                ", imagePath.Replace("'", "''"));

                RunPowerShellEncoded(psScript);
            }
            catch { }
        }

        private bool CheckReaderInstalled()
        {
            try
            {
                if (File.Exists(@"C:\Program Files\Adobe\Acrobat DC\Acrobat\Acrobat.exe") ||
                    File.Exists(@"C:\Program Files (x86)\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe") ||
                    File.Exists(@"C:\Program Files\Adobe\Acrobat Reader DC\Reader\AcroRd32.exe"))
                {
                    return true;
                }

                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\Acrobat.exe"))
                {
                    if (key != null) return true;
                }
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\AcroRd32.exe"))
                {
                    if (key != null) return true;
                }
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\AcroRd32.exe"))
                {
                    if (key != null) return true;
                }
            }
            catch { }
            return false;
        }

        private bool CheckOfficeInstalled()
        {
            try
            {
                if (File.Exists(@"C:\Program Files\Microsoft Office\root\Office16\WINWORD.EXE") ||
                    File.Exists(@"C:\Program Files (x86)\Microsoft Office\root\Office16\WINWORD.EXE") ||
                    File.Exists(@"C:\Program Files\Microsoft Office\Office16\WINWORD.EXE") ||
                    File.Exists(@"C:\Program Files (x86)\Microsoft Office\Office16\WINWORD.EXE"))
                {
                    return true;
                }

                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\winword.exe"))
                {
                    if (key != null) return true;
                }
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\winword.exe"))
                {
                    if (key != null) return true;
                }
            }
            catch { }
            return false;
        }

        // ===================== Download =====================
        private const string BrowserUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

        private string HttpGetString(string url, int timeoutMs)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = BrowserUserAgent;
                req.Timeout = timeoutMs;
                req.ReadWriteTimeout = timeoutMs;
                req.AllowAutoRedirect = true;
                req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream()))
                {
                    return sr.ReadToEnd();
                }
            }
            catch
            {
                return null;
            }
        }

        // Finds the newest official download link where possible; falls back to the built-in link.
        private string ResolveDownloadUrl(SoftwareItem item)
        {
            try
            {
                if (item.Id == "reader")
                {
                    string json = HttpGetString("https://rdc.adobe.io/reader/products?lang=mui&site=enterprise&os=Windows%2011&api_key=dc-get-adobereader-cdn", 20000);
                    if (json != null)
                    {
                        Match m = Regex.Match(json, "\"version\"\\s*:\\s*\"(\\d+)\\.(\\d+)\\.(\\d+)\"");
                        if (m.Success)
                        {
                            string v = m.Groups[1].Value + m.Groups[2].Value + m.Groups[3].Value;
                            LogMessage("נמצאה גרסת Adobe Reader העדכנית: " + m.Groups[1].Value + "." + m.Groups[2].Value + "." + m.Groups[3].Value);
                            return string.Format("https://ardownload2.adobe.com/pub/adobe/acrobat/win/AcrobatDC/{0}/AcroRdrDCx64{0}_MUI.exe", v);
                        }
                    }
                }
                else if (item.Id == "winrar")
                {
                    string html = HttpGetString("https://www.rarlab.com/download.htm", 20000);
                    if (html != null)
                    {
                        int best = 0;
                        foreach (Match m in Regex.Matches(html, @"winrar-x64-(\d{3,4})\.exe", RegexOptions.IgnoreCase))
                        {
                            int n;
                            if (int.TryParse(m.Groups[1].Value, out n) && n > best) best = n;
                        }
                        if (best > 0) return string.Format("https://www.rarlab.com/rar/winrar-x64-{0}.exe", best);
                    }
                }
                else if (item.Id == "pdfgear")
                {
                    string html = HttpGetString("https://www.pdfgear.com/download/", 20000);
                    if (html != null)
                    {
                        Match m = Regex.Match(html, @"https://downloadfiles\.pdfgear\.com/releases/windows/pdfgear_setup_v[\d.]+\.exe", RegexOptions.IgnoreCase);
                        if (m.Success) return m.Value;
                    }
                }
            }
            catch { }
            return item.DownloadUrl;
        }

        // A real installer starts with "MZ" (exe) or the OLE header (msi). Blocks HTML error pages.
        private bool IsValidInstallerFile(string path)
        {
            try
            {
                FileInfo fi = new FileInfo(path);
                if (!fi.Exists || fi.Length < 50000) return false;
                byte[] head = new byte[4];
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (fs.Read(head, 0, 4) < 4) return false;
                }
                if (head[0] == 0x4D && head[1] == 0x5A) return true;
                if (head[0] == 0xD0 && head[1] == 0xCF && head[2] == 0x11 && head[3] == 0xE0) return true;
                return false;
            }
            catch { return false; }
        }

        private bool DownloadFileWithProgress(string url, string destination, SoftwareItem item, int itemIndex, int totalCount)
        {
            string part = destination + ".part";
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    try { if (File.Exists(part)) File.Delete(part); } catch { }
                    try { if (File.Exists(destination)) File.Delete(destination); } catch { }

                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                    req.UserAgent = BrowserUserAgent;
                    req.AllowAutoRedirect = true;
                    req.Timeout = 30000;          // connect / first response
                    req.ReadWriteTimeout = 60000; // no data for 60s = stalled connection

                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (Stream rs = resp.GetResponseStream())
                    using (FileStream fs = new FileStream(part, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024))
                    {
                        long total = resp.ContentLength;
                        long received = 0;
                        byte[] buffer = new byte[256 * 1024];
                        int read;
                        int lastPct = -1;
                        DateTime lastUi = DateTime.MinValue;
                        while ((read = rs.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fs.Write(buffer, 0, read);
                            received += read;
                            if ((DateTime.Now - lastUi).TotalMilliseconds > 250)
                            {
                                lastUi = DateTime.Now;
                                if (total > 0)
                                {
                                    int pct = (int)(received * 100 / total);
                                    if (pct != lastPct)
                                    {
                                        lastPct = pct;
                                        ShowMiniProgress(item, true, pct);
                                        StatusWorking(item, string.Format("⬇️ {0}%  ({1})", pct, FormatBytes(total)));
                                        SetOverallProgress(itemIndex, totalCount, pct);
                                    }
                                }
                                else
                                {
                                    StatusWorking(item, "⬇️ " + FormatBytes(received));
                                }
                            }
                        }
                        if (total > 0 && received < total)
                        {
                            throw new IOException(string.Format("ההורדה נקטעה ({0} מתוך {1})", FormatBytes(received), FormatBytes(total)));
                        }
                    }

                    if (!IsValidInstallerFile(part))
                    {
                        throw new IOException("הקובץ שהתקבל אינו קובץ התקנה תקין (כנראה דף שגיאה מהשרת)");
                    }

                    File.Move(part, destination);
                    return true;
                }
                catch (Exception ex)
                {
                    LogMessage(string.Format("ניסיון הורדה {0}/3 של {1} נכשל: {2}", attempt, item.Name, ex.Message));
                    try { if (File.Exists(part)) File.Delete(part); } catch { }
                    if (attempt < 3)
                    {
                        StatusWarn(item, string.Format("🔁 מנסה שוב ({0}/3)...", attempt + 1));
                        Thread.Sleep(3000 * attempt);
                    }
                }
            }
            return false;
        }

        // ===================== Installer execution =====================
        private bool IsMsiBusy()
        {
            try
            {
                Mutex m;
                if (Mutex.TryOpenExisting(@"Global\_MSIExecute", out m))
                {
                    m.Dispose();
                    return true;
                }
            }
            catch (UnauthorizedAccessException) { return true; }
            catch { }
            return false;
        }

        private void WaitForMsiIdle(SoftwareItem item, int maxSeconds)
        {
            DateTime start = DateTime.Now;
            bool logged = false;
            while (IsMsiBusy() && (DateTime.Now - start).TotalSeconds < maxSeconds)
            {
                if (!logged)
                {
                    LogMessage("התקנה אחרת של Windows Installer פועלת כרגע ברקע - ממתין שתסתיים...");
                    logged = true;
                }
                StatusWorking(item, "⏳ ממתין להתקנה אחרת...");
                Thread.Sleep(3000);
            }
        }

        // Starts the installer and waits for it. Returns the exit code (-1 = could not start, -2 = timeout).
        // The installer is never killed: killing Adobe / MSI installers in the middle leaves a broken install
        // and blocks the next MSI with error 1618.
        private int RunInstallerProcess(SoftwareItem item, string filePath)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            if (item.IsMsi)
            {
                psi.FileName = Path.Combine(Environment.SystemDirectory, "msiexec.exe");
                psi.Arguments = string.Format("/i \"{0}\" {1}", filePath, item.SilentArgs);
            }
            else
            {
                psi.FileName = filePath;
                psi.Arguments = item.SilentArgs ?? "";
            }
            psi.WorkingDirectory = Path.GetDirectoryName(filePath);
            psi.UseShellExecute = false;

            Process proc;
            try { proc = Process.Start(psi); }
            catch (Exception ex)
            {
                LogMessage(string.Format("שגיאה בהפעלת המתקין של {0}: {1}", item.Name, ex.Message));
                return -1;
            }
            if (proc == null) return -1;

            using (proc)
            {
                int timeout = item.InstallTimeoutSec > 0 ? item.InstallTimeoutSec : 600;
                DateTime start = DateTime.Now;
                DateTime? detectedAt = null;

                while ((DateTime.Now - start).TotalSeconds < timeout)
                {
                    if (proc.WaitForExit(1000))
                    {
                        return proc.ExitCode;
                    }

                    int secs = (int)(DateTime.Now - start).TotalSeconds;
                    if (secs % 5 == 0) StatusWorking(item, string.Format("⚙️ מתקין... ({0} שנ')", secs));

                    // Some installers (Zoom, AnyDesk) start the program and keep running in the background.
                    // If the program is already on disk for 2 minutes, continue without waiting forever.
                    if (DetectInstalled(item) != null)
                    {
                        if (detectedAt == null) detectedAt = DateTime.Now;
                        else if ((DateTime.Now - detectedAt.Value).TotalSeconds > 120)
                        {
                            LogMessage(string.Format("{0} מותקן; המתקין עדיין פתוח ברקע - ממשיך לתוכנה הבאה.", item.Name));
                            return 0;
                        }
                    }
                }

                LogMessage(string.Format("ההתקנה של {0} לא הסתיימה תוך {1} דקות.", item.Name, timeout / 60));
                return IsAlreadyInstalled(item) ? 0 : -2;
            }
        }

        private static string DescribeExitCode(int code)
        {
            switch (code)
            {
                case 1602: return "ההתקנה בוטלה";
                case 1603: return "שגיאה כללית של Windows Installer";
                case 1618: return "התקנה אחרת פועלת כרגע";
                case 1625: return "חסום על ידי מדיניות המערכת";
                case 1638: return "גרסה אחרת כבר מותקנת";
                case -1: return "המתקין לא הופעל";
                case -2: return "פג זמן ההמתנה";
                default: return "קוד " + code;
            }
        }

        private bool RunInstallerAndVerify(SoftwareItem item, string filePath)
        {
            WaitForMsiIdle(item, 300);
            int code = RunInstallerProcess(item, filePath);

            if (code == 1618)
            {
                LogMessage(string.Format("{0}: התקנה אחרת פועלת (1618) - ממתין ומנסה שוב...", item.Name));
                WaitForMsiIdle(item, 600);
                code = RunInstallerProcess(item, filePath);
            }

            if (code == 0 || code == 3010 || code == 1641)
            {
                if (code != 0) LogMessage(string.Format("{0}: ההתקנה הושלמה - נדרשת הפעלה מחדש של המחשב.", item.Name));
                if (item.DetectPaths == null) return true;
                StatusWorking(item, "🔎 מאמת התקנה...");
                if (WaitForDetection(item, item.PostInstallWaitSec > 0 ? item.PostInstallWaitSec : 60)) return true;
                LogMessage(string.Format("⚠️ המתקין של {0} דיווח הצלחה אך קובץ התוכנה לא נמצא.", item.Name));
                return false;
            }

            if (IsAlreadyInstalled(item)) return true;

            LogMessage(string.Format("❌ המתקין של {0} נכשל: {1}", item.Name, DescribeExitCode(code)));
            return false;
        }

        // ===================== Winget =====================
        private string wingetPathCache;

        private string FindWinget()
        {
            if (!string.IsNullOrEmpty(wingetPathCache)) return wingetPathCache;
            string alias = Environment.ExpandEnvironmentVariables(@"%LOCALAPPDATA%\Microsoft\WindowsApps\winget.exe");
            try
            {
                if (File.Exists(alias)) return wingetPathCache = alias;

                // On a brand new Windows, App Installer (winget) is sometimes not registered yet.
                LogMessage("Winget לא נמצא - מנסה לרשום את App Installer...");
                RunPowerShellEncoded("Add-AppxPackage -RegisterByFamilyName -MainPackage Microsoft.DesktopAppInstaller_8wekyb3d8bbwe -ErrorAction SilentlyContinue");
                Thread.Sleep(2000);
                if (File.Exists(alias)) return wingetPathCache = alias;

                string winApps = Environment.ExpandEnvironmentVariables(@"%ProgramFiles%\WindowsApps");
                string[] dirs = Directory.GetDirectories(winApps, "Microsoft.DesktopAppInstaller_*_x64__8wekyb3d8bbwe");
                Array.Sort(dirs);
                for (int i = dirs.Length - 1; i >= 0; i--)
                {
                    string exe = Path.Combine(dirs[i], "winget.exe");
                    if (File.Exists(exe)) return wingetPathCache = exe;
                }
            }
            catch { }
            return null;
        }

        private bool InstallViaWinget(string packageId, string source, int timeoutSec)
        {
            string exe = FindWinget();
            if (exe == null)
            {
                LogMessage("Winget אינו זמין במחשב זה.");
                return false;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = exe;
                psi.Arguments = string.Format("install --id {0} --exact --source {1} --silent --accept-package-agreements --accept-source-agreements", packageId, source);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;

                StringBuilder output = new StringBuilder();
                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.OutputDataReceived += (s, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
                    p.ErrorDataReceived += (s, e) => { if (e.Data != null) lock (output) output.AppendLine(e.Data); };
                    p.Start();
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();

                    if (!p.WaitForExit(timeoutSec * 1000))
                    {
                        try { p.Kill(); } catch { }
                        LogMessage(string.Format("Winget: פג הזמן בהתקנת {0}.", packageId));
                        return false;
                    }
                    p.WaitForExit();

                    int code = p.ExitCode;
                    string outStr;
                    lock (output) outStr = output.ToString();

                    bool ok = code == 0 ||
                              code == -1978335189 || // no applicable upgrade (already up to date)
                              code == -1978335135 || // package already installed
                              outStr.IndexOf("Successfully installed", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              outStr.IndexOf("already installed", StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!ok)
                    {
                        LogMessage(string.Format("Winget ({0}) נכשל: 0x{1:X8}", packageId, (uint)code));
                    }
                    return ok;
                }
            }
            catch (Exception ex)
            {
                LogMessage("הערת Winget: " + ex.Message);
                return false;
            }
        }

        // ===================== Auto-update from GitHub =====================
        public const string AppVersion = "2.0.3";
        private const string UpdateBaseUrl = "https://raw.githubusercontent.com/shaygiv12/shay-app/main/";
        private bool updateChecked;

        private static int[] ParseVersion(string v)
        {
            if (string.IsNullOrEmpty(v)) return null;
            v = v.Trim();
            string[] parts = v.Split('.');
            int[] nums = new int[Math.Max(3, parts.Length)];
            for (int i = 0; i < parts.Length; i++)
            {
                int n;
                if (!int.TryParse(new string(Array.FindAll(parts[i].ToCharArray(), char.IsDigit)), out n)) return null;
                nums[i] = n;
            }
            return nums;
        }

        private static bool IsRemoteNewer(string remote, string local)
        {
            int[] r = ParseVersion(remote), l = ParseVersion(local);
            if (r == null || l == null) return false;
            int len = Math.Max(r.Length, l.Length);
            for (int i = 0; i < len; i++)
            {
                int rv = i < r.Length ? r[i] : 0;
                int lv = i < l.Length ? l[i] : 0;
                if (rv != lv) return rv > lv;
            }
            return false;
        }

        // Checks GitHub for a newer version. manual=true shows messages even when up to date.
        private void CheckForUpdates(bool manual)
        {
            if (updateChecked && !manual) return;
            updateChecked = true;
            try
            {
                if (manual) LogMessage("בודק אם קיימת גרסה חדשה ב-GitHub...");
                string remote = HttpGetString(UpdateBaseUrl + "version.txt?t=" + DateTime.UtcNow.Ticks, 15000);
                if (string.IsNullOrEmpty(remote))
                {
                    if (manual) SafeInvoke(new Action(() => MessageBox.Show("לא ניתן לבדוק עדכונים כעת (אין חיבור או שהמאגר אינו זמין).", "בדיקת עדכון", MessageBoxButtons.OK, MessageBoxIcon.Information)));
                    return;
                }
                remote = remote.Trim();

                if (!IsRemoteNewer(remote, AppVersion))
                {
                    LogMessage(string.Format("הגרסה המותקנת ({0}) היא העדכנית ביותר.", AppVersion));
                    if (manual) SafeInvoke(new Action(() => MessageBox.Show(string.Format("אתה מריץ את הגרסה העדכנית ביותר ({0}).", AppVersion), "אין עדכון", MessageBoxButtons.OK, MessageBoxIcon.Information)));
                    return;
                }

                LogMessage(string.Format("🔔 נמצאה גרסה חדשה: {0} (מותקן: {1}).", remote, AppVersion));
                if (isInstalling)
                {
                    LogMessage("העדכון יוצע שוב בפתיחה הבאה (התקנה פועלת כעת).");
                    return;
                }
                // Must wait for the answer: Invoke (synchronous), not BeginInvoke
                DialogResult ans = DialogResult.No;
                if (this.IsDisposed) return;
                this.Invoke(new Action(() => {
                    ans = MessageBox.Show(this,
                        string.Format("נמצאה גרסה חדשה של SHAY APP!\n\nגרסה חדשה: {0}\nגרסה נוכחית: {1}\n\nלהוריד ולעדכן כעת?", remote, AppVersion),
                        "עדכון זמין", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                }));
                if (ans != DialogResult.Yes)
                {
                    LogMessage("העדכון נדחה על ידי המשתמש.");
                    return;
                }

                DownloadAndApplyUpdate(remote);
            }
            catch (Exception ex)
            {
                LogMessage("הערת עדכון: " + ex.Message);
                if (manual) SafeInvoke(new Action(() => MessageBox.Show("שגיאה בבדיקת עדכון: " + ex.Message, "בדיקת עדכון", MessageBoxButtons.OK, MessageBoxIcon.Error)));
            }
        }

        private bool DownloadRaw(string url, string dest)
        {
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = BrowserUserAgent;
                req.AllowAutoRedirect = true;
                req.Timeout = 30000;
                req.ReadWriteTimeout = 60000;
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (Stream rs = resp.GetResponseStream())
                using (FileStream fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] buf = new byte[256 * 1024];
                    int read;
                    while ((read = rs.Read(buf, 0, buf.Length)) > 0) fs.Write(buf, 0, read);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogMessage("שגיאה בהורדת העדכון: " + ex.Message);
                return false;
            }
        }

        private void DownloadAndApplyUpdate(string newVersion)
        {
            LogMessage("מוריד את הגרסה החדשה...");
            SafeInvoke(new Action(() => { if (lblOverallStatus != null) lblOverallStatus.Text = "מוריד עדכון..."; }));

            string newExe = Path.Combine(tempDownloadDir, "SHAY_APP_update.exe");
            try { if (File.Exists(newExe)) File.Delete(newExe); } catch { }

            if (!DownloadRaw(UpdateBaseUrl + "SHAY_APP.exe?t=" + DateTime.UtcNow.Ticks, newExe) || !IsValidInstallerFile(newExe))
            {
                LogMessage("❌ הורדת העדכון נכשלה.");
                SafeInvoke(new Action(() => MessageBox.Show("הורדת העדכון נכשלה. נסה שוב מאוחר יותר.", "עדכון", MessageBoxButtons.OK, MessageBoxIcon.Error)));
                return;
            }

            string currentExe = Application.ExecutablePath;
            string bat = Path.Combine(tempDownloadDir, "shay_update.bat");
            string script =
                "@echo off\r\n" +
                "chcp 65001 >nul\r\n" +
                "ping 127.0.0.1 -n 2 >nul\r\n" +
                ":wait\r\n" +
                "tasklist /fi \"imagename eq " + Path.GetFileName(currentExe) + "\" | find /i \"" + Path.GetFileName(currentExe) + "\" >nul && (ping 127.0.0.1 -n 2 >nul & goto wait)\r\n" +
                "set /a tries=0\r\n" +
                ":copy\r\n" +
                "copy /y \"" + newExe + "\" \"" + currentExe + "\" >nul 2>&1\r\n" +
                "if errorlevel 1 (set /a tries+=1 & if %tries% lss 15 (ping 127.0.0.1 -n 2 >nul & goto copy))\r\n" +
                "start \"\" \"" + currentExe + "\"\r\n" +
                "del \"" + newExe + "\" >nul 2>&1\r\n" +
                "del \"%~f0\" >nul 2>&1\r\n";
            File.WriteAllText(bat, script, new UTF8Encoding(false));

            LogMessage("✅ העדכון הורד. התוכנה תיסגר ותיפתח מחדש בגרסה החדשה...");
            SafeInvoke(new Action(() => {
                MessageBox.Show(string.Format("הגרסה {0} הורדה בהצלחה.\nהתוכנה תיסגר ותיפתח מחדש בגרסה המעודכנת.", newVersion), "מעדכן כעת", MessageBoxButtons.OK, MessageBoxIcon.Information);
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c \"" + bat + "\"");
                    psi.CreateNoWindow = true;
                    psi.UseShellExecute = false;
                    psi.WorkingDirectory = tempDownloadDir;
                    Process.Start(psi);
                }
                catch (Exception ex) { LogMessage("שגיאה בהפעלת מעדכן: " + ex.Message); }
                Application.Exit();
            }));
        }

        [STAThread]
        public static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show("אירעה שגיאה:\n\n" + ex.ToString(), "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Rounded "pill" status badge. BackColor = pill color.
    public class PillLabel : Label
    {
        public Color SurfaceColor = Color.White;
        public PillLabel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(SurfaceColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float rad = Math.Min(r.Height, 16f);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(r.X, r.Y, rad, rad, 180, 90);
                path.AddArc(r.Right - rad, r.Y, rad, rad, 270, 90);
                path.AddArc(r.Right - rad, r.Bottom - rad, rad, rad, 0, 90);
                path.AddArc(r.X, r.Bottom - rad, rad, rad, 90, 90);
                path.CloseFigure();
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft);
        }
    }

    // Flat rounded button with hover effect
    public class RoundButton : Button
    {
        private bool hover;
        public Color SurfaceColor = Color.White;
        public RoundButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }
        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(SurfaceColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color c = BackColor;
            if (!Enabled) c = Color.FromArgb(148, 163, 184);
            else if (hover) c = ControlPaint.Dark(c, 0.08f);
            RectangleF r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float rad = 14f;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(r.X, r.Y, rad, rad, 180, 90);
                path.AddArc(r.Right - rad, r.Y, rad, rad, 270, 90);
                path.AddArc(r.Right - rad, r.Bottom - rad, rad, rad, 0, 90);
                path.AddArc(r.X, r.Bottom - rad, rad, rad, 90, 90);
                path.CloseFigure();
                using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.RightToLeft);
        }
    }

    // Rounded gradient progress bar
    public class RoundProgress : Control
    {
        private int val;
        public int Value { get { return val; } set { int v = Math.Max(0, Math.Min(100, value)); if (v != val) { val = v; Invalidate(); } } }
        public Color BarColor = Color.FromArgb(16, 185, 129);
        public Color TrackColor = Color.FromArgb(226, 232, 240);
        public RoundProgress()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = 16;
        }
        private static GraphicsPath RoundPath(RectangleF r, float d)
        {
            GraphicsPath p = new GraphicsPath();
            if (d > r.Height) d = r.Height;
            if (d > r.Width) d = r.Width;
            if (d < 2) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 90, 180);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            p.CloseFigure();
            return p;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (Parent != null) g.Clear(Parent.BackColor);
            RectangleF r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (GraphicsPath track = RoundPath(r, Height))
            using (SolidBrush b = new SolidBrush(TrackColor))
                g.FillPath(b, track);
            float w = (Width - 1) * (val / 100f);
            if (w > 3)
            {
                RectangleF fr = new RectangleF(0, 0, w, Height - 1);
                using (GraphicsPath fp = RoundPath(fr, Height))
                using (LinearGradientBrush lg = new LinearGradientBrush(new RectangleF(0, 0, Width, Height), Color.FromArgb(52, 211, 153), BarColor, LinearGradientMode.Horizontal))
                    g.FillPath(lg, fp);
            }
        }
    }

    public static class ControlExtensions
    {
        public static void PerformControlClick(this Control control)
        {
            if (control == null) return;
            Panel parentPanel = control.Parent as Panel;
            if (parentPanel != null)
            {
                foreach (Control c in parentPanel.Controls)
                {
                    CheckBox cb = c as CheckBox;
                    if (cb != null && cb.Enabled)
                    {
                        cb.Checked = !cb.Checked;
                        break;
                    }
                }
            }
        }
    }
}
