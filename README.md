# Assignment 04 - Smart Delivery Management System

## Part 01: Theoretical Questions

### Q1: Abstraction

**a) What is Abstraction in Object-Oriented Programming?**
Abstraction is the process of hiding complex implementation details and exposing only the essential features and behaviors of an object. It focuses on *what* an object does rather than *how* it does it, and is achieved in C# using **abstract classes** and **interfaces**.

**b) Why is abstraction considered one of the four pillars of OOP?**
Abstraction is fundamental to OOP because it:
- Reduces code complexity by separating the interface from the underlying implementation.
- Isolates the impact of changes (internal logic can change without breaking external code that relies on the contract).
- Enhances maintainability and scalability, allowing new types to easily integrate into the system by adhering to a unified contract.

---

### Q2: Abstract Classes vs. Interfaces

**a) What is the difference between an Abstract Class and an Interface?**

| Feature | Abstract Class | Interface |
| :--- | :--- | :--- |
| **Implementation** | Can contain both abstract members (no body) and concrete members (with full implementation). | Defines method/property signatures (contracts) without implementation. |
| **Fields & State** | Can contain fields, constants, and constructors. | Cannot contain instance fields or constructors (only properties, methods, events). |
| **Access Modifiers** | Supports `public`, `protected`, `private`, and `internal`. | Members are `public` by default. |
| **Inheritance** | A class can inherit from **only one** abstract class (`is-a` relationship). | A class can implement **multiple** interfaces (`can-do` relationship). |

**b) When would you choose an Interface instead of an Abstract Class?**
- When defining a shared capability or contract (such as `ITrackable` or `IInsurable`) across unrelated classes that do not share a common base hierarchy.
- When a class needs to adopt behaviors from **multiple sources** simultaneously.
- When aiming for loose coupling and **Interface Polymorphism** without enforcing a strict inheritance tree.

**c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?**
- **Multiple Abstract Classes:** **No.** C# does not support multiple class inheritance (to avoid the Diamond Problem); a class can inherit from only one base or abstract class.
- **Multiple Interfaces:** **Yes.** A class can implement multiple interfaces at the same time, separated by commas (e.g., `public abstract class Shipment : ITrackable, IInsurable`).
