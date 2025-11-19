namespace TechyLAB_project
{
    partial class OrderForm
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
            label4 = new Label();
            textBox1 = new TextBox();
            button3 = new Button();
            button1 = new Button();
            listView1 = new ListView();
            label3 = new Label();
            button8 = new Button();
            button6 = new Button();
            button5 = new Button();
            panel2 = new Panel();
            button4 = new Button();
            button7 = new Button();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            button2 = new Button();
            button9 = new Button();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(468, 212);
            label4.Name = "label4";
            label4.Size = new Size(91, 26);
            label4.TabIndex = 22;
            label4.Text = "Search:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(577, 212);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(666, 27);
            textBox1.TabIndex = 21;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(220, 196, 142);
            button3.ForeColor = SystemColors.ActiveCaptionText;
            button3.Location = new Point(389, 773);
            button3.Name = "button3";
            button3.Size = new Size(277, 38);
            button3.TabIndex = 20;
            button3.Text = "View Order Details";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(220, 196, 142);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(748, 773);
            button1.Name = "button1";
            button1.Size = new Size(292, 38);
            button1.TabIndex = 18;
            button1.Text = "Dispatch Order";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // listView1
            // 
            listView1.Location = new Point(389, 267);
            listView1.Name = "listView1";
            listView1.Size = new Size(1028, 486);
            listView1.TabIndex = 17;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(748, 114);
            label3.Name = "label3";
            label3.Size = new Size(230, 35);
            label3.TabIndex = 16;
            label3.Text = "Manage Orders";
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(220, 196, 142);
            button8.ForeColor = SystemColors.ActiveCaptionText;
            button8.Location = new Point(27, 440);
            button8.Name = "button8";
            button8.Size = new Size(212, 77);
            button8.TabIndex = 13;
            button8.Text = "Sales Overview";
            button8.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(220, 196, 142);
            button6.ForeColor = SystemColors.ActiveCaptionText;
            button6.Location = new Point(27, 312);
            button6.Name = "button6";
            button6.Size = new Size(212, 81);
            button6.TabIndex = 12;
            button6.Text = "Review Management";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(220, 196, 142);
            button5.ForeColor = SystemColors.ActiveCaptionText;
            button5.Location = new Point(27, 178);
            button5.Name = "button5";
            button5.Size = new Size(212, 79);
            button5.TabIndex = 11;
            button5.Text = "Order Management";
            button5.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(80, 81, 104);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Location = new Point(12, 128);
            panel2.Name = "panel2";
            panel2.Size = new Size(270, 695);
            panel2.TabIndex = 15;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(220, 196, 142);
            button4.ForeColor = SystemColors.ActiveCaptionText;
            button4.Location = new Point(27, 45);
            button4.Name = "button4";
            button4.Size = new Size(212, 77);
            button4.TabIndex = 10;
            button4.Text = "Product Management";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(212, 203, 152);
            button7.ForeColor = SystemColors.ActiveCaptionText;
            button7.Location = new Point(1335, 21);
            button7.Name = "button7";
            button7.Size = new Size(168, 38);
            button7.TabIndex = 5;
            button7.Text = "My Account";
            button7.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(868, 24);
            label2.Name = "label2";
            label2.Size = new Size(255, 35);
            label2.TabIndex = 2;
            label2.Text = "Employee's Page";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(39, 35, 58);
            label1.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(115, 23);
            label1.Name = "label1";
            label1.Size = new Size(153, 39);
            label1.TabIndex = 1;
            label1.Text = "TechyLAB";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 35, 58);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-61, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1587, 83);
            panel1.TabIndex = 14;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(220, 196, 142);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(1298, 143);
            button2.Name = "button2";
            button2.Size = new Size(144, 57);
            button2.TabIndex = 23;
            button2.Text = "Order History";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(220, 196, 142);
            button9.ForeColor = SystemColors.ActiveCaptionText;
            button9.Location = new Point(1125, 773);
            button9.Name = "button9";
            button9.Size = new Size(292, 38);
            button9.TabIndex = 24;
            button9.Text = "Delivery (Driver's page)";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 239, 211);
            ClientSize = new Size(1465, 823);
            Controls.Add(button9);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(listView1);
            Controls.Add(label3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "OrderForm";
            Text = "OrderForm";
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label4;
        private TextBox textBox1;
        private Button button3;
        private Button button1;
        private ListView listView1;
        private Label label3;
        private Button button8;
        private Button button6;
        private Button button5;
        private Panel panel2;
        private Button button4;
        private Button button7;
        private Label label2;
        private Label label1;
        private Panel panel1;
        private Button button2;
        private Button button9;
    }
}