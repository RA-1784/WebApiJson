using System.Collections.Generic;
using System.Text.Json;

namespace WebApiJson.Models
{
    public class CustomerJsonDAL:ICustomerDAL
    {
        private readonly string filepath;

        public CustomerJsonDAL(IWebHostEnvironment env)
        {
            filepath = Path.Combine(env.ContentRootPath,"Customer.json");
        }

        private List<Customer> ReadFromFile()
        {
            if(!File.Exists(filepath))
                return new List<Customer>();


            string json = File.ReadAllText(filepath);

            return JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();


        }
        private void WriteToFile(List<Customer> customers)
        {
            string json = JsonSerializer.Serialize(customers, new JsonSerializerOptions
            {
                WriteIndented = true,
            });
            File.WriteAllText(filepath, json);
        }
        public List<Customer> Customers_Select()
        {
            return ReadFromFile();
        }

        public Customer Customer_Select(int Custid)
        {
            return ReadFromFile().FirstOrDefault(c => c.Custid == Custid);
        }
        public void Customer_Insert(Customer customer)
        {
            var customers = ReadFromFile();
            customers.Add(customer);
            WriteToFile(customers);
        }

        public void Customer_Update(Customer customer)
        {
            var customers = ReadFromFile();
            var Existing = customers.FirstOrDefault(c => c.Custid == customer.Custid);

            if(Existing!=null)
            {
                Existing.Name = customer.Name;
                Existing.Balance = customer.Balance;
                Existing.City = customer.City;
                Existing.Status = customer.Status;

                WriteToFile(customers);

            }
        }
        public void Customer_Delete(int Custid)
        {
            var customers = ReadFromFile();
            var customer = customers.FirstOrDefault(c => c.Custid == Custid);

            if(customer!=null)
            {
                customers.Remove(customer);
                WriteToFile(customers);
            }
        }
    }
}
