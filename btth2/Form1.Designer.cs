namespace AppB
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtFeedback = new System.Windows.Forms.TextBox();
            this.btnSendBack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfo.Location = new System.Drawing.Point(136, 170);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(194, 29);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Chưa có dữ liệu";
            // 
            // txtFeedback
            // 
            this.txtFeedback.Location = new System.Drawing.Point(295, 213);
            this.txtFeedback.Name = "txtFeedback";
            this.txtFeedback.Size = new System.Drawing.Size(200, 22);
            this.txtFeedback.TabIndex = 1;
            // 
            // btnSendBack
            // 
            this.btnSendBack.Enabled = false;
            this.btnSendBack.Location = new System.Drawing.Point(319, 281);
            this.btnSendBack.Name = "btnSendBack";
            this.btnSendBack.Size = new System.Drawing.Size(134, 23);
            this.btnSendBack.TabIndex = 2;
            this.btnSendBack.Text = "Gửi phản hồi";
            this.btnSendBack.UseVisualStyleBackColor = true;
            this.btnSendBack.Click += new System.EventHandler(this.btnSendBack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSendBack);
            this.Controls.Add(this.txtFeedback);
            this.Controls.Add(this.lblInfo);
            this.Name = "Form1";
            this.Text = "AppB";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtFeedback;
        private System.Windows.Forms.Button btnSendBack;
    }
}

