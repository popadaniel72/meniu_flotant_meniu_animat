namespace meniu_flotant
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
            label1 = new Label();
            pentru_obiect1 = new ContextMenuStrip(components);
            info1ToolStripMenuItem = new ToolStripMenuItem();
            ceva1ToolStripMenuItem = new ToolStripMenuItem();
            altceva1ToolStripMenuItem = new ToolStripMenuItem();
            obiectul2 = new PictureBox();
            pentruObiectul2 = new ContextMenuStrip(components);
            optiunea1ToolStripMenuItem = new ToolStripMenuItem();
            optiunea2ToolStripMenuItem = new ToolStripMenuItem();
            pentru_obiect1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)obiectul2).BeginInit();
            pentruObiectul2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ContextMenuStrip = pentru_obiect1;
            label1.Location = new Point(121, 52);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 0;
            label1.Text = "Obiectul1";
            // 
            // pentru_obiect1
            // 
            pentru_obiect1.ImageScalingSize = new Size(20, 20);
            pentru_obiect1.Items.AddRange(new ToolStripItem[] { info1ToolStripMenuItem, ceva1ToolStripMenuItem, altceva1ToolStripMenuItem });
            pentru_obiect1.Name = "pentru_obiect1";
            pentru_obiect1.Size = new Size(136, 76);
            // 
            // info1ToolStripMenuItem
            // 
            info1ToolStripMenuItem.Name = "info1ToolStripMenuItem";
            info1ToolStripMenuItem.Size = new Size(135, 24);
            info1ToolStripMenuItem.Text = "Info1";
            info1ToolStripMenuItem.Click += info1ToolStripMenuItem_Click;
            // 
            // ceva1ToolStripMenuItem
            // 
            ceva1ToolStripMenuItem.Name = "ceva1ToolStripMenuItem";
            ceva1ToolStripMenuItem.Size = new Size(135, 24);
            ceva1ToolStripMenuItem.Text = "Ceva1";
            ceva1ToolStripMenuItem.Click += ceva1ToolStripMenuItem_Click;
            // 
            // altceva1ToolStripMenuItem
            // 
            altceva1ToolStripMenuItem.Name = "altceva1ToolStripMenuItem";
            altceva1ToolStripMenuItem.Size = new Size(135, 24);
            altceva1ToolStripMenuItem.Text = "Altceva1";
            // 
            // obiectul2
            // 
            obiectul2.ContextMenuStrip = pentruObiectul2;
            obiectul2.Image = Properties.Resources.gembooth;
            obiectul2.Location = new Point(390, 81);
            obiectul2.Name = "obiectul2";
            obiectul2.Size = new Size(225, 148);
            obiectul2.TabIndex = 1;
            obiectul2.TabStop = false;
            obiectul2.MouseEnter += obiectul2_MouseEnter;
            // 
            // pentruObiectul2
            // 
            pentruObiectul2.ImageScalingSize = new Size(20, 20);
            pentruObiectul2.Items.AddRange(new ToolStripItem[] { optiunea1ToolStripMenuItem, optiunea2ToolStripMenuItem });
            pentruObiectul2.Name = "pentruObiectul2";
            pentruObiectul2.Size = new Size(152, 52);
            // 
            // optiunea1ToolStripMenuItem
            // 
            optiunea1ToolStripMenuItem.Name = "optiunea1ToolStripMenuItem";
            optiunea1ToolStripMenuItem.Size = new Size(151, 24);
            optiunea1ToolStripMenuItem.Text = "Optiunea1";
            optiunea1ToolStripMenuItem.Click += optiunea1ToolStripMenuItem_Click;
            // 
            // optiunea2ToolStripMenuItem
            // 
            optiunea2ToolStripMenuItem.Name = "optiunea2ToolStripMenuItem";
            optiunea2ToolStripMenuItem.Size = new Size(151, 24);
            optiunea2ToolStripMenuItem.Text = "Optiunea 2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(obiectul2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            pentru_obiect1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)obiectul2).EndInit();
            pentruObiectul2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ContextMenuStrip pentru_obiect1;
        private ToolStripMenuItem info1ToolStripMenuItem;
        private ToolStripMenuItem ceva1ToolStripMenuItem;
        private ToolStripMenuItem altceva1ToolStripMenuItem;
        private PictureBox obiectul2;
        private ContextMenuStrip pentruObiectul2;
        private ToolStripMenuItem optiunea1ToolStripMenuItem;
        private ToolStripMenuItem optiunea2ToolStripMenuItem;
    }
}
