using JWTAuthentication.DTOModels;
using JWTAuthentication.Model;
using JWTAuthnetication;

namespace JWTAuthentication.Dal
{
    public class CustomerHealthDataDal
    {
        private readonly AppDbContext _appDbContext;

        public CustomerHealthDataDal(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public void AddCustomerHealthData(CustomerHealthDataInput customerHealthDataInput)
        {
            var customerHealthData = new CustomerHealthData
            {
                // Don't set Id - let the database generate it
                Name = customerHealthDataInput.Name,
                Age = customerHealthDataInput.Age,
                HeartRate = customerHealthDataInput.HeartRate,
                BloodPressure = customerHealthDataInput.BloodPressure,
                RespiratoryRate = customerHealthDataInput.RespiratoryRate,
                GlucoseLevel = customerHealthDataInput.GlucoseLevel
            };
            _appDbContext.CustomerHealthDatas.Add(customerHealthData);
            _appDbContext.SaveChanges();
        }

        public List<CustomerHealthData> GetAllCustomerHealthData()
        {
            return _appDbContext.CustomerHealthDatas.ToList();
        }

        public CustomerHealthData GetCustomerHealthDataById(int id)
        {
            return _appDbContext.CustomerHealthDatas.FirstOrDefault(c => c.Id == id);
        }

        public bool DeleteCustomerHealthData(string name)
        {
            var customerHealthData = _appDbContext.CustomerHealthDatas.FirstOrDefault(c => c.Name == name);
            if (customerHealthData != null)
            {
                _appDbContext.CustomerHealthDatas.Remove(customerHealthData);
                _appDbContext.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
