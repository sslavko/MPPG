using System;
namespace MPPG
{
    internal partial class LoadingForm : Form
    {
        public LoadingForm()
        {
            InitializeComponent();
        }

        public static async Task<T> RunAsync<T>(Form owner, Func<T> operation)
        {
            using var loadingForm = new LoadingForm();

            loadingForm.Show(owner);
            owner.Enabled = false;

            try
            {
                await Task.Yield();
                return await Task.Run(operation);
            }
            finally
            {
                loadingForm.Close();
                owner.Enabled = true;
                owner.BringToFront();
                owner.Activate();
            }
        }
    }
}
