using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace DAL
{
    public class CustomerRepository
    {
        private Exer1DbContext _context = new Exer1DbContext();

        // Thêm khách hàng mới
        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        // Lấy khách hàng theo ID
        public Customer GetCustomerById(int id)
        {
            return _context.Customers.Find(id);
        }

        // Lấy tất cả khách hàng
        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        // Cập nhật thông tin khách hàng
        public void UpdateCustomer(Customer customer)
        {
            var existingCustomer = _context.Customers.Find(customer.Id);
            if (existingCustomer != null)
            {
                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                _context.SaveChanges();
            }
        }

        // Xóa khách hàng theo ID
        public void DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
        }
    }
}