namespace baza_uchet
{
    internal static class FormNavigation
    {
        public static DialogResult ShowDialog(Form owner, Form dialog)
        {
            dialog.StartPosition = FormStartPosition.CenterScreen;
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
                    owner.Activate();
                }
            }
        }
    }
}
