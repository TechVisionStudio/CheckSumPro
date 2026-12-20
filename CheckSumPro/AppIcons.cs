using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace CheckSumPro
{
    internal static class AppIcons
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(nint hIcon);

        public static Icon AppShield { get; } = CreateShieldIcon(Color.FromArgb(37, 99, 235), Color.White);
        public static Icon GenerateHash { get; } = CreateHashIcon(Color.FromArgb(29, 78, 216));
        public static Icon ScanHistory { get; } = CreateHistoryIcon(Color.FromArgb(13, 148, 136));
        public static Icon DbSettings { get; } = CreateDatabaseIcon(Color.FromArgb(109, 40, 217));
        public static Icon DuplicateFinder { get; } = CreateDuplicateIcon(Color.FromArgb(217, 119, 6));
        public static Icon QuickVerifier { get; } = CreateCheckIcon(Color.FromArgb(22, 163, 74));
        public static Icon About { get; } = CreateInfoIcon(Color.FromArgb(2, 132, 199));
        public static Icon UserGuide { get; } = CreateGuideIcon(Color.FromArgb(79, 70, 229));
        public static Icon CompareFolders { get; } = CreateCompareIcon(Color.FromArgb(147, 51, 234));
        public static Icon FolderWatcher { get; } = CreateEyeIcon(Color.FromArgb(234, 88, 12));
        public static Icon Dashboard { get; } = CreateDashboardIcon(Color.FromArgb(15, 118, 110));
        public static Icon Integration { get; } = CreateGearIcon(Color.FromArgb(71, 85, 105));

        private static Icon CreateShieldIcon(Color fill, Color accent)
        {
            return RenderIcon(g =>
            {
                using var path = new GraphicsPath();
                path.AddLine(16, 2, 29, 7);
                path.AddLine(29, 7, 29, 16);
                path.AddBezier(29, 23, 23, 28, 16, 30, 16, 30);
                path.AddBezier(16, 30, 9, 28, 3, 23, 3, 16);
                path.AddLine(3, 16, 3, 7);
                path.CloseFigure();

                using var brush = new SolidBrush(fill);
                using var pen = new Pen(Color.FromArgb(30, 64, 175), 1.5f);
                g.FillPath(brush, path);
                g.DrawPath(pen, path);

                using var checkPen = new Pen(accent, 3f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(checkPen, new[]
                {
                    new PointF(10f, 16.5f),
                    new PointF(14.5f, 21f),
                    new PointF(22.5f, 11.5f)
                });
            });
        }

        private static Icon CreateHashIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2.8f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                // Slanted '#' symbol
                g.DrawLine(pen, 13, 8, 11, 24);
                g.DrawLine(pen, 21, 8, 19, 24);
                g.DrawLine(pen, 8, 13, 24, 13);
                g.DrawLine(pen, 8, 19, 24, 19);
            });
        }

        private static Icon CreateHistoryIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2.4f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawEllipse(pen, 8, 8, 16, 16);
                g.DrawLine(pen, 16, 12, 16, 16);
                g.DrawLine(pen, 16, 16, 20, 18.5f);
            });
        }

        private static Icon CreateDatabaseIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2f);
                using var fill = new SolidBrush(Color.FromArgb(70, 255, 255, 255));
                // Cylinder body
                g.FillRectangle(fill, 8, 11, 16, 11);
                g.DrawLine(pen, 8, 11, 8, 22);
                g.DrawLine(pen, 24, 11, 24, 22);
                // Top ellipse
                g.FillEllipse(Brushes.White, 8, 8, 16, 5);
                // Middle & bottom arcs
                g.DrawArc(pen, 8, 14, 16, 5, 0, 180);
                g.DrawArc(pen, 8, 19.5f, 16, 5, 0, 180);
            });
        }

        private static Icon CreateDuplicateIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2f) { LineJoin = LineJoin.Round };
                using var backBrush = new SolidBrush(Color.FromArgb(90, 255, 255, 255));
                // Back sheet
                g.FillRectangle(backBrush, 8, 7, 11, 13);
                g.DrawRectangle(pen, 8, 7, 11, 13);
                // Front sheet
                using var frontBrush = new SolidBrush(bg);
                g.FillRectangle(frontBrush, 13, 12, 11, 13);
                g.DrawRectangle(pen, 13, 12, 11, 13);
            });
        }

        private static Icon CreateCheckIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 3.2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                g.DrawLines(pen, new[]
                {
                    new PointF(9.5f, 16.5f),
                    new PointF(14f, 21f),
                    new PointF(23f, 11f)
                });
            });
        }

        private static Icon CreateInfoIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                g.FillEllipse(Brushes.White, 14, 8, 4, 4);
                using var pen = new Pen(Color.White, 3.2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                g.DrawLine(pen, 16, 15.5f, 16, 23.5f);
            });
        }

        private static Icon CreateGuideIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                // Simple open book icon
                g.DrawPolygon(pen, new[]
                {
                    new PointF(7, 10),
                    new PointF(16, 12),
                    new PointF(16, 23),
                    new PointF(7, 21)
                });
                g.DrawPolygon(pen, new[]
                {
                    new PointF(25, 10),
                    new PointF(16, 12),
                    new PointF(16, 23),
                    new PointF(25, 21)
                });
            });
        }

        private static Icon CreateCompareIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                // Top arrow right
                g.DrawLine(pen, 8, 12, 23, 12);
                g.DrawLine(pen, 19, 8.5f, 23, 12);
                g.DrawLine(pen, 19, 15.5f, 23, 12);
                // Bottom arrow left
                g.DrawLine(pen, 24, 20, 9, 20);
                g.DrawLine(pen, 13, 16.5f, 9, 20);
                g.DrawLine(pen, 13, 23.5f, 9, 20);
            });
        }

        private static Icon CreateEyeIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2.2f);
                g.DrawArc(pen, 6, 10, 20, 14, 200, 140);
                g.DrawArc(pen, 6, 8, 20, 14, 20, 140);
                g.FillEllipse(Brushes.White, 12.5f, 12.5f, 7, 7);
            });
        }

        private static Icon CreateDashboardIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                g.FillRectangle(Brushes.White, 8, 8, 7, 7);
                g.FillRectangle(Brushes.White, 17, 8, 7, 7);
                g.FillRectangle(Brushes.White, 8, 17, 7, 7);
                g.FillRectangle(Brushes.White, 17, 17, 7, 7);
            });
        }

        private static Icon CreateGearIcon(Color bg)
        {
            return RenderIcon(g =>
            {
                FillRoundedBadge(g, bg);
                using var pen = new Pen(Color.White, 2.8f);
                g.DrawEllipse(pen, 10, 10, 12, 12);
                using var spoke = new Pen(Color.White, 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(spoke, 16, 6.5f, 16, 9.5f);
                g.DrawLine(spoke, 16, 22.5f, 16, 25.5f);
                g.DrawLine(spoke, 6.5f, 16, 9.5f, 16);
                g.DrawLine(spoke, 22.5f, 16, 25.5f, 16);
            });
        }

        private static void FillRoundedBadge(Graphics g, Color bg)
        {
            using var path = new GraphicsPath();
            const int r = 7;
            path.AddArc(2, 2, r * 2, r * 2, 180, 90);
            path.AddArc(30 - r * 2, 2, r * 2, r * 2, 270, 90);
            path.AddArc(30 - r * 2, 30 - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(2, 30 - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();

            using var brush = new SolidBrush(bg);
            g.FillPath(brush, path);
        }

        private static Icon RenderIcon(Action<Graphics> draw)
        {
            using var bitmap = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                draw(g);
            }

            nint hIcon = bitmap.GetHicon();
            try
            {
                using var temp = Icon.FromHandle(hIcon);
                return (Icon)temp.Clone();
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }
    }
}
