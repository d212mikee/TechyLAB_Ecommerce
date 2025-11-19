namespace TechyLAB_project
{
    partial class SetCPUequivalent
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
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label17 = new Label();
            listView1 = new ListView();
            label4 = new Label();
            button1 = new Button();
            label5 = new Label();
            button2 = new Button();
            label6 = new Label();
            listView2 = new ListView();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 35, 58);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-142, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1389, 78);
            panel1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(749, 19);
            label2.Name = "label2";
            label2.Size = new Size(337, 35);
            label2.TabIndex = 4;
            label2.Text = "Assign Equivalent CPU";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(39, 35, 58);
            label1.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(208, 19);
            label1.Name = "label1";
            label1.Size = new Size(153, 39);
            label1.TabIndex = 1;
            label1.Text = "TechyLAB";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(69, 96);
            label3.Name = "label3";
            label3.Size = new Size(77, 28);
            label3.TabIndex = 36;
            label3.Text = "CPU :";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(152, 96);
            label17.Name = "label17";
            label17.Size = new Size(96, 28);
            label17.TabIndex = 66;
            label17.Text = "label17";
            // 
            // listView1
            // 
            listView1.Location = new Point(12, 171);
            listView1.Name = "listView1";
            listView1.Size = new Size(1081, 217);
            listView1.TabIndex = 72;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(433, 140);
            label4.Name = "label4";
            label4.Size = new Size(211, 28);
            label4.TabIndex = 73;
            label4.Text = "Available CPU'S :";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(220, 196, 142);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(650, 133);
            button1.Name = "button1";
            button1.Size = new Size(223, 35);
            button1.TabIndex = 74;
            button1.Text = "Assign as Equivalent CPU";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(289, 436);
            label5.Name = "label5";
            label5.Size = new Size(247, 28);
            label5.TabIndex = 75;
            label5.Text = "Equivalent CPU'S To";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(220, 196, 142);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(741, 429);
            button2.Name = "button2";
            button2.Size = new Size(223, 35);
            button2.TabIndex = 76;
            button2.Text = "Remove Selected";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(542, 436);
            label6.Name = "label6";
            label6.Size = new Size(81, 28);
            label6.TabIndex = 77;
            label6.Text = "label6";
            // 
            // listView2
            // 
            listView2.Location = new Point(12, 470);
            listView2.Name = "listView2";
            listView2.Size = new Size(1081, 217);
            listView2.TabIndex = 78;
            listView2.UseCompatibleStateImageBehavior = false;
            // 
            // SetCPUequivalent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 693);
            Controls.Add(listView2);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(listView1);
            Controls.Add(label17);
            Controls.Add(label3);
            Controls.Add(panel1);
            Name = "SetCPUequivalent";
            Text = "SetCPUequivalent";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label17;
        private ListView listView1;
        private Label label4;
        private Button button1;
        private Label label5;
        private Button button2;
        private Label label6;
        private ListView listView2;
    }
}