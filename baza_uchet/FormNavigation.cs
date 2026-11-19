namespace baza_uchet
{
    internal static class FormNavigation
    {
        public static DialogResult ShowDialog(Form owner, Form dialog)
        {
            FormWindowState ownerState = owner.WindowState;
            dialog.StartPosition = FormStartPosition.CenterScreen;
            Rectangle area = Screen.FromControl(owner).WorkingArea;
            if (dialog.Width > area.Width || dialog.Height > area.Height)
            {
                dialog.MinimumSize = new Size(Math.Min(dialog.MinimumSize.Width, area.Width),
                    Math.Min(dialog.MinimumSize.Height, area.Height));
                dialog.Size = new Size(Math.Min(dialog.Width, area.Width), Math.Min(dialog.Height, area.Height));
                dialog.AutoScroll = true;
            }
            if (ownerState == FormWindowState.Maximized && dialog.MaximizeBox &&
                dialog.FormBorderStyle == FormBorderStyle.Sizable)
                dialog.WindowState = FormWindowState.Maximized;

            owner.Hide();
            try
            {
                return dialog.ShowDialog(owner);
            }
            finally
            {
                if (!owner.IsDisposed && !owner.Disposing)
                {
                    owner.Show();
                    if (ownerState == FormWindowState.Maximized || owner.WindowState != ownerState)
                        owner.WindowState = ownerState;
                    owner.Activate();
                }
            }
        }
    }
}
