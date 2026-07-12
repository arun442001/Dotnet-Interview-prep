# ref, out, and in Parameters in C#

# Introduction

When a method is called in C#, arguments are **passed by value** by default. This means the method receives a copy of the variable, and any changes made inside the method do not affect the original variable.

However, there are situations where a method needs to:

- Modify the caller's variable.
- Return multiple values.
- Avoid copying large objects for better performance.

To support these scenarios, C# provides three parameter modifiers:

- `ref`
- `out`
- `in`

Although all three pass arguments **by reference**, they serve different purposes and have different rules.

---

# Passing Parameters by Value (Default Behavior)

Before understanding `ref`, `out`, and `in`, it's important to understand the default behavior.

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

Explanation

The method receives a copy of `value`.

Memory

```
Caller

value = 10

↓

Method

number = 10

number becomes 11

Caller remains 10
```

The original variable is not modified.

---

# Passing Parameters by Reference

When parameters are passed by reference, the method works with the original variable instead of a copy.

Memory

```
Caller Variable

↓

Method Parameter

↓

Same Memory Location
```

Changes made inside the method affect the caller's variable.

C# provides three ways to pass by reference:

- `ref`
- `out`
- `in`

---

# ref Parameter

## What is ref?

The `ref` keyword passes a variable **by reference**.

Both the caller and the called method work with the **same memory location**.

Any modifications made inside the method are reflected in the caller.

---

# Syntax

```csharp
void Increment(ref int number)
{
    number++;
}
```

Calling

```csharp
int value = 10;

Increment(ref value);

Console.WriteLine(value);
```

Output

```
11
```

---

# Memory Representation

```
Caller

value = 10

↓

Same Memory

↓

Method

number
```

Both refer to the same variable.

---

# Rules for ref

- The variable **must be initialized** before calling the method.
- The method can both **read and modify** the variable.
- The `ref` keyword must appear in both the method definition and the method call.

Example

```csharp
int number = 5;

Print(ref number);
```

---

# Example

```csharp
void Swap(ref int x, ref int y)
{
    int temp = x;
    x = y;
    y = temp;
}

int a = 10;
int b = 20;

Swap(ref a, ref b);
```

Output

```
a = 20

b = 10
```

---

# When to Use ref

Use `ref` when:

- The method needs to modify an existing variable.
- The variable already has a value.
- Passing large structs to avoid copying.

---

# out Parameter

## What is out?

The `out` keyword also passes a variable by reference.

However, its main purpose is **returning values from a method**.

Unlike `ref`, the caller does not need to initialize the variable before passing it.

The called method **must assign a value** before returning.

---

# Syntax

```csharp
void GetValues(out int number)
{
    number = 100;
}
```

Calling

```csharp
int result;

GetValues(out result);

Console.WriteLine(result);
```

Output

```
100
```

---

# Rules for out

- The variable does **not** need to be initialized.
- The called method **must assign a value** before returning.
- The compiler ensures that every execution path assigns a value.
- The `out` keyword must appear in both the method definition and the method call.

---

# Example

```csharp
bool TryDivide(int x, int y, out int result)
{
    if (y == 0)
    {
        result = 0;
        return false;
    }

    result = x / y;

    return true;
}
```

Usage

```csharp
int answer;

if (TryDivide(20, 4, out answer))
{
    Console.WriteLine(answer);
}
```

Output

```
5
```

---

# Real-World Example

Many .NET methods use `out`.

Example

```csharp
int number;

bool success =
    int.TryParse("123", out number);
```

If parsing succeeds,

```
number = 123
```

Otherwise,

```
number = 0
```

---

# When to Use out

Use `out` when:

- A method needs to return multiple values.
- A value will always be assigned by the method.
- Following the Try-pattern (`TryParse`, `TryGetValue`, etc.).

---

# in Parameter

## What is in?

The `in` keyword passes a variable **by reference**, but it is **read-only**.

The method can read the value but cannot modify it.

It is useful for passing large value types efficiently without allowing changes.

---

# Syntax

```csharp
void Display(in int number)
{
    Console.WriteLine(number);
}
```

Calling

```csharp
int value = 10;

Display(in value);
```

Output

```
10
```

---

# Rules for in

- The variable must be initialized before calling.
- The method cannot modify the variable.
- The compiler prevents assignments to the parameter.
- The `in` keyword must appear in the method definition. It is optional at the call site (though using it improves readability).

---

# Example

```csharp
void Print(in int number)
{
    Console.WriteLine(number);

    // number++;   // Compilation Error
}
```

Attempting to modify the parameter results in a compile-time error.

---

# Why Use in?

Consider a large structure.

```csharp
struct EmployeeData
{
    public int Id;
    public decimal Salary;
    public DateTime JoiningDate;
}
```

Passing by value copies the entire structure.

```csharp
void Display(EmployeeData data)
```

Using `in`

```csharp
void Display(in EmployeeData data)
```

No copy is created, improving performance while ensuring the data cannot be modified.

---

# Comparison

| Feature | ref | out | in |
|----------|-----|-----|----|
| Passed by Reference | Yes | Yes | Yes |
| Must Initialize Before Call | Yes | No | Yes |
| Method Can Read | Yes | Yes (after assigning) | Yes |
| Method Can Modify | Yes | Yes (must assign) | No |
| Must Assign Before Return | No | Yes | No |
| Main Purpose | Modify an existing value | Return values | Read-only reference for efficiency |

---

# Real-Life Analogy

Imagine handing someone a notebook.

### ref

You give them a notebook that already has information.

They can:

- Read it.
- Erase it.
- Write new information.

Both of you are using the same notebook.

---

### out

You hand them an empty notebook.

They must write something before giving it back.

They cannot return it blank.

---

### in

You give them your notebook.

They can read everything.

They cannot change anything.

---

# Common Mistakes

## Using ref without initialization

```csharp
int number;

Increment(ref number);
```

Compilation Error

The variable must be initialized before using `ref`.

---

## Forgetting to assign out

```csharp
void Test(out int x)
{
}
```

Compilation Error

The compiler requires `x` to be assigned before the method returns.

---

## Modifying an in parameter

```csharp
void Print(in int number)
{
    number++;
}
```

Compilation Error

`in` parameters are read-only.

---

# Best Practices

- Use **`ref`** when a method needs to update an existing variable.
- Use **`out`** when a method needs to return one or more additional values.
- Use **`in`** for large value types that should be passed efficiently without modification.
- Avoid overusing `ref` and `out` because they make method behavior less explicit and can reduce code readability.
- Prefer returning objects or tuples when multiple return values make the API clearer.

---

# Summary

The `ref`, `out`, and `in` keywords all pass arguments by reference, meaning they operate on the caller's original variable instead of creating a copy. The `ref` keyword is used when a method needs to read and modify an already initialized variable. The `out` keyword is intended for returning values from a method and requires the method to assign a value before returning. The `in` keyword provides a read-only reference, allowing large value types to be passed efficiently without permitting modification. Choosing the appropriate modifier improves both the correctness and performance of C# applications.