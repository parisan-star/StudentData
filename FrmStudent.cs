using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Data
{
    public partial class FrmStudent : Form
    {


        public FrmStudent()
        {
            InitializeComponent();
        }
        private Student manager = new Student();
        private void FrmStudent_Load(object sender, EventArgs e)
        {
            FrmData frmData = new FrmData();
            GridHelper.BuildColumns<Student>(frmData.dgvData);
            frmData.dgvData.DataSource = manager.GetAll();
        }

        private void Save_Click(object sender, EventArgs e)
        {
            
        }
    }
}
