namespace ImageProcessingViolettaLab1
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
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnSplit = new System.Windows.Forms.Button();
            this.pbOriginal = new System.Windows.Forms.PictureBox();
            this.pbRedImage = new System.Windows.Forms.PictureBox();
            this.pbBlueImage = new System.Windows.Forms.PictureBox();
            this.pbGreenImage = new System.Windows.Forms.PictureBox();
            this.lblOriginalImage = new System.Windows.Forms.Label();
            this.lblRedImage = new System.Windows.Forms.Label();
            this.lblBlueImage = new System.Windows.Forms.Label();
            this.lblGreenImage = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRedImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBlueImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGreenImage)).BeginInit();
            this.SuspendLayout();
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(271, 695);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(159, 50);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.BtnOpenClicked);
            // 
            // btnSplit
            // 
            this.btnSplit.Location = new System.Drawing.Point(470, 695);
            this.btnSplit.Name = "btnSplit";
            this.btnSplit.Size = new System.Drawing.Size(155, 50);
            this.btnSplit.TabIndex = 1;
            this.btnSplit.Text = "Split";
            this.btnSplit.UseVisualStyleBackColor = true;
            this.btnSplit.Click += new System.EventHandler(this.BtnSplitClicked);
            // 
            // pbOriginal
            // 
            this.pbOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbOriginal.Location = new System.Drawing.Point(71, 67);
            this.pbOriginal.Name = "pbOriginal";
            this.pbOriginal.Size = new System.Drawing.Size(316, 260);
            this.pbOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbOriginal.TabIndex = 2;
            this.pbOriginal.TabStop = false;
            // 
            // pbRedImage
            // 
            this.pbRedImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbRedImage.Location = new System.Drawing.Point(513, 67);
            this.pbRedImage.Name = "pbRedImage";
            this.pbRedImage.Size = new System.Drawing.Size(316, 260);
            this.pbRedImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbRedImage.TabIndex = 3;
            this.pbRedImage.TabStop = false;
            // 
            // pbBlueImage
            // 
            this.pbBlueImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbBlueImage.Location = new System.Drawing.Point(71, 404);
            this.pbBlueImage.Name = "pbBlueImage";
            this.pbBlueImage.Size = new System.Drawing.Size(316, 260);
            this.pbBlueImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBlueImage.TabIndex = 4;
            this.pbBlueImage.TabStop = false;
         
            // 
            // pbGreenImage
            // 
            this.pbGreenImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbGreenImage.Location = new System.Drawing.Point(513, 404);
            this.pbGreenImage.Name = "pbGreenImage";
            this.pbGreenImage.Size = new System.Drawing.Size(316, 260);
            this.pbGreenImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbGreenImage.TabIndex = 5;
            this.pbGreenImage.TabStop = false;

            // 
            // lblOriginalImage
            // 
            this.lblOriginalImage.AutoSize = true;
            this.lblOriginalImage.Font = new System.Drawing.Font("Noto Sans", 9F);
            this.lblOriginalImage.Location = new System.Drawing.Point(66, 24);
            this.lblOriginalImage.Name = "lblOriginalImage";
            this.lblOriginalImage.Size = new System.Drawing.Size(207, 37);
            this.lblOriginalImage.TabIndex = 6;
            this.lblOriginalImage.Text = "Original Image";
        
            // 
            // lblRedImage
            // 
            this.lblRedImage.AutoSize = true;
            this.lblRedImage.Font = new System.Drawing.Font("Noto Sans", 9F);
            this.lblRedImage.Location = new System.Drawing.Point(506, 24);
            this.lblRedImage.Name = "lblRedImage";
            this.lblRedImage.Size = new System.Drawing.Size(66, 37);
            this.lblRedImage.TabIndex = 7;
            this.lblRedImage.Text = "Red";
    
            // 
            // lblBlueImage
            // 
            this.lblBlueImage.AutoSize = true;
            this.lblBlueImage.Font = new System.Drawing.Font("Noto Sans", 9F);
            this.lblBlueImage.Location = new System.Drawing.Point(86, 354);
            this.lblBlueImage.Name = "lblBlueImage";
            this.lblBlueImage.Size = new System.Drawing.Size(74, 37);
            this.lblBlueImage.TabIndex = 8;
            this.lblBlueImage.Text = "Blue";
            // 
            // lblGreenImage
            // 
            this.lblGreenImage.AutoSize = true;
            this.lblGreenImage.Font = new System.Drawing.Font("Noto Sans", 9F);
            this.lblGreenImage.Location = new System.Drawing.Point(506, 354);
            this.lblGreenImage.Name = "lblGreenImage";
            this.lblGreenImage.Size = new System.Drawing.Size(94, 37);
            this.lblGreenImage.TabIndex = 9;
            this.lblGreenImage.Text = "Green";
      
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 763);
            this.Controls.Add(this.lblGreenImage);
            this.Controls.Add(this.lblBlueImage);
            this.Controls.Add(this.lblRedImage);
            this.Controls.Add(this.lblOriginalImage);
            this.Controls.Add(this.pbGreenImage);
            this.Controls.Add(this.pbBlueImage);
            this.Controls.Add(this.pbRedImage);
            this.Controls.Add(this.pbOriginal);
            this.Controls.Add(this.btnSplit);
            this.Controls.Add(this.btnOpen);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRedImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbBlueImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbGreenImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnSplit;
        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.PictureBox pbRedImage;
        private System.Windows.Forms.PictureBox pbBlueImage;
        private System.Windows.Forms.PictureBox pbGreenImage;
        private System.Windows.Forms.Label lblOriginalImage;
        private System.Windows.Forms.Label lblRedImage;
        private System.Windows.Forms.Label lblBlueImage;
        private System.Windows.Forms.Label lblGreenImage;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

