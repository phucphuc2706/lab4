using BLL;
using DAL;
using System;

namespace WebUI
{
    public partial class CustomerWForm : System.Web.UI.Page
    {
        CustomerService _service = new CustomerService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindGrid();
        }

        void BindGrid()
        {
            gvCustomers.DataSource = _service.GetAllCustomers();
            gvCustomers.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            _service.AddCustomer(new Customer { Name = txtName.Text, Email = txtEmail.Text });
            BindGrid();
        }

        protected void btnGet_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            var c = _service.GetCustomer(id);
            txtName.Text = c.Name;
            txtEmail.Text = c.Email;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            _service.UpdateCustomer(new Customer { Id = int.Parse(txtId.Text), Name = txtName.Text, Email = txtEmail.Text });
            BindGrid();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            _service.DeleteCustomer(int.Parse(txtId.Text));
            BindGrid();
        }
    }
}