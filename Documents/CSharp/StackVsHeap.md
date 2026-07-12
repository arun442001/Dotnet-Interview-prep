
# Stack vs Heap in C#

# Introduction

Memory management is one of the core concepts of the .NET runtime. Whenever a C# application executes, the runtime allocates memory to store variables and objects. This memory is primarily divided into two areas:

- **Stack Memory**
- **Heap Memory**

Understanding the differences between the stack and the heap is essential because it explains how variables are stored, how objects are created, how memory is managed, and why some operations are faster than others.

---

# What is Stack Memory?

The **Stack** is a region of memory used for storing **value types**, method parameters, local variables, and references to objects.

It follows the **Last In, First Out (LIFO)** principle.

Whenever a method is called, a new stack frame is created. When the method finishes execution, the stack frame is automatically removed.

The developer does not need to manually allocate or free stack memory.

---

# Characteristics of Stack Memory

- Stores local variables.
- Stores method parameters.
- Stores value types.
- Stores references to heap objects.
- Memory allocation and deallocation are automatic.
- Very fast access.
- Limited memory size.
- Uses Last In, First Out (LIFO).

---

# How Stack Memory Works

Consider the following code:

```csharp
void Display()
{
    int age = 25;
    double salary = 50000;
}
```

Memory representation:

```
Stack

-----------------------
salary = 50000
-----------------------
age = 25
-----------------------
Display() Stack Frame
-----------------------
```

When the `Display()` method completes, the entire stack frame is removed automatically.

---

# Stack Frames

Each method call creates a **stack frame**.

Example

```csharp
static void Main()
{
    MethodA();
}

static void MethodA()
{
    MethodB();
}

static void MethodB()
{
    int number = 10;
}
```

Execution

```
Main()

↓

MethodA()

↓

MethodB()
```

Memory

```
---------------------
MethodB Frame
---------------------

---------------------
MethodA Frame
---------------------

---------------------
Main Frame
---------------------
```

When `MethodB()` finishes, its frame is removed first.

Then `MethodA()`.

Finally `Main()`.

---

# Advantages of Stack Memory

- Very fast allocation
- Automatic cleanup
- No Garbage Collection required
- Efficient for temporary data
- Thread-safe because each thread has its own stack

---

# Limitations of Stack Memory

- Small memory size
- Cannot store very large objects
- Lifetime is limited to method execution

---

# What is Heap Memory?

The **Heap** is a region of memory used for storing **reference type objects**.

Whenever an object is created using the `new` keyword, memory is allocated on the managed heap.

Example

```csharp
Employee employee = new Employee();
```

The object is created on the heap, while the variable `employee` stores a reference to that object.

---

# Characteristics of Heap Memory

- Stores objects.
- Stores arrays.
- Stores strings.
- Stores class instances.
- Shared across the application.
- Managed by the Garbage Collector.
- Larger than the stack.
- Slightly slower than stack memory.

---

# Heap Memory Example

```csharp
Employee employee = new Employee();

employee.Name = "Arun";
```

Memory representation

```
Stack

employee
    │
    ▼

Heap

-------------------------
Employee Object

Name = Arun
-------------------------
```

The variable contains only a reference.

The actual object is stored on the heap.

---

# Object Creation

Every time the `new` keyword is used,

```csharp
Customer customer = new Customer();
```

the CLR performs the following steps:

1. Allocates memory on the heap.
2. Initializes object fields.
3. Executes the constructor.
4. Returns the memory reference.
5. Stores the reference in the stack variable.

---

# Garbage Collection

Objects stored on the heap are removed by the **Garbage Collector (GC)**.

Example

```csharp
Employee employee = new Employee();

employee = null;
```

If no references point to the object,

```
Object

↓

Unreachable

↓

Garbage Collector removes it
```

The developer does not manually free heap memory.

---

# Stack and Heap Together

Example

```csharp
class Employee
{
    public int Age;
}

Employee emp = new Employee();

emp.Age = 30;
```

Memory

