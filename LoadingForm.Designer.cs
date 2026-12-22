namespace MPPG
{
    partial class LoadingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label loadingMessage;
        private System.Windows.Forms.ProgressBar loadingProgressBar;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            loadingMessage = new Label();
            loadingProgressBar = new ProgressBar();
            SuspendLayout();
            // 
            // loadingMessage
            // 
            loadingMessage.AutoSize = true;
            loadingMessage.Location = new Point(20, 20);
            loadingMessage.Name = "loadingMessage";
            loadingMessage.Size = new Size(239, 20);
            loadingMessage.TabIndex = 0;
            loadingMessage.Text = "Data is being loaded, please wait...";
            // 
            // loadingProgressBar
            // 
            loadingProgressBar.Location = new Point(20, 55);
            loadingProgressBar.MarqueeAnimationSpeed = 30;
            loadingProgressBar.Name = "loadingProgressBar";
            loadingProgressBar.Size = new Size(320, 20);
            loadingProgressBar.Style = ProgressBarStyle.Marquee;
            loadingProgressBar.TabIndex = 1;
            // 
            // LoadingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 105);
            ControlBox = false;
            Controls.Add(loadingProgressBar);
            Controls.Add(loadingMessage);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoadingForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loading";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}