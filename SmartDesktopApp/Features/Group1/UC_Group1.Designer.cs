namespace SmartDesktopApp.Features.Group1
{
    partial class UC_Group1
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.G1_lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // G1_lblTitle
            // 
            this.G1_lblTitle.AutoSize = true;
            this.G1_lblTitle.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.G1_lblTitle.Location = new System.Drawing.Point(20, 20);
            this.G1_lblTitle.Name = "G1_lblTitle";
            this.G1_lblTitle.Size = new System.Drawing.Size(216, 23);
            this.G1_lblTitle.TabIndex = 0;
            this.G1_lblTitle.Text = "第1組：教學示範區1";
            this.G1_lblTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // UC_Group1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.G1_lblTitle);
            this.Name = "UC_Group1";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label G1_lblTitle;
    }
}
