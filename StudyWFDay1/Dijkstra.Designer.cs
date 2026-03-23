namespace StudyWFDay1
{
    partial class Dijkstra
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
            StartProgram = new Button();
            Title = new Label();
            StartInputBox = new TextBox();
            EndInputBox = new TextBox();
            KETQUA = new RichTextBox();
            SuspendLayout();
            // 
            // StartProgram
            // 
            StartProgram.Location = new Point(555, 293);
            StartProgram.Name = "StartProgram";
            StartProgram.Size = new Size(161, 81);
            StartProgram.TabIndex = 1;
            StartProgram.Text = "Start";
            StartProgram.UseVisualStyleBackColor = true;
            StartProgram.Click += StartProgram_Click;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI", 20F);
            Title.Location = new Point(259, 29);
            Title.Name = "Title";
            Title.Size = new Size(208, 72);
            Title.TabIndex = 2;
            Title.Text = "Dijkstra";
            // 
            // StartInputBox
            // 
            StartInputBox.BackColor = SystemColors.Info;
            StartInputBox.Location = new Point(577, 102);
            StartInputBox.Name = "StartInputBox";
            StartInputBox.Size = new Size(100, 39);
            StartInputBox.TabIndex = 3;
            StartInputBox.TextAlign = HorizontalAlignment.Center;
            // 
            // EndInputBox
            // 
            EndInputBox.BackColor = SystemColors.Info;
            EndInputBox.Location = new Point(577, 203);
            EndInputBox.Name = "EndInputBox";
            EndInputBox.Size = new Size(100, 39);
            EndInputBox.TabIndex = 4;
            EndInputBox.TextAlign = HorizontalAlignment.Center;
            // 
            // KETQUA
            // 
            KETQUA.Location = new Point(-2, 778);
            KETQUA.Name = "KETQUA";
            KETQUA.Size = new Size(737, 124);
            KETQUA.TabIndex = 5;
            KETQUA.Text = "";
            // 
            // Dijkstra
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download;
            ClientSize = new Size(737, 903);
            Controls.Add(KETQUA);
            Controls.Add(EndInputBox);
            Controls.Add(StartInputBox);
            Controls.Add(Title);
            Controls.Add(StartProgram);
            Name = "Dijkstra";
            Text = "Form1";
            Load += Form1_Load;
            Click += System;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button StartProgram;
        private Label Title;
        private TextBox StartInputBox;
        private TextBox EndInputBox;
        private RichTextBox KETQUA;
    }
}