```
Stack

emp
 │
 ▼

Heap

--------------------
Employee Object

Age = 30
--------------------
```

Notice:

- `emp` is stored on the stack.
- The `Employee` object is stored on the heap.
- The `Age` field is a value type but is stored inside the heap because it belongs to the object.

---

# Value Types and Stack

Example

```csharp
int number = 100;
```

Memory

```
Stack

number = 100
```

The value is stored directly inside the variable.

---

# Reference Types and Heap

Example

```csharp
Person person = new Person();
```

Memory

```
Stack

person
   │
   ▼

Heap

Person Object
```

---

# Method Calls

Example

```csharp
void Test()
{
    int number = 10;

    Employee employee = new Employee();
}
```

Memory

```
Stack Frame

number = 10

employee
   │
   ▼

Heap

Employee Object
```

After the method ends,

```
Stack Frame Removed
```

The object on the heap remains until the Garbage Collector determines it is no longer reachable.

---

# Memory Lifetime

Stack

```
Method Starts

↓

Memory Allocated

↓

Method Ends

↓

Memory Automatically Released
```

Heap

```
Object Created

↓

Object Used

↓

No References

↓

Garbage Collection

↓

Memory Released
```

---

# Performance

Stack memory allocation

- Very fast
- Simple pointer movement
- Automatic cleanup

Heap allocation

- Slower than stack
- Requires object allocation
- Managed by Garbage Collector
- May involve memory compaction

---

# Stack Overflow

The stack has limited memory.

Example

```csharp
void Test()
{
    Test();
}
```

This infinite recursion continuously creates stack frames.

Eventually,

```
StackOverflowException
```

is thrown because the stack runs out of space.

---

# Heap Fragmentation

Frequent allocation and deallocation can create gaps in heap memory.

Example

```
Object A

Free Space

Object B

Free Space

Object C
```

The Garbage Collector periodically compacts memory to reduce fragmentation.

---

# Stack vs Heap Comparison

| Feature | Stack | Heap |
|----------|-------|------|
| Stores | Value types, local variables, method parameters, references | Objects, arrays, strings, class instances |
| Allocation | Automatic | Automatic using `new` |
| Deallocation | Automatic when method ends | Garbage Collector |
| Memory Size | Smaller | Larger |
| Access Speed | Very Fast | Slower than Stack |
| Lifetime | Method scope | Until no references exist |
| Thread Safety | Each thread has its own stack | Shared among threads |
| Fragmentation | No | Possible |
| Overflow | StackOverflowException | OutOfMemoryException (if memory is exhausted) |

---

# Common Misconceptions

### "All value types are always stored on the stack."

Not always.

Example

```csharp
class Employee
{
    public int Age;
}
```

The `Age` field is a value type, but it is stored inside the `Employee` object on the heap.

---

### "All reference types are stored on the heap."

The object is stored on the heap, but the reference variable is typically stored on the stack if it is a local variable.

Example

```csharp
Employee employee = new Employee();
```

```
Stack

employee

↓

Heap

Employee Object
```

---

### "Strings are stored on the stack."

No.

Strings are **reference types** and are stored on the heap. A local string variable holds only a reference to the string object.

---

# Best Practices

- Use value types for small, simple data.
- Use reference types for complex business objects.
- Avoid creating unnecessary temporary objects.
- Prefer `StringBuilder` over repeated string concatenation in loops.
- Be mindful of recursion depth to avoid stack overflows.
- Dispose unmanaged resources promptly using `using` or `Dispose()`.

---

# Summary

The **Stack** is used for storing method execution information such as local variables, parameters, value types, and references to objects. It is highly efficient, automatically managed, and follows a Last In, First Out (LIFO) structure.

The **Heap** is used for storing objects created with the `new` keyword, including class instances, arrays, and strings. It provides larger memory space and is managed by the .NET Garbage Collector, which automatically reclaims memory when objects are no longer reachable.

Together, the stack and heap form the foundation of memory management in C#. Understanding how they work helps developers write efficient, reliable, and high-performance applications.
