# Garbage Collection (GC) in C#

# Introduction

Memory management is one of the most important responsibilities of any programming language. In languages such as C and C++, developers must manually allocate and deallocate memory. If memory is not released properly, it can lead to memory leaks, dangling pointers, and application crashes.

The .NET runtime solves this problem using **Garbage Collection (GC)**. The Garbage Collector is an automatic memory management system provided by the **Common Language Runtime (CLR)**. It automatically identifies objects that are no longer in use and reclaims their memory, allowing developers to focus on application logic instead of manual memory management.

---

# What is Garbage Collection?

**Garbage Collection (GC)** is an automatic memory management process in .NET that identifies objects that are no longer reachable by the application and frees the memory occupied by those objects.

The Garbage Collector only manages **managed memory** (objects allocated on the managed heap). It does not directly manage unmanaged resources such as file handles, database connections, or network sockets.

---

# Why Do We Need Garbage Collection?

Consider the following C++ code.

```cpp
int* number = new int(100);

// Memory allocated

delete number;
```

If the programmer forgets to call `delete`, the allocated memory remains occupied.

```
Memory Allocated

↓

Never Released

↓

Memory Leak
```

In a long-running application, these leaks accumulate and eventually exhaust available memory.

In C#, developers simply create objects.

```csharp
Employee employee = new Employee();
```

When the object is no longer needed, the Garbage Collector automatically removes it.

---

# How Garbage Collection Works

Suppose we create an object.

```csharp
Employee employee = new Employee();
```

Memory

```
Stack

employee
    │
    ▼

Heap

Employee Object
```

If we later remove the reference,

```csharp
employee = null;
```

Memory

```
Stack

employee = null

Heap

Employee Object
```

The object still exists on the heap, but no variable references it.

The object becomes **eligible for garbage collection**.

Eventually, the Garbage Collector removes it.

---

# Reachable and Unreachable Objects

## Reachable Object

An object is **reachable** if at least one valid reference points to it.

Example

```csharp
Employee employee = new Employee();
```

The object is reachable because the variable `employee` references it.

---

## Unreachable Object

An object becomes **unreachable** when no references point to it.

Example

```csharp
Employee employee = new Employee();

employee = null;
```

The object is now unreachable.

It becomes eligible for collection.

---

# Managed Heap

Every object created using the `new` keyword is allocated on the **Managed Heap**.

Example

```csharp
Student student = new Student();
```

Memory

```
Stack

student
   │
   ▼

Heap

Student Object
```

The Garbage Collector continuously manages memory within the managed heap.

---

# Garbage Collection Process

The Garbage Collector performs several steps.

## Step 1 - Identify Unreachable Objects

The GC starts from **root references**.

Roots include:

- Local variables
- Static variables
- CPU registers
- Active method parameters

It checks whether each object can still be reached.

---

## Step 2 - Mark Reachable Objects

Reachable objects are marked as **alive**.

Example

```
Employee

↓

Address

↓

Object

Alive
```

---

## Step 3 - Remove Unreachable Objects

Objects that cannot be reached are considered garbage.

Memory is reclaimed.

---

## Step 4 - Compact Memory

After removing garbage, the GC moves remaining objects together.

Before

```
Object A

Free Space

Object B

Free Space

Object C
```

After

```
Object A

Object B

Object C

Free Space
```

Compaction reduces fragmentation and improves allocation efficiency.

---

# Garbage Collection Generations

The .NET Garbage Collector uses a **generational collection** strategy.

Objects are divided into three generations.

```
Generation 0

↓

Generation 1

↓

Generation 2
```

---

# Generation 0

Generation 0 contains newly created objects.

Example

```csharp
Employee employee = new Employee();
```

The object starts in Generation 0.

Most objects are short-lived.

Examples

- Temporary strings
- Temporary lists
- Method-local objects

Generation 0 is collected most frequently.

---

# Generation 1

Objects that survive a Generation 0 collection are promoted to Generation 1.

Generation 1 acts as a buffer between short-lived and long-lived objects.

---

# Generation 2

Objects that survive multiple collections move to Generation 2.

These objects usually remain in memory for a long time.

Examples

- Application-wide caches
- Singleton objects
- Configuration objects

