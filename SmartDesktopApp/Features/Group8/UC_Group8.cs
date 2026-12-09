/// <summary>
/// Group 8 功能模組入口
/// 請各組於此處擴充組內專屬功能
/// </summary>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartDesktopApp.Features.Group8
{
    public class UC_Group8 : UserControl, Core.ITranslatable
    {
        private Label G8_lblTitle;

        public UC_Group8()
        {
            InitializeComponent(); // 檢查這行有沒有被刪掉或漏掉！
            RefreshUI(); // 一載入這個畫面時，就先套用目前的語系
        }

        private void InitializeComponent()
        {
            this.G8_lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // G8_lblTitle
            // 
            this.G8_lblTitle.AutoSize = true;
            this.G8_lblTitle.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.G8_lblTitle.Location = new System.Drawing.Point(20, 20);
            this.G8_lblTitle.Name = "G8_lblTitle";
            this.G8_lblTitle.Size = new System.Drawing.Size(228, 23);
            this.G8_lblTitle.TabIndex = 0;
            this.G8_lblTitle.Text = "第8組：智慧密碼產生";
            // 
            // UC_Group8
            // 
            this.Controls.Add(this.G8_lblTitle);
            this.Name = "UC_Group8";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        public void RefreshUI()
        {
            // 把這組畫面上所有固定顯示文字的控制項，都從 LanguageManager 取值
            G8_lblTitle.Text = Core.LanguageManager.GetString("G8_lblTitle");

        }
    }
}
