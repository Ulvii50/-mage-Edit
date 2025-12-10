namespace ImageEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            reset = new Button();
            save = new Button();
            selectImage = new Button();
            label1 = new Label();
            panel2 = new Panel();
            exit = new Button();
            sunny = new Button();
            natural = new Button();
            holy = new Button();
            freezing = new Button();
            dramatic = new Button();
            demonic = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(60, 60, 65);
            panel1.Controls.Add(reset);
            panel1.Controls.Add(save);
            panel1.Controls.Add(selectImage);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(938, 90);
            panel1.TabIndex = 0;
            // 
            // reset
            // 
            reset.BackColor = Color.FromArgb(80, 80, 85);
            reset.FlatAppearance.BorderSize = 0;
            reset.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 126, 34);
            reset.FlatStyle = FlatStyle.Flat;
            reset.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reset.Location = new Point(482, 30);
            reset.Name = "reset";
            reset.Size = new Size(194, 40);
            reset.TabIndex = 2;
            reset.Text = "Reset";
            reset.UseVisualStyleBackColor = false;
            reset.Click += reset_Click;
            // 
            // save
            // 
            save.BackColor = Color.FromArgb(80, 80, 85);
            save.FlatAppearance.BorderSize = 0;
            save.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 204, 113);
            save.FlatStyle = FlatStyle.Flat;
            save.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            save.Location = new Point(263, 29);
            save.Name = "save";
            save.Size = new Size(194, 40);
            save.TabIndex = 1;
            save.Text = "Save";
            save.UseVisualStyleBackColor = false;
            save.Click += save_Click;
            // 
            // selectImage
            // 
            selectImage.BackColor = Color.FromArgb(80, 80, 85);
            selectImage.FlatAppearance.BorderSize = 0;
            selectImage.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            selectImage.FlatStyle = FlatStyle.Flat;
            selectImage.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            selectImage.Location = new Point(47, 29);
            selectImage.Name = "selectImage";
            selectImage.Size = new Size(194, 40);
            selectImage.TabIndex = 0;
            selectImage.Text = "Select Image";
            selectImage.UseVisualStyleBackColor = false;
            selectImage.Click += selectImage_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(71, 17);
            label1.Name = "label1";
            label1.Size = new Size(128, 100);
            label1.TabIndex = 3;
            label1.Text = "Color \r\nFilters";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(55, 55, 60);
            panel2.Controls.Add(exit);
            panel2.Controls.Add(sunny);
            panel2.Controls.Add(natural);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(holy);
            panel2.Controls.Add(freezing);
            panel2.Controls.Add(dramatic);
            panel2.Controls.Add(demonic);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(712, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(269, 603);
            panel2.TabIndex = 1;
            // 
            // exit
            // 
            exit.BackColor = Color.FromArgb(70, 70, 75);
            exit.Dock = DockStyle.Bottom;
            exit.FlatAppearance.BorderSize = 0;
            exit.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 57, 43);
            exit.FlatStyle = FlatStyle.Flat;
            exit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.White;
            exit.Location = new Point(0, 553);
            exit.Name = "exit";
            exit.Size = new Size(269, 50);
            exit.TabIndex = 9;
            exit.Text = "Exit";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // sunny
            // 
            sunny.BackColor = Color.FromArgb(70, 70, 75);
            sunny.FlatAppearance.BorderSize = 0;
            sunny.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 126, 34);
            sunny.FlatStyle = FlatStyle.Flat;
            sunny.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sunny.ForeColor = Color.White;
            sunny.Location = new Point(5, 428);
            sunny.Name = "sunny";
            sunny.Size = new Size(258, 50);
            sunny.TabIndex = 8;
            sunny.Text = "Sunny";
            sunny.UseVisualStyleBackColor = false;
            sunny.Click += sunny_Click;
            // 
            // natural
            // 
            natural.BackColor = Color.FromArgb(70, 70, 75);
            natural.FlatAppearance.BorderSize = 0;
            natural.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 174, 96);
            natural.FlatStyle = FlatStyle.Flat;
            natural.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            natural.ForeColor = Color.White;
            natural.Location = new Point(5, 372);
            natural.Name = "natural";
            natural.Size = new Size(258, 50);
            natural.TabIndex = 7;
            natural.Text = "Natural";
            natural.UseVisualStyleBackColor = false;
            natural.Click += natural_Click;
            // 
            // holy
            // 
            holy.BackColor = Color.FromArgb(70, 70, 75);
            holy.FlatAppearance.BorderSize = 0;
            holy.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 196, 15);
            holy.FlatStyle = FlatStyle.Flat;
            holy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            holy.ForeColor = Color.White;
            holy.Location = new Point(5, 316);
            holy.Name = "holy";
            holy.Size = new Size(258, 50);
            holy.TabIndex = 6;
            holy.Text = "Holy";
            holy.UseVisualStyleBackColor = false;
            holy.Click += holy_Click;
            // 
            // freezing
            // 
            freezing.BackColor = Color.FromArgb(70, 70, 75);
            freezing.FlatAppearance.BorderSize = 0;
            freezing.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            freezing.FlatStyle = FlatStyle.Flat;
            freezing.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            freezing.ForeColor = Color.White;
            freezing.Location = new Point(5, 260);
            freezing.Name = "freezing";
            freezing.Size = new Size(258, 50);
            freezing.TabIndex = 5;
            freezing.Text = "Freezing";
            freezing.UseVisualStyleBackColor = false;
            freezing.Click += freezing_Click;
            // 
            // dramatic
            // 
            dramatic.BackColor = Color.FromArgb(70, 70, 75);
            dramatic.FlatAppearance.BorderSize = 0;
            dramatic.FlatAppearance.MouseOverBackColor = Color.FromArgb(142, 68, 173);
            dramatic.FlatStyle = FlatStyle.Flat;
            dramatic.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dramatic.ForeColor = Color.White;
            dramatic.Location = new Point(5, 204);
            dramatic.Name = "dramatic";
            dramatic.Size = new Size(258, 50);
            dramatic.TabIndex = 4;
            dramatic.Text = "Dramatic";
            dramatic.UseVisualStyleBackColor = false;
            dramatic.Click += dramatic_Click;
            // 
            // demonic
            // 
            demonic.BackColor = Color.FromArgb(70, 70, 75);
            demonic.FlatAppearance.BorderSize = 0;
            demonic.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 57, 43);
            demonic.FlatStyle = FlatStyle.Flat;
            demonic.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            demonic.ForeColor = Color.White;
            demonic.Location = new Point(5, 148);
            demonic.Name = "demonic";
            demonic.Size = new Size(258, 50);
            demonic.TabIndex = 0;
            demonic.Text = "Demonic";
            demonic.UseVisualStyleBackColor = false;
            demonic.Click += demonic_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(30, 30, 30);
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 90);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(711, 513);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(981, 603);
            ControlBox = false;
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Button selectImage;
        private Button reset;
        private Button save;
        private Label label1;
        private Button demonic;
        private Button exit;
        private Button sunny;
        private Button natural;
        private Button holy;
        private Button freezing;
        private Button dramatic;
    }
}
