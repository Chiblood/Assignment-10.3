using Assignment_10._3.Data;
using Assignment_10._3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Services
{
    internal class CRUD
    {
        #region Create
        public void AddCarRecord(Car car)
        {
            Records.context.Cars.Add(car); // temporary add to context
            Records.context.SaveChanges(); // commit to db
        }
        // use to create a random VIN for testing
        public string GenerateRandomVIN()
        {
            // Valid VIN characters (excludes I, O, Q to avoid confusion with 1, 0)
            const string vinChars = "0123456789ABCDEFGHJKLMNPRSTUVWXYZ";
            Random random = new Random();
            StringBuilder vin = new StringBuilder(17);

            for (int i = 0; i < 17; i++)
            {
                vin.Append(vinChars[random.Next(vinChars.Length)]);
            }

            return vin.ToString();
        }
        #endregion

        #region Read
        public List<Car> GetCarRecords()
        {
            return Records.context.Cars.ToList();
        }
        public Car GetCarByVIN (string vin)
        {
            return Records.context.Cars.Find(vin);
        }
        #endregion

        #region Update
        public void UpdateCarRecord(string VIN, Car car)
        {
            Car existingCar = Records.context.Cars.Find(VIN);
            if (existingCar != null)
            {
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.Price = car.Price;
            }
            Records.context.SaveChanges();
        }
        #endregion

        #region Delete
        public void DeleteCarRecord(string VIN)
        {
            Car existingCar = Records.context.Cars.Find(VIN);
            if (existingCar != null)
            {
                Records.context.Cars.Remove(existingCar);
            }
            Records.context.SaveChanges();
        }
        #endregion
    }
}
