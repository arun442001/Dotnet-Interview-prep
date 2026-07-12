# Abstract Classes and Interfaces in C#

## Introduction

One of the most fundamental concepts in Object-Oriented Programming (OOP) is abstraction. In C#, abstraction can be achieved using **Abstract Classes** and **Interfaces**.

Both are used to define a contract for derived classes, but they serve different purposes and are designed for different scenarios.

Understanding when and why to use an abstract class or an interface is essential for designing flexible, maintainable, and reusable applications.

---

# What is an Abstract Class?

An **Abstract Class** is a class that **cannot be instantiated**. It acts as a blueprint for other classes.

An abstract class can contain:

- Abstract methods (methods without implementation)
- Concrete methods (methods with implementation)
- Fields
- Properties
- Constructors
- Events
- Static members

Derived classes inherit from the abstract class and must implement all abstract members unless they are also abstract.

---

# Syntax

```csharp
public abstract class Shape
{
    public abstract double CalculateArea();
}
```

The `abstract` keyword indicates that the class cannot be instantiated.

---

# Why Use an Abstract Class?

An abstract class is used when multiple related classes share common behavior or data, while also requiring their own specific implementations.

For example:

- Every employee has an Id and Name.
- Every employee can display details.
- But salary calculation differs for different employee types.

Instead of rewriting common code in every class, place the shared functionality inside an abstract class.

---

# Example

```csharp
public abstract class Employee
{
    public int Id { get; set; }

    public string Name { get; set; }

    public void Display()
    {
        Console.WriteLine($"{Id} - {Name}");
    }

    public abstract decimal CalculateSalary();
}
```

Derived class

```csharp
public class PermanentEmployee : Employee
{
    public decimal BasicSalary { get; set; }

    public override decimal CalculateSalary()
    {
        return BasicSalary + 5000;
    }
}
```

Usage

```csharp
PermanentEmployee employee = new PermanentEmployee
{
    Id = 1,
    Name = "Arun",
    BasicSalary = 40000
};

employee.Display();

Console.WriteLine(employee.CalculateSalary());
```

---

# Abstract Methods

An abstract method contains only the method declaration.

It does not contain any implementation.

Example

```csharp
public abstract class Animal
{
    public abstract void MakeSound();
}
```

Derived class

```csharp
public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Bark");
    }
}
```

Every derived class must provide its own implementation.

---

# Why Do We Use Abstract Methods?

Suppose every printer must print documents.

However,

- Laser Printer prints differently.
- Inkjet Printer prints differently.
- Thermal Printer prints differently.

The base class knows every printer should have a Print() method.

But it does not know how printing should happen.

Therefore,

```csharp
public abstract void Print();
```

forces every derived class to provide its own implementation.

Example

```csharp
public abstract class Printer
{
    public void Start()
    {
        Console.WriteLine("Printer Started");
    }

    public abstract void Print();
}
```

Derived classes

```csharp
public class LaserPrinter : Printer
{
    public override void Print()
    {
        Console.WriteLine("Laser Printing...");
    }
}

public class InkjetPrinter : Printer
{
    public override void Print()
    {
        Console.WriteLine("Inkjet Printing...");
    }
}
```

The common functionality (`Start`) is shared, while the specific functionality (`Print`) is implemented differently by each printer.

---

# Constructors in Abstract Classes

Although an abstract class cannot be instantiated, it can have constructors.

Example

```csharp
public abstract class Person
{
    public Person()
    {
        Console.WriteLine("Person Constructor");
    }
}
```

Derived class

```csharp
public class Employee : Person
{
}
```

Creating

```csharp
Employee employee = new Employee();
```

Output

```
Person Constructor
```

The constructor initializes common data for derived classes.

---

# Fields in Abstract Classes

Abstract classes can contain fields.

Example

```csharp
public abstract class Vehicle
{
    protected int Speed;
}
```

Derived classes can use these fields.

---

# Properties

Example

```csharp
public abstract class Person
{
    public string Name { get; set; }
}
```

Every derived class automatically inherits the property.

---

# Concrete Methods

Abstract classes may contain implemented methods.

Example

```csharp
public abstract class Shape
{
    public void Display()
    {
        Console.WriteLine("Drawing Shape");
    }
}
```

Derived classes inherit this implementation.

---

# Advantages of Abstract Classes

- Code reuse
- Shared implementation
- Common fields
- Constructors supported
- Easier maintenance
- Reduces duplicate code

---

# Limitations of Abstract Classes

- Cannot instantiate directly
- Supports only single inheritance
- Less flexible than interfaces

---

# What is an Interface?

An interface defines a **contract**.

It specifies what a class should do but not how it should do it.

An interface describes behavior without implementation.

---

# Syntax

```csharp
public interface IShape
{
    double CalculateArea();
}
```

Notice there is no implementation.

---

# Why Use an Interface?

