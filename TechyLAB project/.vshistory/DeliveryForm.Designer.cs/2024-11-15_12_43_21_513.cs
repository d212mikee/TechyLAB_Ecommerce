namespace TechyLAB_project
{
    partial class DeliveryForm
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
            listView1 = new ListView();
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // listView1
            // 
            listView1.Location = new Point(115, 142);
            listView1.Name = "listView1";
            listView1.Size = new Size(1038, 402);
            listView1.TabIndex = 86;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 35, 58);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-171, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1587, 94);
            panel1.TabIndex = 72;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(958, 24);
            label2.Name = "label2";
            label2.Size = new Size(213, 35);
            label2.TabIndex = 2;
            label2.Text = "Delivery Page";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(39, 35, 58);
            label1.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(198, 20);
            label1.Name = "label1";
            label1.Size = new Size(153, 39);
            label1.TabIndex = 1;
            label1.Text = "TechyLAB";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(220, 196, 142);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(930, 612);
            button1.Name = "button1";
            button1.Size = new Size(223, 47);
            button1.TabIndex = 78;
            button1.Text = "Return Page";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(220, 196, 142);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(544, 612);
            button2.Name = "button2";
            button2.Size = new Size(234, 47);
            button2.TabIndex = 87;
            button2.Text = "Mark as Delivered";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(220, 196, 142);
            button3.ForeColor = SystemColors.ActiveCaptionText;
            button3.Location = new Point(115, 612);
            button3.Name = "button3";
            button3.Size = new Size(234, 47);
            button3.TabIndex = 88;
            button3.Text = "Order Details";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // DeliveryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1271, 671);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(listView1);
            Controls.Add(panel1);
            Controls.Add(button1);
            Name = "DeliveryForm";
            Text = "DeliveryForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ListView listView1;
        private Panel panel1;
        private Label label2;
        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}