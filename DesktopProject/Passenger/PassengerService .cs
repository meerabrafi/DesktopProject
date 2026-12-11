

using DesktopProject.Flight;
using System;
using System.Collections.Generic;


namespace DesktopProject.Passenger
{
    internal class PassengerService
    {
        private PassengerRepository _repo = new PassengerRepository();

        public PassengerService()
        {
        }

        public List<PassengerModel> GetAllData()
        {
            return _repo.GetPassengersFromFile();
        }

        public void SavePassenger(PassengerModel passenger)
        {
            _repo.SaveInFile(passenger);
        }

        public bool AddPassenger(PassengerModel passenger)
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            passengers.Add(passenger);

            _repo.SaveAllDataIntoFile(passengers);

            return true;
        }

        public List<PassengerModel> ViewAllPassengers()
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            return passengers;
        }

        public PassengerModel SearchById(int passengerId)
        { 
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            foreach (PassengerModel passenger in passengers)
            {
                if (passenger.GetPassengerId() == passengerId)
                {
                    return passenger;
                }
            }

            return null;
        }
        public bool UpdatePassenger(int passengerId, string name)
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            foreach (PassengerModel passenger in passengers)
            {
                if (passenger.GetPassengerId() == passengerId)

                {
                    passenger.SetName(name);

                    _repo.UpdatePassenger(passengerId, name);

                    return true;
                }
            }

            return false;
        }

        public bool DeletePassenger(int passengerId)
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            int count = 0;

            foreach (PassengerModel passenger in passengers)
            {
                if (passenger.GetPassengerId() == passengerId)
                {
                    passengers.RemoveAt(count);

                    _repo.DeletePassenger(passengerId);

                    return true;
                }

                count++;
            }

            return false;
        }

        public int ShowTotalpassengers()
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            return passengers.Count;
        }

        public void countmalefemalePassengers()
        {
            int male = 0;
            int female = 0;

            foreach (PassengerModel passenger in _repo.GetPassengersFromFile())
            {
                if (passenger.GetGender() == "Male")
                {
                    male++;
                }
                else if (passenger.GetGender() == "Female")
                {
                    female++;
                }
            }

            Console.WriteLine("Male: " + male);
            Console.WriteLine("Female: " + female);
        }

        public void resetDatabase()
        {
            List<PassengerModel> passengers = _repo.GetPassengersFromFile();

            passengers.Clear();

            _repo.SaveAllDataIntoFile(passengers);
        }

        public string BacktoMainMenu()
        {
            return "0";
        }
    }
}
