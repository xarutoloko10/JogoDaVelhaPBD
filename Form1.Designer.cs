namespace JogoDaVelhaNoForms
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
            labelInfo = new Label();
            btnStart = new Button();
            a1 = new Button();
            a2 = new Button();
            a3 = new Button();
            b3 = new Button();
            b2 = new Button();
            b1 = new Button();
            c3 = new Button();
            c2 = new Button();
            c1 = new Button();
            SuspendLayout();
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(268, 94);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(255, 15);
            labelInfo.TabIndex = 0;
            labelInfo.Text = "Clique em Iniciar para comecar o jogo da velha";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(358, 57);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 1;
            btnStart.Text = "Iniciar";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // a1
            // 
            a1.Enabled = false;
            a1.Location = new Point(260, 130);
            a1.Name = "a1";
            a1.Size = new Size(69, 50);
            a1.TabIndex = 2;
            a1.UseVisualStyleBackColor = true;
            a1.Click += a1_Click;
            // 
            // a2
            // 
            a2.Enabled = false;
            a2.Location = new Point(360, 130);
            a2.Name = "a2";
            a2.Size = new Size(69, 50);
            a2.TabIndex = 3;
            a2.UseVisualStyleBackColor = true;
            a2.Click += a2_Click;
            // 
            // a3
            // 
            a3.Enabled = false;
            a3.Location = new Point(460, 130);
            a3.Name = "a3";
            a3.Size = new Size(69, 50);
            a3.TabIndex = 4;
            a3.UseVisualStyleBackColor = true;
            a3.Click += a3_Click;
            // 
            // b3
            // 
            b3.Enabled = false;
            b3.Location = new Point(460, 210);
            b3.Name = "b3";
            b3.Size = new Size(69, 50);
            b3.TabIndex = 7;
            b3.UseVisualStyleBackColor = true;
            b3.Click += b3_Click;
            // 
            // b2
            // 
            b2.Enabled = false;
            b2.Location = new Point(360, 210);
            b2.Name = "b2";
            b2.Size = new Size(69, 50);
            b2.TabIndex = 6;
            b2.UseVisualStyleBackColor = true;
            b2.Click += b2_Click;
            // 
            // b1
            // 
            b1.Enabled = false;
            b1.Location = new Point(260, 210);
            b1.Name = "b1";
            b1.Size = new Size(69, 50);
            b1.TabIndex = 5;
            b1.UseVisualStyleBackColor = true;
            b1.Click += b1_Click;
            // 
            // c3
            // 
            c3.Enabled = false;
            c3.Location = new Point(460, 290);
            c3.Name = "c3";
            c3.Size = new Size(69, 50);
            c3.TabIndex = 10;
            c3.UseVisualStyleBackColor = true;
            c3.Click += c3_Click;
            // 
            // c2
            // 
            c2.Enabled = false;
            c2.Location = new Point(360, 290);
            c2.Name = "c2";
            c2.Size = new Size(69, 50);
            c2.TabIndex = 9;
            c2.UseVisualStyleBackColor = true;
            c2.Click += c2_Click;
            // 
            // c1
            // 
            c1.Enabled = false;
            c1.Location = new Point(260, 290);
            c1.Name = "c1";
            c1.Size = new Size(69, 50);
            c1.TabIndex = 8;
            c1.UseVisualStyleBackColor = true;
            c1.Click += c1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(c3);
            Controls.Add(c2);
            Controls.Add(c1);
            Controls.Add(b3);
            Controls.Add(b2);
            Controls.Add(b1);
            Controls.Add(a3);
            Controls.Add(a2);
            Controls.Add(a1);
            Controls.Add(btnStart);
            Controls.Add(labelInfo);
            Name = "Form1";
            Text = "Jogo da Velha";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelInfo;
        private Button btnStart;
        private Button a1;
        private Button a2;
        private Button a3;
        private Button b3;
        private Button b2;
        private Button b1;
        private Button c3;
        private Button c2;
        private Button c1;
    }
}
