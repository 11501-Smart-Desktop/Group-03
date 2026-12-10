using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SmartDesktopApp.Features.Home
{
    public partial class UC_Home : UserControl, Core.ITranslatable
    {
        public UC_Home()
        {
            InitializeComponent();
            RefreshUI(); // 一載入這個畫面時，就先套用目前的語系
        }
        public void RefreshUI()
        {
            // 把這組畫面上所有固定顯示文字的控制項，都從 LanguageManager 取值
            home_lblTitle.Text = Core.LanguageManager.GetString("home_lblTitle");

        }
    }
}
