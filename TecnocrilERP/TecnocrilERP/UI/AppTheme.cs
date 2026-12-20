using System.Drawing;
using System.Windows.Forms;

namespace TecnocrilERP.UI
{
    public static class AppTheme
    {
        // Paleta corporativa Tecnocril
        public static readonly Color SidebarBg = Color.FromArgb(24, 38, 63);
        public static readonly Color SidebarHover = Color.FromArgb(37, 58, 94);
        public static readonly Color SidebarActive = Color.FromArgb(30, 111, 217);
        public static readonly Color SidebarText = Color.FromArgb(226, 232, 240);
        public static readonly Color SidebarMuted = Color.FromArgb(148, 163, 184);

        public static readonly Color PageBg = Color.FromArgb(244, 246, 250);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);
        public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Color Primary = Color.FromArgb(30, 111, 217);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Neutral = Color.FromArgb(100, 116, 139);

        public static readonly Font FontTitle = new Font("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font FontSubtitle = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font FontBodyBold = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.5f, FontStyle.Regular);

        public static Button CreateButton(string text, Color bg, int width = 110, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontBodyBold,
                Width = width,
                Height = height,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Button CreateSecondaryButton(string text, int width = 110, int height = 34)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = Color.White,
                ForeColor = TextPrimary,
                FlatStyle = FlatStyle.Flat,
                Font = FontBody,
                Width = width,
                Height = height,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }
    }
}
