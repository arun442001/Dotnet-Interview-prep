// public interface ICar{
//     public void Drive();
//     public void Refuel();
//     public void ReChargeElectric();
// }

// // This violates the Interface Segregation Principle because the ICar interface has methods that are not applicable to all types of cars. To adhere to the principle, we should create separate interfaces for petrol and electric cars, allowing us to implement only the relevant methods for each type of car.
// public interface IPetrolCar{
//     public void Refuel();
// }

// public interface IElectricCar{
//     public void ReChargeElectric();
// }

// public class HondaPetrolCar : ICar, IPetrolCar{
//     public void Drive()
//     {
//         // Implementation for driving a petrol car
//         Console.WriteLine("Driving a Honda Petrol Car.");
//     }

//     public void Refuel()
//     {
//         // Implementation for refueling a petrol car
//         Console.WriteLine("Refueling the Honda Petrol Car.");
//     }

//     public void ReChargeElectric()
//     {
//         // Not applicable for petrol cars, so we can throw an exception or leave it empty
//         throw new NotSupportedException("Honda Petrol Car does not support electric charging.");
//     }
// }

// public class TeslaElectricCar : ICar{
//     public void Drive()
//     {
//         // Implementation for driving an electric car
//         Console.WriteLine("Driving a Tesla Electric Car.");
//     }

//     public void Refuel()
//     {
//         // Not applicable for electric cars, so we can throw an exception or leave it empty
//         throw new NotSupportedException("Tesla Electric Car does not support refueling.");
//     }

//     public void ReChargeElectric()
//     {
//         // Implementation for recharging an electric car
//         Console.WriteLine("Recharging the Tesla Electric Car.");
//     }
// }

public interface ICar{
    public void Drive();
}

public interface IPetrolCar{
    public void Refuel();
}

public interface IElectricCar{
    public void ReChargeElectric();
}

public class HondaPetrolCar: ICar, IPetrolCar{
    public void Drive()
    {
        // Implementation for driving a petrol car
        Console.WriteLine("Driving a Honda Petrol Car.");
    }

    public void Refuel()
    {
        // Implementation for refueling a petrol car
        Console.WriteLine("Refueling the Honda Petrol Car.");
    }
}

public class TeslaElectricCar: ICar, IElectricCar{
    public void Drive()
    {
        // Implementation for driving an electric car
        Console.WriteLine("Driving a Tesla Electric Car.");
    }

    public void ReChargeElectric()
    {
        // Implementation for recharging an electric car
        Console.WriteLine("Recharging the Tesla Electric Car.");
    }
}