Generation 2 collections occur less frequently because they are more expensive.

---

# Large Object Heap (LOH)

Objects larger than approximately **85 KB** are allocated in the **Large Object Heap (LOH)**.

Example

```csharp
byte[] data = new byte[100000];
```

The array is placed in the LOH instead of the normal managed heap.

Large objects are collected during Generation 2 collections.

---

# Example of Object Promotion

```
Create Object

↓

Generation 0

↓

Survives Collection

↓

Generation 1

↓

Survives Again

↓

Generation 2
```

---

# Finalization

Some objects need to release unmanaged resources before they are collected.

A class can define a finalizer.

Example

```csharp
class Employee
{
    ~Employee()
    {
        Console.WriteLine("Finalizer Executed");
    }
}
```

The finalizer executes before the object's memory is reclaimed.

However, finalizers delay garbage collection and should be used only when necessary.

---

# IDisposable

The Garbage Collector does **not** automatically release unmanaged resources such as:

- File handles
- Database connections
- Network sockets
- Window handles

These resources should be released using the `IDisposable` pattern.

Example

```csharp
using FileStream stream =
    new FileStream("sample.txt", FileMode.Open);
```

The `using` statement automatically calls `Dispose()`.

---

# Forcing Garbage Collection

The runtime automatically decides when to perform garbage collection.

It is possible to request collection manually.

```csharp
GC.Collect();
```

However, manually calling `GC.Collect()` is generally discouraged because it can reduce application performance. The runtime has much better knowledge of when collection is actually needed.

---

# Useful GC Methods

## Get Total Memory

```csharp
long memory = GC.GetTotalMemory(false);

Console.WriteLine(memory);
```

Returns the approximate number of bytes currently allocated.

---

## Get Generation

```csharp
Employee employee = new Employee();

Console.WriteLine(GC.GetGeneration(employee));
```

Returns the generation in which the object currently resides.

---

## Suppress Finalization

```csharp
GC.SuppressFinalize(this);
```

Prevents the finalizer from running after resources have already been released through `Dispose()`.

---

# Advantages of Garbage Collection

- Automatic memory management
- Prevents most memory leaks
- Eliminates manual memory deallocation
- Reduces dangling pointer issues
- Improves application reliability
- Simplifies development

---

# Limitations of Garbage Collection

- Collection pauses may briefly suspend application execution.
- Developers cannot precisely control when memory is reclaimed.
- Frequent allocation of temporary objects increases GC activity.
- Unmanaged resources must still be released explicitly.

---

# Best Practices

- Allow the Garbage Collector to manage managed memory automatically.
- Avoid unnecessary object creation inside loops.
- Reuse objects when appropriate.
- Use `StringBuilder` for repeated string modifications.
- Dispose unmanaged resources with `using` or `Dispose()`.
- Avoid defining finalizers unless absolutely necessary.
- Do not call `GC.Collect()` unless there is a well-justified, specialized scenario.

---

# Common Misconceptions

### "Setting an object to null immediately frees memory."

Incorrect.

```csharp
Employee employee = new Employee();

employee = null;
```

Setting the reference to `null` only makes the object eligible for collection. The Garbage Collector determines when the memory is actually reclaimed.

---

### "Garbage Collection happens immediately."

Incorrect.

The CLR decides the most appropriate time to perform a collection based on memory usage and allocation patterns.

---

### "Garbage Collection manages unmanaged resources."

Incorrect.

The Garbage Collector manages **managed memory only**. Unmanaged resources such as files, sockets, and database connections should be released using `Dispose()` or the `using` statement.

---

# Summary

Garbage Collection is the automatic memory management system provided by the .NET Common Language Runtime (CLR). It allocates objects on the managed heap, identifies objects that are no longer reachable, reclaims their memory, and compacts the heap to reduce fragmentation. The generational design (Generation 0, Generation 1, and Generation 2) allows the runtime to collect short-lived objects efficiently while minimizing the cost of collecting long-lived objects.

Although the Garbage Collector simplifies memory management by handling managed objects automatically, developers remain responsible for releasing unmanaged resources through the `IDisposable` pattern. A solid understanding of Garbage Collection helps developers write efficient, scalable, and memory-friendly .NET applications.