namespace MPPG
{
    partial class Offset
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            btnOk = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            offsetX = new NumericUpDown();
            offsetY = new NumericUpDown();
            offsetZ = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)offsetX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)offsetY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)offsetZ).BeginInit();
            SuspendLayout();
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(160, 100);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 7;
            btnOk.Text = "&OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(241, 100);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 36);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 1;
            label1.Text = "X:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(134, 36);
            label2.Name = "label2";
            label2.Size = new Size(17, 15);
            label2.TabIndex = 3;
            label2.Text = "Y:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(231, 36);
            label3.Name = "label3";
            label3.Size = new Size(17, 15);
            label3.TabIndex = 5;
            label3.Text = "Z:";
            // 
            // offsetX
            // 
            offsetX.DecimalPlaces = 1;
            offsetX.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            offsetX.Location = new Point(57, 34);
            offsetX.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            offsetX.Name = "offsetX";
            offsetX.Size = new Size(62, 23);
            offsetX.TabIndex = 2;
            offsetX.TextAlign = HorizontalAlignment.Right;
            // 
            // offsetY
            // 
            offsetY.DecimalPlaces = 1;
            offsetY.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            offsetY.Location = new Point(157, 34);
            offsetY.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            offsetY.Name = "offsetY";
            offsetY.Size = new Size(62, 23);
            offsetY.TabIndex = 4;
            offsetY.TextAlign = HorizontalAlignment.Right;
            // 
            // offsetZ
            // 
            offsetZ.DecimalPlaces = 1;
            offsetZ.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            offsetZ.Location = new Point(254, 34);
            offsetZ.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            offsetZ.Name = "offsetZ";
            offsetZ.Size = new Size(62, 23);
            offsetZ.TabIndex = 6;
            offsetZ.TextAlign = HorizontalAlignment.Right;
            // 
            // Offset
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(341, 140);
            Controls.Add(offsetZ);
            Controls.Add(offsetY);
            Controls.Add(offsetX);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Offset";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "DICOM Offset";
            ((System.ComponentModel.ISupportInitialize)offsetX).EndInit();
            ((System.ComponentModel.ISupportInitialize)offsetY).EndInit();
            ((System.ComponentModel.ISupportInitialize)offsetZ).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOk;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown offsetX;
        private NumericUpDown offsetY;
        private NumericUpDown offsetZ;
    }
}