namespace WinFormsApp9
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
            button1 = new Button();
            Scombo = new ComboBox();
            Dcombo = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(75, 270);
            button1.Name = "button1";
            button1.Size = new Size(146, 52);
            button1.TabIndex = 0;
            button1.Text = "Convert";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Scombo
            // 
            Scombo.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Scombo.FormattingEnabled = true;
            Scombo.Location = new Point(178, 66);
            Scombo.Name = "Scombo";
            Scombo.Size = new Size(121, 48);
            Scombo.TabIndex = 1;
            // 
            // Dcombo
            // 
            Dcombo.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Dcombo.FormattingEnabled = true;
            Dcombo.Location = new Point(178, 130);
            Dcombo.Name = "Dcombo";
            Dcombo.Size = new Size(121, 48);
            Dcombo.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(58, 69);
            label1.Name = "label1";
            label1.Size = new Size(83, 40);
            label1.TabIndex = 3;
            label1.Text = "From";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(58, 130);
            label2.Name = "label2";
            label2.Size = new Size(46, 40);
            label2.TabIndex = 4;
            label2.Text = "To";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(75, 210);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(224, 46);
            textBox1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(312, 276);
            label3.Name = "label3";
            label3.Size = new Size(97, 40);
            label3.TabIndex = 6;
            label3.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(718, 450);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Dcombo);
            Controls.Add(Scombo);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private ComboBox Scombo;
        private ComboBox Dcombo;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
    }
}