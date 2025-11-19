namespace TechyLAB_project
{
    partial class SetGPUequivalent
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
            listView2 = new ListView();
            label6 = new Label();
            button2 = new Button();
            label5 = new Label();
            button1 = new Button();
            label4 = new Label();
            listView1 = new ListView();
            label17 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 35, 58);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-142, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1389, 78);
            panel1.TabIndex = 79;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(749, 19);
            label2.Name = "label2";
            label2.Size = new Size(339, 35);
            label2.TabIndex = 4;
            label2.Text = "Assign Equivalent GPU";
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
            // listView2
            // 
            listView2.Location = new Point(12, 474);
            listView2.Name = "listView2";
            listView2.Size = new Size(1081, 217);
            listView2.TabIndex = 88;
            listView2.UseCompatibleStateImageBehavior = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(542, 440);
            label6.Name = "label6";
            label6.Size = new Size(81, 28);
            label6.TabIndex = 87;
            label6.Text = "label6";
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(220, 196, 142);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(741, 433);
            button2.Name = "button2";
            button2.Size = new Size(223, 35);
            button2.TabIndex = 86;
            button2.Text = "Remove Selected";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(289, 440);
            label5.Name = "label5";
            label5.Size = new Size(249, 28);
            label5.TabIndex = 85;
            label5.Text = "Equivalent GPU'S To";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(220, 196, 142);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(650, 137);
            button1.Name = "button1";
            button1.Size = new Size(223, 35);
            button1.TabIndex = 84;
            button1.Text = "Assign as Equivalent GPU";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(433, 144);
            label4.Name = "label4";
            label4.Size = new Size(213, 28);
            label4.TabIndex = 83;
            label4.Text = "Available GPU'S :";
            // 
            // listView1
            // 
            listView1.Location = new Point(12, 175);
            listView1.Name = "listView1";
            listView1.Size = new Size(1081, 217);
            listView1.TabIndex = 82;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(152, 100);
            label17.Name = "label17";
            label17.Size = new Size(96, 28);
            label17.TabIndex = 81;
            label17.Text = "label17";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS Reference Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(69, 100);
            label3.Name = "label3";
            label3.Size = new Size(79, 28);
            label3.TabIndex = 80;
            label3.Text = "GPU :";
            // 
            // SetGPUequivalent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 693);
            Controls.Add(panel1);
            Controls.Add(listView2);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(listView1);
            Controls.Add(label17);
            Controls.Add(label3);
            Name = "SetGPUequivalent";
            Text = "SetGPUequivalent";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private Label label1;
        private ListView listView2;
        private Label label6;
        private Button button2;
        private Label label5;
        private Button button1;
        private Label label4;
        private ListView listView1;
        private Label label17;
        private Label label3;
    }
}