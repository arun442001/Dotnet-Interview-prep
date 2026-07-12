# Managed Code and Unmanaged Code in .NET

## Introduction

When developing applications using .NET, one of the fundamental concepts to understand is the difference between **Managed Code** and **Unmanaged Code**.

The .NET Framework and .NET runtime (CLR - Common Language Runtime) provide an execution environment that manages many low-level operations such as memory allocation, garbage collection, exception handling, and security. Code that executes inside this environment is called **managed code**. Code that executes outside this environment is called **unmanaged code**.

Understanding these concepts is essential because every .NET application interacts with both managed and unmanaged resources at some point.

---

# What is Managed Code?

Managed code is code that is executed under the supervision of the **Common Language Runtime (CLR)**.

When you write code in C#, VB.NET, or F#, the source code is not directly converted into machine code. Instead, it follows several stages before execution.

## Compilation Process

```
C# Source Code
        │
        ▼
C# Compiler (Roslyn)
        │
        ▼
IL (Intermediate Language)
        │
        ▼
CLR
        │
        ▼
JIT Compiler
        │
        ▼
Native Machine Code
        │
        ▼
Execution
```

The CLR controls the entire execution process.

---

# How Managed Code Works

Suppose we write the following program.

```csharp
using System;

class Program
{
    static void Main()
    {
        string name = "Arun";
        Console.WriteLine(name);
    }
}
```

### Step 1

The C# compiler compiles this program into **Intermediate Language (IL)**.

IL is CPU-independent code.

---

### Step 2

When the application starts, the CLR loads the assembly.

---

### Step 3

The **JIT (Just-In-Time) Compiler** converts the IL into native machine code.

---

### Step 4

The operating system executes the native machine code.

---

# Responsibilities of CLR

Managed code is called "managed" because the CLR manages many important services automatically.

## 1. Memory Management

The CLR allocates memory for objects on the managed heap.

Example:

```csharp
Person person = new Person();
```

When this object is no longer used, the CLR automatically removes it using the Garbage Collector.

The developer never calls:

```csharp
delete person;
```

or

```cpp
free(person);
```

This greatly reduces programming errors.

---

## 2. Garbage Collection

The Garbage Collector (GC) automatically removes objects that are no longer referenced.

Example

```csharp
Person person = new Person();

person = null;
```

Since no object references remain, the GC eventually removes the object.

Benefits:

- Prevents memory leaks
- Reduces manual memory management
- Improves application reliability

---

## 3. Type Safety

The CLR ensures that objects are used correctly.

Example

```csharp
int number = "Hello";
```

This is invalid.

The compiler prevents assigning a string to an integer.

The CLR also verifies type safety during execution.

---

## 4. Exception Handling

Managed code supports structured exception handling.

Example

```csharp
try
{
    int x = 10;
    int y = 0;

    Console.WriteLine(x / y);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
```

The CLR manages exception propagation.

---

## 5. Security

The CLR provides runtime security.

Examples include:

- Type verification
- Code access verification
- Assembly validation

This helps prevent invalid code execution.

---

## 6. Language Interoperability

One of the biggest advantages of managed code is that multiple .NET languages can work together.

Example

A class library can be written in:

- C#
- VB.NET
- F#

and consumed by any other .NET language.

This is possible because every language compiles into the same Intermediate Language.

---

## 7. Thread Management

The CLR helps manage threads.

Example

```csharp
Task.Run(() =>
{
    Console.WriteLine("Background task");
});
```

The runtime manages many thread-related operations.

---

## 8. Metadata Support

Every .NET assembly contains metadata.

Metadata describes:

- Classes
- Methods
- Properties
- Fields
- Interfaces
- Attributes

Example

Reflection reads metadata.

```csharp
Type type = typeof(Person);

Console.WriteLine(type.Name);
```

---

# Managed Heap

Objects created using the `new` keyword are stored in the Managed Heap.

Example

```csharp
Person person = new Person();
```

Memory Layout

```
Stack
-------------------------
person reference
-------------------------

Managed Heap
-------------------------
Person Object
-------------------------
```

The variable is stored on the stack.

The actual object is stored on the managed heap.

---

# Benefits of Managed Code

- Automatic memory management
- Garbage collection
- Better security
- Type safety
- Cross-language support
- Exception handling
- Easier debugging
- Reduced memory leaks
- High developer productivity

---

# Limitations of Managed Code

Although managed code has many advantages, it also has some limitations.

Examples

- Slight overhead because of the CLR
- Garbage Collection pauses
- Less direct control over memory
- Slower startup because of JIT compilation

---

# What is Unmanaged Code?

Unmanaged code is code that executes directly on the operating system without the CLR.

The operating system is responsible for execution.

The programmer is responsible for:

- Memory allocation
- Memory deallocation
- Resource cleanup
- Pointer management

