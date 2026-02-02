using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiJson.Models;

namespace WebApiJson.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerDAL dal;

        public CustomerController(ICustomerDAL dal)
        {
            this.dal = dal;
        }

        [HttpGet]
        public IActionResult GetCustomers()
        {
            var customers = dal.Customers_Select();
            return Ok(customers);
        }

        [HttpGet("{Custid}")]
        public IActionResult GetCustomer(int Custid)
        {
            var customer = dal.Customer_Select(Custid);
             if( customer  == null ) 
                return NotFound();
             return Ok(customer);
        }

        [HttpPost]
       public IActionResult Post(Customer c)
        {
            dal.Customer_Insert(c);
            return Created("",c);
        }


        [HttpPut]

        public IActionResult Put(Customer c)
        {
            var customer = dal.Customer_Select(c.Custid);
            if (customer == null)
                return NotFound();

            dal.Customer_Update(customer);
            return Ok(customer);
        }

        [HttpDelete("{Custid}")]
        public IActionResult Delete(int Custid)
        {
            var customer = dal.Customer_Select(Custid);
            if(customer == null)
                return NotFound();
            dal.Customer_Delete(Custid);
            return Ok(customer);
        }

    }
}