Suppose different classes need logging.

Examples

- Employee Service
- Order Service
- Payment Service

Each class performs different work.

But all must support logging.

Instead of sharing implementation, define a common contract.

---

# Example

```csharp
public interface ILogger
{
    void Log(string message);
}
```

Implementation

```csharp
public class FileLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}
```

Another implementation

```csharp
public class DatabaseLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine("Saving to database");
    }
}
```

---

# Multiple Interface Implementation

One of the biggest advantages of interfaces is multiple inheritance.

Example

```csharp
public interface IPrinter
{
    void Print();
}

public interface IScanner
{
    void Scan();
}

public class MultiFunctionPrinter : IPrinter, IScanner
{
    public void Print()
    {
        Console.WriteLine("Printing");
    }

    public void Scan()
    {
        Console.WriteLine("Scanning");
    }
}
```

A class can implement multiple interfaces.

---

# Interface Properties

Interfaces can define properties.

Example

```csharp
public interface IPerson
{
    string Name { get; set; }
}
```

Implementation

```csharp
public class Employee : IPerson
{
    public string Name { get; set; }
}
```

---

# Interface Inheritance

Interfaces can inherit from other interfaces.

Example

```csharp
public interface IAnimal
{
    void Eat();
}

public interface IDog : IAnimal
{
    void Bark();
}
```

Implementation

```csharp
public class GermanShepherd : IDog
{
    public void Eat()
    {
        Console.WriteLine("Eating");
    }

    public void Bark()
    {
        Console.WriteLine("Barking");
    }
}
```

---

# Default Interface Methods (C# 8.0)

Starting from C# 8, interfaces can provide default implementations.

Example

```csharp
public interface ILogger
{
    void Log(string message)
    {
        Console.WriteLine(message);
    }
}
```

This feature was introduced mainly for backward compatibility.

---

# Advantages of Interfaces

- Supports multiple inheritance
- Loose coupling
- Easier testing
- Better extensibility
- Encourages dependency injection
- Improves maintainability

---

# Limitations of Interfaces

- Cannot store object state using fields
- No constructors
- Cannot enforce shared implementation (except default interface methods)
- More implementation work for each class

---

# Abstract Class vs Interface

| Feature | Abstract Class | Interface |
|----------|----------------|-----------|
| Purpose | Share implementation and common behavior | Define a contract |
| Instantiation | Cannot instantiate | Cannot instantiate |
| Constructors | Supported | Not supported |
| Fields | Supported | Not supported |
| Properties | Supported | Supported |
| Abstract Methods | Supported | Supported |
| Concrete Methods | Supported | Supported (C# 8+) |
| Access Modifiers | Any access modifier | Members are public by default |
| Multiple Inheritance | No | Yes |
| State | Can maintain state | Cannot maintain state using fields |

---

# When to Use an Abstract Class

Use an abstract class when:

- Classes are closely related.
- Common implementation exists.
- Shared fields are needed.
- Constructors are required.
- Code reuse is important.

Examples

- Employee
- Vehicle
- Animal
- Shape
- BankAccount

---

# When to Use an Interface

Use an interface when:

- Different classes should follow the same contract.
- Multiple inheritance is required.
- Loose coupling is desired.
- Dependency Injection is used.
- Testing and mocking are important.

Examples

- ILogger
- IRepository
- IDisposable
- IComparable
- IEnumerable

---

# Real-World Example

Consider an online shopping application.

Abstract class

```csharp
public abstract class Payment
{
    public decimal Amount { get; set; }

    public void ValidatePayment()
    {
        Console.WriteLine("Validation Successful");
    }

    public abstract void Pay();
}
```

Derived classes

```csharp
public class CreditCardPayment : Payment
{
    public override void Pay()
    {
        Console.WriteLine("Paid using Credit Card");
    }
}

public class UPIPayment : Payment
{
    public override void Pay()
    {
        Console.WriteLine("Paid using UPI");
    }
}
```

Here,

- Validation is common.
- Payment logic differs.

An abstract class is the best choice.

Now consider logging.

```csharp
public interface ILogger
{
    void Log(string message);
}
```

Different implementations

```csharp
public class FileLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine("File Log");
    }
}

public class DatabaseLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine("Database Log");
    }
}
```

Different classes can use different logging implementations.

---

# Summary

Abstract classes and interfaces both help achieve abstraction, but they serve different design purposes. An abstract class is ideal when related classes need to share common state and implementation while allowing derived classes to provide specific behavior. Interfaces are ideal for defining a common contract that multiple unrelated classes can implement, promoting loose coupling and flexibility.

In modern .NET applications, abstract classes and interfaces are often used together. Abstract classes provide reusable base functionality, while interfaces define capabilities that different classes can adopt. Choosing between them depends on whether you need shared implementation and state (abstract class) or a flexible contract across different types (interface).