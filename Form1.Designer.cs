namespace AFSButtonSwap {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.button1 = new System.Windows.Forms.Button();
            this.radioButton_Xbox = new System.Windows.Forms.RadioButton();
            this.radioButton_PS2 = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.5F);
            this.button1.Location = new System.Drawing.Point(12, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(454, 44);
            this.button1.TabIndex = 0;
            this.button1.Text = "Pick GC AFS";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // radioButton_Xbox
            // 
            this.radioButton_Xbox.AutoSize = true;
            this.radioButton_Xbox.Location = new System.Drawing.Point(75, 63);
            this.radioButton_Xbox.Name = "radioButton_Xbox";
            this.radioButton_Xbox.Size = new System.Drawing.Size(108, 20);
            this.radioButton_Xbox.TabIndex = 1;
            this.radioButton_Xbox.Text = "Change to Xbox";
            this.radioButton_Xbox.UseVisualStyleBackColor = true;
            // 
            // radioButton_PS2
            // 
            this.radioButton_PS2.AutoSize = true;
            this.radioButton_PS2.Checked = true;
            this.radioButton_PS2.Location = new System.Drawing.Point(280, 63);
            this.radioButton_PS2.Name = "radioButton_PS2";
            this.radioButton_PS2.Size = new System.Drawing.Size(104, 20);
            this.radioButton_PS2.TabIndex = 2;
            this.radioButton_PS2.TabStop = true;
            this.radioButton_PS2.Text = "Change to PS2";
            this.radioButton_PS2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 94);
            this.Controls.Add(this.radioButton_PS2);
            this.Controls.Add(this.radioButton_Xbox);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(500, 150);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(500, 150);
            this.Name = "Form1";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "AFS Swap GameCube voice to PS2/Xbox";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton radioButton_Xbox;
        private System.Windows.Forms.RadioButton radioButton_PS2;
    }
}

