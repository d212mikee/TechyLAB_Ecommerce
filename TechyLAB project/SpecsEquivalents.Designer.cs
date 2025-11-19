namespace TechyLAB_project
{
    partial class SpecsEquivalents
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button9 = new Button();
            listView1 = new ListView();
            tabPage2 = new TabPage();
            listView2 = new ListView();
            button1 = new Button();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(39, 35, 58);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-241, -4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1389, 76);
            panel1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(749, 19);
            label2.Name = "label2";
            label2.Size = new Size(274, 35);
            label2.TabIndex = 4;
            label2.Text = "Specs Equivalents";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(39, 35, 58);
            label1.Font = new Font("Tempus Sans ITC", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(290, 19);
            label1.Name = "label1";
            label1.Size = new Size(153, 39);
            label1.TabIndex = 1;
            label1.Text = "TechyLAB";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(33, 103);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1042, 431);
            tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button9);
            tabPage1.Controls.Add(listView1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1034, 398);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "CPU";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(220, 196, 142);
            button9.ForeColor = SystemColors.ActiveCaptionText;
            button9.Location = new Point(12, 99);
            button9.Name = "button9";
            button9.Size = new Size(94, 65);
            button9.TabIndex = 14;
            button9.Text = "Select CPU";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // listView1
            // 
            listView1.Location = new Point(116, 6);
            listView1.Name = "listView1";
            listView1.Size = new Size(902, 386);
            listView1.TabIndex = 0;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(listView2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1034, 398);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "GPU";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // listView2
            // 
            listView2.Location = new Point(113, 12);
            listView2.Name = "listView2";
            listView2.Size = new Size(902, 386);
            listView2.TabIndex = 1;
            listView2.UseCompatibleStateImageBehavior = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(220, 196, 142);
            button1.ForeColor = SystemColors.ActiveCaptionText;
            button1.Location = new Point(6, 181);
            button1.Name = "button1";
            button1.Size = new Size(94, 65);
            button1.TabIndex = 15;
            button1.Text = "Select GPU";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SpecsEquivalents
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 592);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Name = "SpecsEquivalents";
            Text = "SpecsEquivalents";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ListView listView1;
        private Button button9;
        private Label label2;
        private Button button1;
        private ListView listView2;
    }
}