Languages that produce unmanaged code include:

- C
- C++
- Assembly

---

# How Unmanaged Code Works

Example in C++

```cpp
int* number = new int(100);

delete number;
```

The programmer allocates memory.

The programmer must also free it.

If `delete` is forgotten:

```
Memory Leak
```

occurs.

---

# Characteristics of Unmanaged Code

- Runs directly on the OS
- No CLR
- No Garbage Collector
- Manual memory management
- Faster in low-level operations
- Direct hardware access
- Uses pointers extensively

---

# Memory Management in Unmanaged Code

Example

```cpp
char* text = new char[100];

delete[] text;
```

If memory is never released,

```
Allocated Memory
        │
        ▼
Never Released
        │
        ▼
Memory Leak
```

---

# Advantages of Unmanaged Code

- Maximum performance
- Low-level hardware access
- Direct memory manipulation
- Better for operating systems
- Better for device drivers
- Suitable for game engines

---

# Disadvantages of Unmanaged Code

- Memory leaks
- Pointer errors
- Buffer overflow
- Difficult debugging
- More complex development
- Security risks

---

# Managed vs Unmanaged Memory

Managed

```
Create Object
      │
      ▼
CLR Allocates Memory
      │
      ▼
Use Object
      │
      ▼
GC Cleans Automatically
```

Unmanaged

```
Allocate Memory
      │
      ▼
Use Memory
      │
      ▼
Developer Must Free Memory
```

---

# Comparison

| Feature | Managed Code | Unmanaged Code |
|----------|--------------|----------------|
| Runtime | CLR | Operating System |
| Memory Management | Automatic | Manual |
| Garbage Collection | Yes | No |
| Type Safety | Yes | Limited |
| Exception Handling | CLR Managed | Manual |
| Security | High | Lower |
| Performance | Slight Runtime Overhead | Usually Faster |
| Pointer Usage | Limited | Extensive |
| Examples | C#, VB.NET, F# | C, C++, Assembly |

---

# Interaction Between Managed and Unmanaged Code

Sometimes managed applications need to call native libraries.

Examples include:

- Windows API
- Printer drivers
- Camera SDKs
- Database native libraries
- Hardware SDKs

This interaction is achieved using:

- Platform Invocation Services (P/Invoke)
- COM Interop
- C++/CLI

---

# P/Invoke Example

```csharp
using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll")]
    static extern int MessageBox(
        IntPtr hWnd,
        string text,
        string caption,
        int type);

    static void Main()
    {
        MessageBox(IntPtr.Zero,
                   "Hello",
                   "Managed Calling Unmanaged",
                   0);
    }
}
```

Explanation:

- C# code is managed.
- `user32.dll` is an unmanaged Windows library.
- P/Invoke allows managed code to call native functions.

---

# Unsafe Code

Although C# is a managed language, it supports unsafe code.

Example

```csharp
unsafe
{
    int number = 10;

    int* pointer = &number;

    Console.WriteLine(*pointer);
}
```

Unsafe code enables pointer operations similar to C/C++.

This requires the project to allow unsafe compilation.

Unsafe code should only be used when necessary because it bypasses many CLR safety checks.

---

# Common Examples of Managed Resources

- Objects
- Lists
- Dictionaries
- Arrays
- Strings
- Tasks

Example

```csharp
List<int> numbers = new List<int>();
```

These are automatically cleaned by the Garbage Collector.

---

# Common Examples of Unmanaged Resources

Even in C#, some resources are unmanaged because they are provided by the operating system.

Examples include:

- File handles
- Database connections
- Network sockets
- Window handles
- Printer handles
- Camera handles
- Graphics handles

These resources should be released explicitly using `Dispose()` or the `using` statement.

Example

```csharp
using FileStream stream = new FileStream("sample.txt", FileMode.Open);
```

The `using` statement ensures that unmanaged resources are released promptly.

---

# Why Both Managed and Unmanaged Code Exist

Managed code focuses on:

- Productivity
- Safety
- Reliability
- Easier maintenance

Unmanaged code focuses on:

- Performance
- Hardware access
- System programming
- Fine-grained memory control

Modern applications often use both. For example, a C# application (managed) may call a native graphics library or operating system API (unmanaged) to perform specialized tasks.

---

# Summary

Managed code executes under the control of the CLR, which provides automatic memory management, garbage collection, security, exception handling, and type safety. This allows developers to focus more on business logic rather than low-level resource management.

Unmanaged code executes directly on the operating system without CLR support. It offers greater control over memory and hardware, making it suitable for system-level programming and high-performance scenarios. However, it requires manual memory management and is more prone to errors such as memory leaks and pointer-related bugs.

Understanding the distinction between managed and unmanaged code is fundamental for .NET developers, especially when working with native libraries, optimizing application performance, or managing system resources.