using LR8_Gorevoy_LR8.DBCon;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR8_Gorevoy_LR8
{
    public partial class UserControlJuri : UserControl
    {
        public UserControlJuri()
        {
            InitializeComponent();
        }

        private void UserControlJuri_Load(object sender, EventArgs e)
        {

        }
        public void Fill(User user, int number)
        {
            labelName.Text = "Жюри - " + number. ToString();
            userBindingSource.DataSource = user;
        }
    }
}
