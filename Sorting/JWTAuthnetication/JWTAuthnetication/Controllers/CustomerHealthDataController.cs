using JWTAuthentication.Dal;
using JWTAuthentication.DTOModels;
using JWTAuthentication.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthentication.Controllers
{
    [Route("api/[Controller]")]
    public class CustomerHealthDataController : Controller
    {
        private readonly ILogger<CustomerHealthDataController> _logger;
        private readonly CustomerHealthDataDal _customerHealthDataDal;
        public CustomerHealthDataController(ILogger<CustomerHealthDataController> logger, CustomerHealthDataDal customerHealthDataDal)
        {
            _logger = logger;
            _customerHealthDataDal = customerHealthDataDal;
        }

        [HttpPost]
        [Route("AddCustomerHealthData")]
        [Authorize]
        public IActionResult AddCustomerHealthData([FromBody] CustomerHealthDataInput customerHealthDataInput)
        {
            if (customerHealthDataInput == null || string.IsNullOrEmpty(customerHealthDataInput.Name) || customerHealthDataInput.Age <= 0 || customerHealthDataInput.HeartRate <= 0)
            {
                return BadRequest("Invalid Customer Health Data");
            }
            _customerHealthDataDal.AddCustomerHealthData(customerHealthDataInput);
            return Ok("Customer Health Data Added Successfully");
        }
        [HttpGet]
        [Route("GetAllCustomerHealthData")]
        [Authorize(Roles ="Reader, Writer")]

        public IActionResult GetAllCustomerHealthData()
        {
            var customerHealthDataList = _customerHealthDataDal.GetAllCustomerHealthData();
            return Ok(customerHealthDataList);
        }

        [HttpPost]
        [Route("DeleteCustomerData")]
        [Authorize(Roles ="Writer")]

        public IActionResult DeleteUserByName([FromBody] CustomerDeleteRequest deleteRequest)
        {
            if(deleteRequest is null)
            {
                return BadRequest("Enter a Valid Name");
            }
            var result = _customerHealthDataDal.DeleteCustomerHealthData(deleteRequest.Username);
            if(result is true)
            {
                return Ok("User Deleted Sucessfully");
            }
            return BadRequest("Unable to Delete User");
        }
    }
}
