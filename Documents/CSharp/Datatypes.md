# Variables, Arrays, String, and StringBuilder in C#

# Introduction

Variables, arrays, strings, and `StringBuilder` are some of the most fundamental building blocks in C#. Understanding how they work is essential for writing efficient, readable, and maintainable code.

This document explains each concept in detail, including their purpose, syntax, memory behavior, common operations, and best practices.

---

# Variables

## What is a Variable?

A **variable** is a named memory location used to store data. Every variable has:

- A name
- A data type
- A value

The data type determines:

- What kind of data the variable can store.
- How much memory is allocated.
- What operations can be performed on it.

Example

```csharp
int age = 25;
string name = "Arun";
double salary = 50000.75;
bool isActive = true;
```

---

# Variable Declaration

Syntax

```csharp
datatype variableName;
```

Example

```csharp
int number;
```

Declaration allocates memory but does not assign a value.

---

# Variable Initialization

```csharp
int number = 100;
```

The variable is declared and initialized in one statement.

---

# Variable Assignment

```csharp
int number = 100;

number = 200;
```

The old value is replaced with the new value.

---

# Types of Variables

## Local Variable

Declared inside a method.

```csharp
void Display()
{
    int age = 30;
}
```

Scope exists only within the method.

---

## Instance Variable

Declared inside a class but outside methods.

```csharp
class Employee
{
    public string Name;
}
```

Each object gets its own copy.

---

## Static Variable

Shared among all objects.

```csharp
class Employee
{
    public static int Count;
}
```

Only one copy exists regardless of the number of objects.

---

## Constant Variable

Cannot be modified after initialization.

```csharp
const double PI = 3.14159;
```

---

## Readonly Variable

Initialized only during declaration or in the constructor.

```csharp
class Employee
{
    public readonly int Id;

    public Employee(int id)
    {
        Id = id;
    }
}
```

---

# Variable Naming Rules

Valid

```text
studentName
_age
employee1
```

Invalid

```text
1name
student-name
class
```

Variables cannot:

- Start with numbers.
- Contain spaces.
- Use reserved keywords unless prefixed with `@`.

---

# Variable Lifetime

A local variable exists only during method execution.

Example

```csharp
void Test()
{
    int x = 10;
}
```

After the method finishes, the variable is destroyed.

---

# Arrays

## What is an Array?

An **array** is a collection of elements of the same data type stored in contiguous memory locations.

Instead of creating multiple variables,

```csharp
int mark1 = 80;
int mark2 = 90;
int mark3 = 70;
```

you can use an array.

```csharp
int[] marks = { 80, 90, 70 };
```

---

# Why Use Arrays?

Arrays help:

- Store multiple values.
- Reduce code duplication.
- Process data using loops.
- Improve readability.

---

# Declaring an Array

```csharp
int[] numbers;
```

---

# Creating an Array

```csharp
numbers = new int[5];
```

Creates an array capable of storing five integers.

---

# Declaration and Initialization

```csharp
int[] numbers = { 10, 20, 30, 40, 50 };
```

---

# Accessing Elements

```csharp
Console.WriteLine(numbers[0]);
```

Output

```
10
```

Arrays are zero-indexed.

---

# Modifying Elements

```csharp
numbers[2] = 100;
```

---

# Array Length

```csharp
Console.WriteLine(numbers.Length);
```

Output

```
5
```

---

# Iterating Through Arrays

Using `for`

```csharp
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}
```

Using `foreach`

```csharp
foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

---

# Multidimensional Arrays

```csharp
int[,] matrix =
{
    {1,2},
    {3,4}
};
```

Access

```csharp
Console.WriteLine(matrix[1,0]);
```

Output

```
3
```

---

# Jagged Arrays

A jagged array is an array of arrays.

```csharp
int[][] marks =
{
    new int[]{80,90},
    new int[]{70,60,50}
};
```

Each row can have different lengths.

---

# Array Memory

```csharp
int[] numbers = {10,20,30};
```

```
Stack

numbers
   │
   ▼

Heap

----------------
10
20
30
----------------
```

The array object is stored on the heap.

---

# String

## What is a String?

A **string** is a sequence of Unicode characters.

Example

```csharp
string name = "Arun";
```

Although string appears simple, it is actually a **reference type**.

---

# String Characteristics

- Immutable
- Stored on the heap
- Supports many built-in methods
- Represents text

---

# Creating Strings

```csharp
string firstName = "Arun";

string lastName = new string('A',5);
```

---

# String Immutability

Strings cannot be modified after creation.

Example

```csharp
string text = "Hello";

text += " World";
```

Memory

```
"Hello"

