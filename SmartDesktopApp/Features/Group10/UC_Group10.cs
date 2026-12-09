/// <summary>
/// Group 10 功能模組入口
/// 請各組於此處擴充組內專屬功能
/// </summary>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartDesktopApp.Features.Group10
{
    public class UC_Group10 : UserControl, Core.ITranslatable
    {
        private Label G10_lblTitle;

        public UC_Group10()
        {
            InitializeComponent(); // 檢查這行有沒有被刪掉或漏掉！
            RefreshUI(); // 一載入這個畫面時，就先套用目前的語系
        }

        private void InitializeComponent()
        {
            this.G10_lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // G10_lblTitle
            // 
            this.G10_lblTitle.AutoSize = true;
            this.G10_lblTitle.Font = new System.Drawing.Font("新細明體", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.G10_lblTitle.Location = new System.Drawing.Point(20, 20);
            this.G10_lblTitle.Name = "G10_lblTitle";
            this.G10_lblTitle.Size = new System.Drawing.Size(216, 23);
            this.G10_lblTitle.TabIndex = 0;
            this.G10_lblTitle.Text = "第10組：口袋單字卡";
            // 
            // UC_Group10
            // 
            this.Controls.Add(this.G10_lblTitle);
            this.Name = "UC_Group10";
            this.Size = new System.Drawing.Size(800, 500);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        public void RefreshUI()
        {
            // 把這組畫面上所有固定顯示文字的控制項，都從 LanguageManager 取值
            G10_lblTitle.Text = Core.LanguageManager.GetString("G10_lblTitle");

        }
    }
}
