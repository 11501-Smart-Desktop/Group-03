/// <summary>
/// Group 1 功能模組入口
/// 請各組於此處擴充組內專屬功能
/// </summary>
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartDesktopApp.Features.Group1
{
    public partial class UC_Group1 : UserControl, Core.ITranslatable
    {
        public UC_Group1()
        {
            InitializeComponent();
            RefreshUI(); // 一載入這個畫面時，就先套用目前的語系
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        public void RefreshUI()
        {
            // 把這組畫面上所有固定顯示文字的控制項，都從 LanguageManager 取值
            G1_lblTitle.Text = Core.LanguageManager.GetString("G1_lblTitle");

        }
    }
}
