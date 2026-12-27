namespace TMWinForms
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            textBox1 = new TextBox();
            treeView1 = new TreeView();
            button2 = new Button();
            textBox2 = new TextBox();
            button3 = new Button();
            treeView2 = new TreeView();
            button4 = new Button();
            checkBox1 = new CheckBox();
            timer1 = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(359, 406);
            button1.Name = "button1";
            button1.Size = new Size(125, 29);
            button1.TabIndex = 0;
            button1.Text = "Обновить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 409);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(228, 23);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(12, 12);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(472, 388);
            treeView1.TabIndex = 2;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // button2
            // 
            button2.Location = new Point(246, 406);
            button2.Name = "button2";
            button2.Size = new Size(107, 29);
            button2.TabIndex = 3;
            button2.Text = "Поиск";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(490, 12);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(322, 166);
            textBox2.TabIndex = 4;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button3
            // 
            button3.Location = new Point(490, 181);
            button3.Name = "button3";
            button3.Size = new Size(103, 29);
            button3.TabIndex = 6;
            button3.Text = "Ликвидировать";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // treeView2
            // 
            treeView2.Location = new Point(490, 244);
            treeView2.Name = "treeView2";
            treeView2.Size = new Size(322, 156);
            treeView2.TabIndex = 7;
            treeView2.AfterSelect += treeView2_AfterSelect;
            // 
            // button4
            // 
            button4.Location = new Point(560, 406);
            button4.Name = "button4";
            button4.Size = new Size(102, 29);
            button4.TabIndex = 8;
            button4.Text = "Ликвидировать";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(599, 185);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(117, 19);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Автоликвидация";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // timer1
            // 
            timer1.Interval = 3000;
            timer1.Tick += timer1_Tick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(599, 207);
            label1.Name = "label1";
            label1.Size = new Size(111, 15);
            label1.TabIndex = 10;
            label1.Text = "Мониторинг: выкл";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 450);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(button4);
            Controls.Add(treeView2);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(treeView1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private TreeView treeView1;
        private Button button2;
        private TextBox textBox2;
        private Button button3;
        private TreeView treeView2;
        private Button button4;
        private CheckBox checkBox1;
        private System.Windows.Forms.Timer timer1;
        private Label label1;
    }
}
