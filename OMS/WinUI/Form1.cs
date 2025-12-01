using BOL;
using DAL;
using DAL.Repository;


namespace WinUI
{
    public partial class Form1 : Form
    {
        IDepartmentDb _db;
        public Form1()
        {
            InitializeComponent();
            _db = new DepartmentDb();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            Department D = new Department()
            {
                DName = txtDName.Text.ToString(),
                Description = txtDesc.Text.ToString()
            };
            _db.Create(D);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int did = int.Parse(txtDid.Text.ToString());
            _db.Delete(did);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int did = int.Parse(txtDid.Text.ToString());
            Department? D = _db.GetByDid(did);
            txtDName.Text = D.DName;
            txtDesc.Text = D.Description;
        }


    }
}
