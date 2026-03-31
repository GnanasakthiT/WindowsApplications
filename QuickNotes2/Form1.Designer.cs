namespace QuickNotes2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainTextBox = new RichTextBox();
            SuspendLayout();
            // 
            // MainTextBox
            // 
            MainTextBox.BackColor = SystemColors.WindowText;
            MainTextBox.Dock = DockStyle.Fill;
            MainTextBox.Font = new Font("Courier New", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MainTextBox.ForeColor = SystemColors.Window;
            MainTextBox.Location = new Point(0, 0);
            MainTextBox.Name = "MainTextBox";
            MainTextBox.Size = new Size(528, 522);
            MainTextBox.TabIndex = 0;
            MainTextBox.Text = "";
            MainTextBox.TextChanged += MainTextBox_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(528, 522);
            Controls.Add(MainTextBox);
            ForeColor = SystemColors.ControlLight;
            KeyPreview = true;
            Name = "Form1";
            Text = "QuickNotes";
            TopMost = true;
            FormClosing += Form1_FormClosing;
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            ResumeLayout(false);
        }

        #endregion

        private RichTextBox MainTextBox;
    }
}
