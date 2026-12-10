namespace SmartDesktopApp.Features.Home
{
    partial class UC_Home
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
            this.home_lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // home_lblTitle
            // 
            this.home_lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.home_lblTitle.Font = new System.Drawing.Font("新細明體", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.home_lblTitle.Location = new System.Drawing.Point(0, 0);
            this.home_lblTitle.Name = "home_lblTitle";
            this.home_lblTitle.Size = new System.Drawing.Size(800, 500);
            this.home_lblTitle.TabIndex = 0;
            this.home_lblTitle.Text = "歡迎使用智慧桌面";
            this.home_lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UC_Home
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.home_lblTitle);
            this.Name = "UC_Home";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label home_lblTitle;
    }
}
