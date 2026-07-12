# Value Types vs Reference Types in C#

## Introduction

One of the most important concepts in C# is understanding the difference between **Value Types** and **Reference Types**. Every variable you create belongs to one of these two categories, and this determines how memory is allocated, copied, passed to methods, and managed by the .NET runtime.

Choosing the appropriate type affects performance, memory usage, and application behavior.

---

# What are Value Types?

A **Value Type** directly stores its own value.

When you create a value type variable, the actual data is stored inside that variable. Each variable has its own independent copy of the value.

Most value types are stored on the **stack** (although they can also exist inside objects on the heap when they are fields of a reference type).

---

# Examples of Value Types

Built-in value types include:

- int
- long
- short
- byte
- float
- double
- decimal
- bool
- char

User-defined value types include:

- struct
- enum

Example

```csharp
int age = 25;
double salary = 55000.50;
bool isActive = true;
char grade = 'A';
```

Each variable directly contains its value.

---

# Memory Representation

```csharp
int number = 100;
```

Memory

```
Stack
--------------------
number = 100
--------------------
```

The value `100` is stored directly inside the variable.

---

# Copying Value Types

When one value type is assigned to another, a **copy of the value** is created.

Example

```csharp
int a = 10;

int b = a;

b = 20;
```

Memory

```
a = 10

b = 20
```

Changing `b` does not affect `a`.

Output

```text
a = 10
b = 20
```

Each variable has its own independent copy.

---

# Passing Value Types to Methods

By default, value types are passed **by value**.

Example

```csharp
void Increment(int number)
{
    number++;
}

int value = 10;

Increment(value);

Console.WriteLine(value);
```

Output

```
10
```

Why?

Because the method receives a copy of the original value.

Memory

```
value = 10

Method receives

number = 10

number becomes 11

Original remains 10
```

---

# Passing Value Types by Reference

Using the `ref` keyword, the original variable is passed.

Example

```csharp
void Increment(ref int number)
{
    number++;
}

int value = 10;

Increment(ref value);

Console.WriteLine(value);
```

Output

```
11
```

---

# What are Reference Types?

A **Reference Type** stores a reference (memory address) to an object rather than storing the object itself.

The object is stored on the **managed heap**, while the variable stores a reference to that object.

---

# Examples of Reference Types

Reference types include:

- class
- object
- string
- array
- delegate
- interface
- record (class)

Example

```csharp
Person person = new Person();
```

The variable does not contain the object.

It contains the memory address of the object.

---

# Memory Representation

```csharp
Person person = new Person();
```

Memory

```
Stack
--------------------
person
   │
   ▼
Heap
--------------------
Person Object
--------------------
```

The variable points to the object stored on the heap.

---

# Copying Reference Types

When one reference variable is assigned to another, **only the reference is copied**, not the object.

Example

```csharp
Person p1 = new Person();

p1.Name = "Arun";

Person p2 = p1;

p2.Name = "Kumar";
```

Memory

```
Stack

p1 ----\
         \
          ▼
Heap
--------------------
Name = Kumar
--------------------
         ▲
         /
p2 -----/
```

Both variables point to the same object.

Output

```text
p1.Name = Kumar

p2.Name = Kumar
```

---

# Passing Reference Types to Methods

Reference types are passed by value **of the reference**.

Example

```csharp
void ChangeName(Person person)
{
    person.Name = "Arun";
}

Person p = new Person();

p.Name = "Raj";

ChangeName(p);

Console.WriteLine(p.Name);
```

Output

```
Arun
```

The object changes because both variables refer to the same object.

---

# Reassigning Reference Variables

Example

```csharp
void Change(Person person)
{
    person = new Person();

    person.Name = "New";
}
```

Calling

```csharp
Person p = new Person();

p.Name = "Old";

Change(p);

Console.WriteLine(p.Name);
```

Output

```
Old
```

Why?

The method changes only its local copy of the reference.

The caller still points to the original object.

---

# Passing Reference Types Using ref

Example

```csharp
void Change(ref Person person)
{
    person = new Person();

    person.Name = "New";
}
```

Now

```csharp
Person p = new Person();

p.Name = "Old";

Change(ref p);

Console.WriteLine(p.Name);
```

Output

```
New
```

Using `ref` changes the caller's reference.

---

# Value Types Inside Reference Types

Example

```csharp
class Employee
{
    public int Age;
}
```

Memory

```
Stack

employee
    │
    ▼

Heap

Employee Object

Age = 30
```

Although `Age` is a value type, it is stored inside the object on the heap because it is a field of a reference type.

---

# Nullable Value Types

Normally,

```csharp
int number;
```

cannot store `null`.

To allow null values,

```csharp
int? number = null;
```

or

```csharp
Nullable<int> number = null;
```

---

# String: A Special Reference Type

`string` is a reference type.

Example

```csharp
string name = "Arun";
```

However, strings behave like value types because they are **immutable**.

Example

```csharp
string s1 = "Hello";

string s2 = s1;

s2 = "World";
```

Output

```
s1 = Hello

s2 = World
```

The original string is not modified. A new string object is created.

---

# Struct vs Class

A struct is a value type.

Example

```csharp
struct Point
{
    public int X;
    public int Y;
}
```

A class is a reference type.

Example

```csharp
class Employee
{
    public string Name;
}
```

Structs are copied by value.

Classes are copied by reference.

---

# Boxing

Boxing converts a value type into a reference type (`object`).

Example

```csharp
int number = 100;

object obj = number;
```

Process

```
Value Type

100

      │

      ▼

Heap Object

100
```

The value is copied into an object on the heap.

---

# Unboxing

Unboxing converts an object back into a value type.

Example

```csharp
object obj = 100;

int number = (int)obj;
```

The value is extracted from the object.

---

# Comparison

| Feature | Value Type | Reference Type |
|----------|------------|----------------|
| Stores | Actual value | Memory reference |
| Memory | Usually Stack | Heap (object), reference on Stack |
| Copy Behavior | Copies value | Copies reference |
| Null Allowed | No (except nullable) | Yes |
| Performance | Faster for small data | Better for large/shared objects |
| Garbage Collection | Not directly | Managed by Garbage Collector |
| Examples | int, bool, char, struct, enum | class, object, string, array, delegate |

---

# When to Use Value Types

Use value types when:

- The data is small.
- The value represents a single piece of information.
- Objects do not need shared identity.
- Performance is important.
- Immutability is preferred.

Examples

- Age
- Salary
- Temperature
- Coordinates
- Date
- Time

---

# When to Use Reference Types

Use reference types when:

- Objects are large.
- Multiple variables need to share the same object.
- Data changes frequently.
- Inheritance is required.
- Complex business objects are involved.

Examples

- Customer
- Employee
- Product
- Order
- Invoice
- Shopping Cart

---

# Summary

Value types store the actual data directly and are typically allocated on the stack. Assigning or passing a value type creates an independent copy of the value. They are lightweight, efficient, and ideal for representing simple data.

Reference types store a reference to an object that resides on the managed heap. Multiple variables can refer to the same object, so changes made through one reference are visible through all other references to that object. Reference types are suitable for modeling complex entities and supporting object-oriented features such as inheritance and polymorphism.

Understanding the distinction between value types and reference types is fundamental to writing efficient, predictable, and maintainable C# applications.