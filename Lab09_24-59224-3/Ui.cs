using System.Drawing;
using System.Windows.Forms;

namespace Lab09
{
    public static class Ui
    {
        public static void Setup(Form f, string title, int width, int height)
        {
            f.Text = title;
            f.ClientSize = new Size(width, height);
            f.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void Place(Control c, int x, int y, int width, int height = 28)
        {
            c.Location = new Point(x, y);
            c.Size = new Size(width, height);
        }

        public static void AddLabel(Control input, string text)
        {
            Label l = new Label { Text = text, AutoSize = true };
            input.Parent.Controls.Add(l);
            l.Location = new Point(input.Left - l.PreferredWidth - 8, input.Top + 3);
        }
    }
}