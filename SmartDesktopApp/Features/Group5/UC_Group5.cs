/// <summary>
/// Group 5 功能模組入口
/// 請各組於此處擴充組內專屬功能
/// </summary>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartDesktopApp.Features.Group5
{
    public class UC_Group5 : UserControl, Core.ITranslatable
    {
        private Label G5_lblTitle;

        public UC_Group5()
        {
            InitializeComponent(); // 檢查這行有沒有被刪掉或漏掉！
            RefreshUI(); // 一載入這個畫面時，就先套用目前的語系
        }

        private void InitializeComponent()
        {
            this.G5_lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // G5_lblTitle
            // 
            this.G5_lblTitle.AutoSize = true;
            this.G5_lblTitle.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.G5_lblTitle.Location = new System.Drawing.Point(20, 20);
            this.G5_lblTitle.Name = "G5_lblTitle";
            this.G5_lblTitle.Size = new System.Drawing.Size(205, 23);
            this.G5_lblTitle.TabIndex = 0;
            this.G5_lblTitle.Text = "第5組：零用錢管理";
            // 
            // UC_Group5
            // 
            this.Controls.Add(this.G5_lblTitle);
            this.Name = "UC_Group5";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        public void RefreshUI()
        {
            // 把這組畫面上所有固定顯示文字的控制項，都從 LanguageManager 取值
            G5_lblTitle.Text = Core.LanguageManager.GetString("G5_lblTitle");

        }
    }
}
