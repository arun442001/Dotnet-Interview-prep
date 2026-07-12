# Generics in C#

# Introduction

Generics are one of the most powerful features in C#. They allow developers to create **classes, methods, interfaces, delegates, and collections that work with different data types while maintaining type safety**.

Before generics were introduced, developers often used the `object` type to write reusable code. However, using `object` required explicit type casting and introduced the possibility of runtime errors. Generics solve these problems by allowing types to be specified at compile time.

Generics improve:

- Code reusability
- Type safety
- Performance
- Maintainability
- Readability

---

# What are Generics?

A **Generic** is a type or method that is defined with one or more **type parameters**.

Instead of working with a specific data type like `int` or `string`, a generic uses a placeholder type.

Example

```csharp
public class Box<T>
{
    public T Value { get; set; }
}
```

Here,

`T` is a **type parameter**.

When creating an object, the actual type is specified.

```csharp
Box<int> intBox = new Box<int>();

Box<string> stringBox = new Box<string>();
```

The same class works with different data types.

---

# Why Do We Need Generics?

Before generics, reusable code often relied on the `object` type.

Example

```csharp
public class Box
{
    public object Value { get; set; }
}
```

Usage

```csharp
Box box = new Box();

box.Value = 100;

int number = (int)box.Value;
```

Problems

- Requires explicit casting.
- Runtime casting errors are possible.
- Boxing and unboxing occur for value types.
- Reduced performance.
- Less readable code.

Generics eliminate these issues.

---

# Generic Class

A generic class uses one or more type parameters.

Example

```csharp
public class Box<T>
{
    public T Value { get; set; }

    public void Display()
    {
        Console.WriteLine(Value);
    }
}
```

Usage

```csharp
Box<int> box1 = new Box<int>();

box1.Value = 100;

Box<string> box2 = new Box<string>();

box2.Value = "Hello";
```

Output

```
100

Hello
```

---

# Generic Method

Methods can also be generic.

Example

```csharp
public static void Print<T>(T value)
{
    Console.WriteLine(value);
}
```

Usage

```csharp
Print<int>(100);

Print<string>("Hello");

Print<double>(25.5);
```

Output

```
100

Hello

25.5
```

Often, the compiler can infer the type argument.

```csharp
Print(100);

Print("Hello");
```

---

# Generic Interface

Interfaces can be generic.

Example

```csharp
public interface IRepository<T>
{
    void Add(T item);

    T GetById(int id);
}
```

Implementation

```csharp
public class EmployeeRepository : IRepository<Employee>
{
    public void Add(Employee item)
    {
    }

    public Employee GetById(int id)
    {
        return new Employee();
    }
}
```

---

# Generic Delegate

Delegates can also use generics.

Example

```csharp
public delegate T Calculator<T>(T x, T y);
```

---

# Multiple Type Parameters

Generics can have multiple type parameters.

Example

```csharp
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }

    public TValue Value { get; set; }
}
```

Usage

```csharp
Pair<int, string> student =
    new Pair<int, string>();

student.Key = 1;

student.Value = "Arun";
```

---

# Generic Collections

The .NET Framework provides many generic collections.

Examples

```csharp
List<int>

Dictionary<int, string>

Queue<string>

Stack<double>

HashSet<int>
```

Example

```csharp
List<string> names = new List<string>();

names.Add("Arun");

names.Add("Kumar");
```

Without generics, collections would store objects as `object`, requiring casting.

---

# Type Safety

Generics provide compile-time type checking.

Example

```csharp
List<int> numbers =
    new List<int>();

numbers.Add(10);

numbers.Add(20);

// numbers.Add("Hello");
```

The last statement causes a compile-time error.

Without generics, the error would occur only at runtime.

---

# Performance Benefits

Generics improve performance by avoiding **boxing** and **unboxing**.

Without generics

```csharp
ArrayList list = new ArrayList();

list.Add(100);
```

The integer is boxed.

Retrieving

```csharp
int number = (int)list[0];
```

The value is unboxed.

With generics

```csharp
List<int> list =
    new List<int>();

list.Add(100);
```

No boxing or unboxing occurs.

This improves performance, especially for value types.

---

