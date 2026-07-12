# Shallow Copy and Deep Copy in C#

# Introduction

Copying objects is a common requirement in software development. For example, you may want to duplicate an object before making changes so that the original remains unchanged.

In C#, objects can be copied in two ways:

- **Shallow Copy**
- **Deep Copy**

Although both create a new object, they differ in how **reference type fields** are copied.

Understanding the difference is essential because an incorrect copy strategy can lead to unexpected data changes and bugs.

---

# Why Do We Need Object Copying?

Suppose we have an `Employee` object.

```csharp
Employee emp1 = new Employee();
emp1.Name = "Arun";
```

Instead of creating another employee manually,

```csharp
Employee emp2 = new Employee();
emp2.Name = emp1.Name;
```

we may want to duplicate the entire object.

There are two approaches:

- Shallow Copy
- Deep Copy

---

# Understanding Object Memory

Consider the following classes.

```csharp
public class Address
{
    public string City { get; set; }
}

public class Employee
{
    public string Name { get; set; }

    public Address Address { get; set; }
}
```

Memory

```
Stack

emp
 │
 ▼

Heap

Employee Object

Name = Arun

Address
   │
   ▼

Heap

Address Object

City = Chennai
```

Notice that:

- `Name` is a reference type (`string`, immutable).
- `Address` is another reference type.

The `Employee` object contains a reference to the `Address` object.

---

# What is a Shallow Copy?

A **Shallow Copy** creates a new object but copies the values of the fields **exactly as they are**.

- Value type fields are copied.
- Reference type fields copy only the **reference**, not the actual object.

As a result, both objects share the same referenced objects.

---

# Example

```csharp
public class Employee
{
    public string Name { get; set; }

    public Address Address { get; set; }
}
```

```csharp
Employee emp1 = new Employee
{
    Name = "Arun",
    Address = new Address
    {
        City = "Chennai"
    }
};

Employee emp2 =
    (Employee)emp1.MemberwiseClone();
```

`MemberwiseClone()` performs a shallow copy.

---

# Memory Representation

Original

```
emp1
 │
 ▼

Employee

Name = Arun

Address
   │
   ▼

Address

City = Chennai
```

After Shallow Copy

```
emp1
 │
 ▼

Employee 1

Address
   │
   ▼

Address

City = Chennai

▲
│

Employee 2

▲
│

emp2
```

Both employee objects point to the **same Address object**.

---

# Effect of Modification

```csharp
emp2.Address.City = "Bangalore";
```

Output

```text
emp1.Address.City = Bangalore

emp2.Address.City = Bangalore
```

Changing the address through one object changes it for both because they share the same `Address` instance.

---

# MemberwiseClone()

`MemberwiseClone()` is a protected method of the `Object` class.

It creates a shallow copy.

Example

```csharp
Employee copy =
    (Employee)this.MemberwiseClone();
```

It copies:

- Value type fields
- Reference values

It does **not** create new objects for reference type fields.

---

# Advantages of Shallow Copy

- Fast
- Requires less memory
- Simple to implement

---

# Limitations of Shallow Copy

- Shared references
- Side effects when modifying referenced objects
- Not suitable when independent copies are required

---

# What is a Deep Copy?

A **Deep Copy** creates a completely independent copy of an object.

It copies:

- Value type fields
- Reference type fields
- Nested objects

Every referenced object is also duplicated.

The copied object shares no mutable state with the original.

---

# Example

```csharp
Employee emp2 =
    new Employee
    {
        Name = emp1.Name,
        Address = new Address
        {
            City = emp1.Address.City
        }
    };
```

---

# Memory Representation

```
emp1
 │
 ▼

Employee 1

Address
 │
 ▼

Address

City = Chennai



emp2
 │
 ▼

Employee 2

Address
 │
 ▼

Address

City = Chennai
```

Each employee has its own `Address` object.

---

# Effect of Modification

```csharp
emp2.Address.City = "Bangalore";
```

Output

```text
emp1.Address.City = Chennai

emp2.Address.City = Bangalore
```

The original object remains unchanged.

---

# Implementing Deep Copy

One common approach is to create a copy constructor.

```csharp
public class Employee
{
    public string Name { get; set; }

    public Address Address { get; set; }

    public Employee(Employee other)
    {
        Name = other.Name;

        Address = new Address
        {
            City = other.Address.City
        };
    }
}
```

Usage

```csharp
Employee emp2 =
    new Employee(emp1);
```

---

# Deep Copy Using Clone Method

```csharp
public class Address
{
    public string City { get; set; }

    public Address Clone()
    {
        return new Address
        {
            City = City
        };
    }
}
```

Employee

```csharp
public Employee Clone()
{
    return new Employee
    {
        Name = Name,
        Address = Address.Clone()
    };
}
```

---

# Comparison

| Feature | Shallow Copy | Deep Copy |
|----------|--------------|-----------|
| New Main Object | Yes | Yes |
| Value Types | Copied | Copied |
| Reference Types | Reference copied | Object copied |
| Nested Objects | Shared | Independent |
| Performance | Faster | Slower |
| Memory Usage | Lower | Higher |
| Risk of Side Effects | High | None (for copied objects) |

---

# Real-World Analogy

Imagine a student notebook.

### Shallow Copy

You photocopy only the **cover page**, but both notebooks still point to the **same set of inner pages**.

If someone writes on the shared pages, both notebooks appear changed.

---

### Deep Copy

You create a complete duplicate of every page.

Each notebook has its own independent pages.

Writing in one notebook does not affect the other.

---

# When to Use Shallow Copy

Use a shallow copy when:

- Objects contain only value types.
- Reference type fields are immutable (for example, `string`).
- Shared references are acceptable.
- Performance is more important than complete independence.

---

# When to Use Deep Copy

Use a deep copy when:

- Objects contain mutable reference types.
- Changes to the copied object should not affect the original.
- Business objects require complete independence.
- Working with complex object graphs.

Examples

- Employee with Address
- Customer with Orders
- Product with Category
- Company with Departments

---

# Common Misconceptions

### "Assigning one object to another creates a copy."

Incorrect.

```csharp
Employee emp2 = emp1;
```

This does **not** create a new object.

Both variables point to the same object.

Memory

```
emp1
 │
 ▼

Employee

▲
│

emp2
```

---

### "MemberwiseClone() creates a deep copy."

Incorrect.

`MemberwiseClone()` creates only a **shallow copy**.

Nested reference objects remain shared.

---

### "Strings cause problems in shallow copies."

Generally, no.

Although `string` is a reference type, it is **immutable**. Modifying a string creates a new string object rather than changing the existing one, so sharing string references is typically safe.

---

# Best Practices

- Use shallow copy only when shared references are acceptable.
- Use deep copy when objects contain mutable reference types that must be independent.
- Avoid relying solely on `MemberwiseClone()` for complex objects.
- Implement copy constructors or custom `Clone()` methods for full control over copying behavior.
- Carefully consider object graphs with nested references to ensure the chosen copy strategy matches application requirements.

---

# Summary

Shallow copy and deep copy are two techniques for duplicating objects in C#. A shallow copy creates a new top-level object but shares references to nested objects, making it faster but potentially introducing unintended side effects. A deep copy creates completely independent copies of both the object and all referenced objects, ensuring that changes made to the copied object do not affect the original. Choosing between shallow and deep copy depends on the application's requirements for performance, memory usage, and object independence.