↓

New Object

"Hello World"
```

The original string remains unchanged.

A new string object is created.

---

# Common String Operations

## Concatenation

```csharp
string fullName = firstName + " Kumar";
```

---

## Interpolation

```csharp
string message = $"Welcome {firstName}";
```

---

## Length

```csharp
Console.WriteLine(firstName.Length);
```

---

## Uppercase

```csharp
Console.WriteLine(firstName.ToUpper());
```

---

## Lowercase

```csharp
Console.WriteLine(firstName.ToLower());
```

---

## Contains

```csharp
Console.WriteLine(firstName.Contains("ru"));
```

---

## StartsWith

```csharp
Console.WriteLine(firstName.StartsWith("Ar"));
```

---

## EndsWith

```csharp
Console.WriteLine(firstName.EndsWith("un"));
```

---

## Replace

```csharp
string result = firstName.Replace("Ar","Ku");
```

---

## Split

```csharp
string sentence = "C#,Java,Python";

string[] languages = sentence.Split(',');
```

---

## Trim

```csharp
string text = " Hello ";

Console.WriteLine(text.Trim());
```

---

## Substring

```csharp
Console.WriteLine(firstName.Substring(1,3));
```

---

# Why Strings Are Immutable

Reasons include:

- Thread safety
- Better security
- String interning
- Improved reliability

---

# String Interning

The CLR stores identical string literals only once.

Example

```csharp
string a = "Hello";
string b = "Hello";
```

Both variables refer to the same object.

---

# StringBuilder

## What is StringBuilder?

`StringBuilder` is a mutable sequence of characters.

Unlike `string`, it allows modifications without creating new objects every time.

Namespace

```csharp
using System.Text;
```

---

# Why StringBuilder?

Consider

```csharp
string text = "";

for(int i=0;i<1000;i++)
{
    text += i;
}
```

Each concatenation creates a new string object.

This results in:

- More memory usage
- More CPU time
- More garbage collection

`StringBuilder` solves this problem.

---

# Creating a StringBuilder

```csharp
StringBuilder sb = new StringBuilder();
```

With initial text

```csharp
StringBuilder sb = new StringBuilder("Hello");
```

---

# Append

```csharp
sb.Append(" World");
```

Output

```
Hello World
```

---

# AppendLine

```csharp
sb.AppendLine("First Line");

sb.AppendLine("Second Line");
```

---

# Insert

```csharp
sb.Insert(5," C#");
```

---

# Remove

```csharp
sb.Remove(5,3);
```

---

# Replace

```csharp
sb.Replace("Hello","Hi");
```

---

# Clear

```csharp
sb.Clear();
```

---

# Convert to String

```csharp
string result = sb.ToString();
```

---

# String vs StringBuilder

Suppose

```csharp
string text = "";

for(int i=1;i<=1000;i++)
{
    text += i;
}
```

This creates thousands of temporary string objects.

Using `StringBuilder`

```csharp
StringBuilder sb = new StringBuilder();

for(int i=1;i<=1000;i++)
{
    sb.Append(i);
}
```

Only one object is modified repeatedly.

---

# Memory Comparison

String

```
Hello

↓

Hello World

↓

Hello World C#

↓

Hello World C# Programming
```

Every modification creates a new object.

---

StringBuilder

```
Single Object

↓

Append

↓

Append

↓

Append
```

The same object is reused.

---

# When to Use String

Use `string` when:

- Text rarely changes.
- Simple concatenation is sufficient.
- Readability is more important.
- Small amounts of text are involved.

Examples

- Names
- Email addresses
- Product IDs
- Messages

---

# When to Use StringBuilder

Use `StringBuilder` when:

- Text changes frequently.
- Large loops perform concatenation.
- Large reports are generated.
- Dynamic SQL queries are built.
- Log files are generated.

---

# Comparison

| Feature | String | StringBuilder |
|----------|--------|---------------|
| Type | Reference Type | Reference Type |
| Mutable | No | Yes |
| Performance | Slower for repeated modifications | Faster for repeated modifications |
| Memory Usage | Higher when modified repeatedly | Lower for repeated modifications |
| Namespace | System | System.Text |

---

# Summary

Variables are named storage locations that hold data of a specific type. Arrays allow multiple values of the same type to be stored and accessed efficiently using indexes. Strings represent immutable sequences of characters and are ideal for fixed or infrequently modified text. `StringBuilder` provides a mutable character buffer, making it the preferred choice for scenarios involving frequent string modifications or large-scale text construction. Understanding these concepts is essential for writing efficient, maintainable, and high-performance C# applications.