# Generic Constraints

Sometimes a generic type should accept only certain kinds of types.

Constraints enforce these rules.

---

## where class

Allows only reference types.

```csharp
public class Repository<T>
    where T : class
{
}
```

Valid

```csharp
Repository<Employee>
```

Invalid

```csharp
Repository<int>
```

---

## where struct

Allows only value types.

```csharp
public class Storage<T>
    where T : struct
{
}
```

Valid

```csharp
Storage<int>
```

Invalid

```csharp
Storage<string>
```

---

## where new()

Requires a public parameterless constructor.

```csharp
public class Factory<T>
    where T : new()
{
    public T Create()
    {
        return new T();
    }
}
```

---

## where BaseClass

Requires inheritance.

```csharp
public class Repository<T>
    where T : Employee
{
}
```

Only `Employee` or its derived classes are allowed.

---

## where Interface

Requires implementation of an interface.

```csharp
public class Logger<T>
    where T : ILogger
{
}
```

---

## Multiple Constraints

```csharp
public class Service<T>
    where T : Employee, ILogger, new()
{
}
```

The type must:

- Inherit from `Employee`
- Implement `ILogger`
- Have a public parameterless constructor

---

# Generic Repository Example

```csharp
public interface IRepository<T>
{
    void Add(T entity);

    void Delete(T entity);

    IEnumerable<T> GetAll();
}
```

Implementation

```csharp
public class Repository<T> : IRepository<T>
{
    private readonly List<T> items =
        new List<T>();

    public void Add(T entity)
    {
        items.Add(entity);
    }

    public void Delete(T entity)
    {
        items.Remove(entity);
    }

    public IEnumerable<T> GetAll()
    {
        return items;
    }
}
```

The same repository works for any entity type.

---

# Built-in Generic Types

Some commonly used generic types include:

- List<T>
- Dictionary<TKey, TValue>
- Queue<T>
- Stack<T>
- HashSet<T>
- LinkedList<T>
- Nullable<T>
- Task<T>
- IEnumerable<T>
- IComparer<T>
- IEqualityComparer<T>

---

# Generics vs Object

Without Generics

```csharp
public class Box
{
    public object Value;
}
```

Problems

- No compile-time type safety.
- Requires casting.
- Boxing and unboxing.
- Runtime exceptions.

---

With Generics

```csharp
public class Box<T>
{
    public T Value;
}
```

Benefits

- Compile-time type checking.
- No casting.
- Better performance.
- Cleaner code.

---

# Common Type Parameter Names

Although any valid identifier can be used, these conventions are widely followed:

| Type Parameter | Meaning |
|---------------|---------|
| T | Type |
| TKey | Key type |
| TValue | Value type |
| TResult | Return type |
| TInput | Input type |
| TOutput | Output type |
| TEntity | Entity type |

---

# Best Practices

- Use generics instead of `object` whenever possible.
- Prefer generic collections (`List<T>`, `Dictionary<TKey, TValue>`) over non-generic collections (`ArrayList`, `Hashtable`).
- Apply constraints when specific capabilities are required.
- Use meaningful type parameter names when multiple parameters are involved.
- Avoid unnecessary generic complexity.

---

# Common Misconceptions

### "Generics are only for collections."

Incorrect.

Generics can be used with:

- Classes
- Methods
- Interfaces
- Delegates
- Records
- Constraints

---

### "Generics use object internally."

Incorrect.

Generics preserve the actual type information and provide compile-time type safety. They are not simply wrappers around `object`.

---

### "Generics always improve performance."

Not always.

For **value types**, generics avoid boxing and unboxing, often improving performance. For **reference types**, the primary benefits are type safety and cleaner code rather than significant performance gains.

---

# Summary

Generics enable developers to write reusable, type-safe, and efficient code by allowing classes, methods, interfaces, and delegates to operate with different data types without sacrificing compile-time type checking. They eliminate the need for explicit casting, reduce runtime errors, and improve performance by avoiding unnecessary boxing and unboxing. Generics form the foundation of many .NET APIs, including collections such as `List<T>` and `Dictionary<TKey, TValue>`, making them an essential feature for building scalable and maintainable C# applications.