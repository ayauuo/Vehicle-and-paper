using System.Drawing;
using System.Windows.Forms;

namespace Cloud_Invoice_Carrier;

/// <summary>Kiosk 用標籤機故障提示：大字、大按鈕，按確認關閉。</summary>
internal static class LabelPrinterFaultDialog
{
    public static void Show(IWin32Window? owner)
    {
        using var dlg = new Dialog();
        if (owner is Control control && control.IsHandleCreated)
        {
            dlg.StartPosition = FormStartPosition.Manual;
            dlg.Bounds = control is Form form ? form.Bounds : Screen.FromControl(control).Bounds;
            dlg.ShowDialog(owner);
            return;
        }

        dlg.StartPosition = FormStartPosition.CenterScreen;
        dlg.ShowDialog();
    }

    private sealed class Dialog : Form
    {
        public Dialog()
        {
            Text = "標籤機故障";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            KeyPreview = true;
            BackColor = Color.FromArgb(10, 10, 12);
            ForeColor = Color.White;
            ClientSize = new Size(900, 500);
            AutoScaleMode = AutoScaleMode.Dpi;

            var card = new Panel
            {
                Width = 720,
                Height = 340,
                BackColor = Color.FromArgb(32, 34, 40),
                Padding = new Padding(36, 32, 36, 28)
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(220, 70, 70), 3);
                e.Graphics.DrawRectangle(pen, 1, 1, card.Width - 3, card.Height - 3);
            };

            var message = new Label
            {
                Text = "標籤機故障" + Environment.NewLine + "請找工作人員協助",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Microsoft JhengHei UI", 28F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false
            };

            var confirm = new Button
            {
                Text = "確認",
                Dock = DockStyle.Bottom,
                Height = 76,
                Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            confirm.FlatAppearance.BorderSize = 0;
            confirm.Click += (_, _) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            card.Controls.Add(message);
            card.Controls.Add(confirm);
            Controls.Add(card);

            Resize += (_, _) => CenterCard(card);
            Load += (_, _) => CenterCard(card);
            KeyDown += (_, e) =>
            {
                if (e.KeyCode is Keys.Enter or Keys.Escape)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            AcceptButton = confirm;
        }

        private void CenterCard(Control card)
        {
            card.Left = Math.Max(0, (ClientSize.Width - card.Width) / 2);
            card.Top = Math.Max(0, (ClientSize.Height - card.Height) / 2);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BringToFront();
            Activate();
        }
    }
}
