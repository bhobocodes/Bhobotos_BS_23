using System;

namespace FareEngineAssessment
{
    // Trip Status Enum
    public enum TripStatus
    {
        Pending,
        Paid,
        Failed
    }

    //  PROMOTION 

    public interface IPromotion
    {
        decimal ApplyDiscount(decimal currentFare, decimal baseFare);
    }

    // Percentage Discount
    public class PercentageDiscount : IPromotion
    {
        public decimal Percentage { get; }

        public PercentageDiscount(decimal percentage)
        {
            Percentage = percentage;
        }

        public decimal ApplyDiscount(decimal currentFare, decimal baseFare)
        {
            decimal discount = currentFare * (Percentage / 100);
            decimal finalFare = currentFare - discount;

            return finalFare < baseFare ? baseFare : finalFare;
        }
    }

    // Flat Discount
    public class FlatDiscount : IPromotion
    {
        public decimal Amount { get; }

        public FlatDiscount(decimal amount)
        {
            Amount = amount;
        }

        public decimal ApplyDiscount(decimal currentFare, decimal baseFare)
        {
            decimal finalFare = currentFare - Amount;

            return finalFare < baseFare ? baseFare : finalFare;
        }
    }

    // PAYMENT

    public interface IPaymentService
    {
        bool ProcessPayment(string passengerId, decimal amount);
    }

    public class CreditCardPaymentService : IPaymentService
    {
        public bool ProcessPayment(string passengerId, decimal amount)
        {
            Console.WriteLine($"Payment Successful for Passenger ID: {passengerId}");
            Console.WriteLine($"Amount Paid: {amount}");

            return true;
        }
    }

    //  VEHICLE 

    public abstract class Vehicle
    {
        public string LicensePlate { get; private set; }
        public decimal BaseFare { get; private set; }

        public Vehicle(string licensePlate, decimal baseFare)
        {
            LicensePlate = licensePlate;
            BaseFare = baseFare;
        }

        public abstract decimal PerKmRate { get; }
        public abstract decimal PerMinuteRate { get; }

        public virtual decimal CalculateFare(double distanceKms, int durationMinutes)
        {
            decimal fare =
                BaseFare +
                ((decimal)distanceKms * PerKmRate) +
                (durationMinutes * PerMinuteRate);

            return fare;
        }
    }

    // Standard Car
    public class StandardCar : Vehicle
    {
        public StandardCar(string licensePlate, decimal baseFare)
            : base(licensePlate, baseFare)
        {
        }

        public override decimal PerKmRate => 10;
        public override decimal PerMinuteRate => 2;
    }

    // Luxury Sedan
    public class LuxurySedan : Vehicle
    {
        public decimal LuxuryTax { get; } = 50;

        public LuxurySedan(string licensePlate, decimal baseFare)
            : base(licensePlate, baseFare)
        {
        }

        public override decimal PerKmRate => 20;
        public override decimal PerMinuteRate => 5;

        public override decimal CalculateFare(double distanceKms, int durationMinutes)
        {
            decimal fare = base.CalculateFare(distanceKms, durationMinutes);

            return fare + LuxuryTax;
        }
    }

    // PASSENGER 

    public class Passenger
    {
        public string PassengerId { get; }
        public string Name { get; }

        public Passenger(string passengerId, string name)
        {
            PassengerId = passengerId;
            Name = name;
        }
    }

    // CUSTOM EXCEPTION 

    public class InvalidTripException : Exception
    {
        public InvalidTripException(string message)
            : base(message)
        {
        }
    }

    //  TRIP 

    public class Trip
    {
        public Vehicle Vehicle { get; }
        public Passenger Passenger { get; }
        public double DistanceKms { get; }
        public int DurationMinutes { get; }

        public IPromotion Promotion { get; set; }

        public TripStatus Status { get; private set; }

        public Trip(
            Vehicle vehicle,
            Passenger passenger,
            double distanceKms,
            int durationMinutes)
        {
            if (vehicle == null)
                throw new InvalidTripException("Vehicle cannot be null.");

            if (distanceKms < 0)
                throw new InvalidTripException("Distance cannot be negative.");

            if (durationMinutes <= 0)
                throw new InvalidTripException("Duration must be greater than zero.");

            Vehicle = vehicle;
            Passenger = passenger;
            DistanceKms = distanceKms;
            DurationMinutes = durationMinutes;

            Status = TripStatus.Pending;
        }

        public decimal CalculateFinalFare()
        {
            decimal fare = Vehicle.CalculateFare(DistanceKms, DurationMinutes);

            if (fare < Vehicle.BaseFare)
            {
                fare = Vehicle.BaseFare;
            }

            if (Promotion != null)
            {
                fare = Promotion.ApplyDiscount(fare, Vehicle.BaseFare);
            }

            return fare;
        }

        public void CompleteTrip(IPaymentService paymentService)
        {
            decimal finalFare = CalculateFinalFare();

            bool paymentSuccess =
                paymentService.ProcessPayment(
                    Passenger.PassengerId,
                    finalFare);

            if (paymentSuccess)
            {
                Status = TripStatus.Paid;
            }
            else
            {
                Status = TripStatus.Failed;
            }
        }
    }

    //  MAIN PROGRAM 

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Passenger
                Passenger passenger =
                    new Passenger("P001", "Bhobotosh");

                // Vehicles
                Vehicle standardCar =
                    new StandardCar("DHAKA-123", 100);

                Vehicle luxuryCar =
                    new LuxurySedan("DHAKA-999", 200);

                // Promotions
                IPromotion percentPromo =
                    new PercentageDiscount(10);

                IPromotion flatPromo =
                    new FlatDiscount(50);

                // Payment Service
                IPaymentService paymentService =
                    new CreditCardPaymentService();

                //  STANDARD TRIP 

                Trip trip1 = new Trip(
                    standardCar,
                    passenger,
                    10,
                    20);

                trip1.Promotion = percentPromo;

                decimal fare1 = trip1.CalculateFinalFare();

                Console.WriteLine("----- STANDARD CAR -----");
                Console.WriteLine($"Final Fare: {fare1}");

                trip1.CompleteTrip(paymentService);

                Console.WriteLine($"Trip Status: {trip1.Status}");

                Console.WriteLine();

                //  LUXURY TRIP 

                Trip trip2 = new Trip(
                    luxuryCar,
                    passenger,
                    15,
                    30);

                trip2.Promotion = flatPromo;

                decimal fare2 = trip2.CalculateFinalFare();

                Console.WriteLine("----- LUXURY SEDAN -----");
                Console.WriteLine($"Final Fare: {fare2}");

                trip2.CompleteTrip(paymentService);

                Console.WriteLine($"Trip Status: {trip2.Status}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}