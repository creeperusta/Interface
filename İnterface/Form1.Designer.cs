namespace İnterface
{
    partial class Form1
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
            this.name = new System.Windows.Forms.Label();
            this.surname = new System.Windows.Forms.Label();
            this.nametxt = new System.Windows.Forms.TextBox();
            this.surnametxt = new System.Windows.Forms.TextBox();
            this.plane = new System.Windows.Forms.Button();
            this.train = new System.Windows.Forms.Button();
            this.start = new System.Windows.Forms.Label();
            this.startbox = new System.Windows.Forms.ComboBox();
            this.comebox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.Location = new System.Drawing.Point(54, 131);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(58, 24);
            this.name.TabIndex = 0;
            this.name.Text = "Name";
            // 
            // surname
            // 
            this.surname.AutoSize = true;
            this.surname.Location = new System.Drawing.Point(54, 164);
            this.surname.Name = "surname";
            this.surname.Size = new System.Drawing.Size(83, 24);
            this.surname.TabIndex = 1;
            this.surname.Text = "Surname";
            // 
            // nametxt
            // 
            this.nametxt.Location = new System.Drawing.Point(143, 125);
            this.nametxt.Name = "nametxt";
            this.nametxt.Size = new System.Drawing.Size(141, 30);
            this.nametxt.TabIndex = 2;
            // 
            // surnametxt
            // 
            this.surnametxt.Location = new System.Drawing.Point(143, 164);
            this.surnametxt.Name = "surnametxt";
            this.surnametxt.Size = new System.Drawing.Size(141, 30);
            this.surnametxt.TabIndex = 3;
            // 
            // plane
            // 
            this.plane.Location = new System.Drawing.Point(179, 253);
            this.plane.Name = "plane";
            this.plane.Size = new System.Drawing.Size(263, 59);
            this.plane.TabIndex = 4;
            this.plane.Text = "traveling by plane";
            this.plane.UseVisualStyleBackColor = true;
            this.plane.Click += new System.EventHandler(this.plane_Click);
            // 
            // train
            // 
            this.train.Location = new System.Drawing.Point(179, 318);
            this.train.Name = "train";
            this.train.Size = new System.Drawing.Size(263, 59);
            this.train.TabIndex = 5;
            this.train.Text = "train travel";
            this.train.UseVisualStyleBackColor = true;
            this.train.Click += new System.EventHandler(this.train_Click);
            // 
            // start
            // 
            this.start.AutoSize = true;
            this.start.Location = new System.Drawing.Point(266, 38);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(51, 24);
            this.start.TabIndex = 6;
            this.start.Text = "start";
            // 
            // startbox
            // 
            this.startbox.FormattingEnabled = true;
            this.startbox.Items.AddRange(new object[] {
            "ESKİSEHİR",
            "İZMİR"});
            this.startbox.Location = new System.Drawing.Point(323, 38);
            this.startbox.Name = "startbox";
            this.startbox.Size = new System.Drawing.Size(192, 32);
            this.startbox.TabIndex = 7;
            // 
            // comebox
            // 
            this.comebox.FormattingEnabled = true;
            this.comebox.Items.AddRange(new object[] {
            "ANKARA",
            "ISTANBUL"});
            this.comebox.Location = new System.Drawing.Point(323, 73);
            this.comebox.Name = "comebox";
            this.comebox.Size = new System.Drawing.Size(192, 32);
            this.comebox.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(254, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Come";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(547, 428);
            this.Controls.Add(this.comebox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.startbox);
            this.Controls.Add(this.start);
            this.Controls.Add(this.train);
            this.Controls.Add(this.plane);
            this.Controls.Add(this.surnametxt);
            this.Controls.Add(this.nametxt);
            this.Controls.Add(this.surname);
            this.Controls.Add(this.name);
            this.Font = new System.Drawing.Font("Trebuchet MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label surname;
        private System.Windows.Forms.TextBox nametxt;
        private System.Windows.Forms.TextBox surnametxt;
        private System.Windows.Forms.Button plane;
        private System.Windows.Forms.Button train;
        private System.Windows.Forms.Label start;
        private System.Windows.Forms.ComboBox startbox;
        private System.Windows.Forms.ComboBox comebox;
        private System.Windows.Forms.Label label1;
    }
}

