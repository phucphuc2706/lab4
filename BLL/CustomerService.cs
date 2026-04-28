using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class CustomerService
    {
        private CustomerRepository _repo = new CustomerRepository();

        public void AddCustomer(Customer c) => _repo.AddCustomer(c);
        public Customer GetCustomer(int id) => _repo.GetCustomerById(id);
        public List<Customer> GetAllCustomers() => _repo.GetAllCustomers();
        public void UpdateCustomer(Customer c) => _repo.UpdateCustomer(c);
        public void DeleteCustomer(int id) => _repo.DeleteCustomer(id);
    }
}