# C# Threading Projects

Hands-on projects demonstrating threading concepts with real-world examples.

---

## Project 1: Bank Account System (`BankApp.cs`)

A multi-threaded banking application.

### Features
- Deposit / Withdraw with thread safety
- Transaction history logging
- Balance checking

### Key Concepts Used
| Concept | Why |
|---------|-----|
| `lock` | Prevents race condition on Balance |
| `Thread` | Simulates multiple users accessing account |
| `Join()` | Waits for all operations to complete |
| `List<T>` | Stores transaction history |

### Important Notes
```csharp
lock (_lock)
{
    Balance += amount;  // Only ONE thread can do this at a time
}
```
- Without `lock`, two threads could read Balance=100, both add 50, result=150 (should be 200!)
- Each Bank instance has its own `_lock` (non-static) — different accounts don't block each other

### Run
```bash
cd Project
dotnet run
```

---

## Project 2: Theater Booking System (`Project2/Theaters.cs`)

A multi-threaded seat reservation system.

### Features
- Book seats
- Cancel bookings
- Check seat availability
- Prevents double-booking

### Key Concepts Used
| Concept | Why |
|---------|-----|
| `interface` | Defines contract (ITheater) |
| `static lock` | ALL instances share same lock (one theater) |
| `static array` | Seats shared across all instances |
| Exception handling | Graceful error for double-booking |

### Important Notes
```csharp
private static readonly object _lock = new();  // STATIC = shared
private static int[] seats = {...};            // STATIC = shared
```
- `static` lock means ALL Theaters instances share the same lock
- This is correct here because there's only ONE theater with ONE set of seats
- Different from BankApp where each account is independent

### Run
```bash
cd Project/Project2
dotnet run
```

---

## Quick Reference: When to Use What?

| Scenario | Use |
|----------|-----|
| Protect shared variable | `lock` |
| Wait for thread to finish | `Join()` |
| Run code in background | `new Thread()` |
| Multiple instances share data | `static` fields + `static` lock |
| Each instance has own data | Non-static fields + non-static lock |

---

## Common Mistakes to Avoid

1. **Forgetting `Join()`** — Program exits before threads finish
2. **Not using `lock`** — Race conditions corrupt data
3. **Using `static` lock when you shouldn't** — Unrelated objects block each other
4. **Forgetting to release Mutex** — Deadlock!

---

## Requirements
- .NET 6.0 or later
