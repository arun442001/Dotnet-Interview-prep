# SOLID Principles Interview Notes

# SOLID

-   **S** -- Single Responsibility Principle (SRP)
-   **O** -- Open/Closed Principle (OCP)
-   **L** -- Liskov Substitution Principle (LSP)
-   **I** -- Interface Segregation Principle (ISP)
-   **D** -- Dependency Inversion Principle (DIP)

------------------------------------------------------------------------

# 1. Single Responsibility Principle (SRP)

**Definition:** A class should have only one reason to change.

## Bad Design

``` csharp
public class Employee
{
    public string Name { get; set; }

    public int CalculateSalary() => 50000;

    // Violates SRP
    public void SaveToDatabase()
    {
    }
}
```

Employee handles both business logic and persistence.

## Good Design

``` csharp
public class Employee
{
    public string Name { get; set; }
    public int CalculateSalary() => 50000;
}

public class EmployeeRepository
{
    public void SaveToDatabase(Employee employee)
    {
    }
}
```

**Real-world:** A waiter takes orders; the chef cooks.

------------------------------------------------------------------------

# 2. Open/Closed Principle (OCP)

**Definition:** Open for extension, closed for modification.

## Bad Design

``` csharp
public int CalculateInterest(string type)
{
    if(type=="Savings") return 5;
    if(type=="Current") return 2;
    throw new Exception();
}
```

Every new account type modifies existing code.

## Good Design

``` csharp
public interface IInterestCalculator
{
    int CalculateInterest(Account account);
}

public class SavingsAccountInterestCalculator : IInterestCalculator
{
    public int CalculateInterest(Account account)=> (int)(account.Balance*0.05);
}
```

**Real-world:** Add a new USB device without changing the operating
system.

------------------------------------------------------------------------

# 3. Liskov Substitution Principle (LSP)

**Definition:** A derived class must be replaceable with its base class
without changing program correctness.

## Bad Design

``` csharp
public class Bird
{
    public virtual void Fly(){}
}

public class Penguin : Bird
{
    public override void Fly()
    {
        throw new NotSupportedException();
    }
}
```

## Good Design

``` csharp
public interface IFlyable
{
    void Fly();
}

public class Bird {}

public class Sparrow : Bird, IFlyable
{
    public void Fly(){}
}

public class Penguin : Bird
{
    public void Swim(){}
}
```

**Real-world:** Every square is not a good substitute for every
rectangle implementation.

------------------------------------------------------------------------

# 4. Interface Segregation Principle (ISP)

**Definition:** Clients should not be forced to depend on methods they
don't use.

## Bad Design

``` csharp
public interface ICar
{
    void Drive();
    void Refuel();
    void Recharge();
}
```

## Good Design

``` csharp
public interface ICar
{
    void Drive();
}

public interface IPetrolCar
{
    void Refuel();
}

public interface IElectricCar
{
    void Recharge();
}
```

------------------------------------------------------------------------

# 5. Dependency Inversion Principle (DIP)

**Definition:** High-level modules should depend on abstractions, not
concrete implementations.

## Bad Design

``` csharp
public class AccessLayer
{
    private readonly DataAccessor accessor = new DataAccessor();
}
```

## Good Design

``` csharp
public interface IDataAccessor
{
    void GetData();
}

public class DataAccessor : IDataAccessor
{
    public void GetData(){}
}

public class AccessLayer
{
    private readonly IDataAccessor accessor;

    public AccessLayer(IDataAccessor accessor)
    {
        this.accessor = accessor;
    }
}
```

------------------------------------------------------------------------

# Interview Tips

-   Explain the problem first.
-   Show the violating example.
-   Refactor to the SOLID-compliant design.
-   Mention a real-world analogy.
-   Mention where it is used in ASP.NET Core (Dependency Injection,
    Repository Pattern, Strategy Pattern, etc.).

# One-line Revision

-   **SRP:** One class, one responsibility.
-   **OCP:** Extend, don't modify.
-   **LSP:** Child should replace parent safely.
-   **ISP:** Small, focused interfaces.
-   **DIP:** Depend on abstractions, not implementations.
