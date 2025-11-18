using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace _3_ЛБ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        _3_ЛБ.ModelEF model = new _3_ЛБ.ModelEF();
       
       

        private void usersBindingNavigator_RefreshItems(object sender, EventArgs e)
        {

        }

        private void usersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartLoadData();
        }
        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
            Savedata();
        }
        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            Savedata();
        }
        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            role_NameComboBox.SelectedIndex = 0;
        }
        private void StartLoadData()
        {
            model.Users.Load();
            role_NameComboBox.DataSource = model.Roles.ToList();
            usersBindingSource.DataSource = model.Users.Local.ToBindingList();
        }
        private void Savedata()
        {
            try
            {
                Validate();
                usersBindingSource.EndEdit();
                usersBindingSource.ResetBindings(true);
                model.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                StartLoadData();
            }
        }



    }
}
