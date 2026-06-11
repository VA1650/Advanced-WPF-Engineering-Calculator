# 🧮 Advanced WPF Engineering Calculator

A feature-rich desktop engineering calculator built with C# and WPF, supporting advanced mathematical operations, bitwise logic, trigonometric functions, and base conversions.

![Preview](https://github.com/user-attachments/assets/b7e05252-e7f5-4f3f-b693-265604b350a3)

## 🚀 Key Features

* **Advanced Math:** Native support for $x^y$, $n$-th root ($\sqrt[n]{x}$), Least Common Multiple (LCM), Greatest Common Divisor (GCD), Factorials, and logarithms with custom bases $\log_y(x)$.
* **Trigonometry Engine:** Real-time toggling between **Degree** and **Radian** modes for geometric and algebraic tracking.
* **Bitwise & Base Conversion:** Built-in operations for binary operations (`AND`, `OR`, `XOR`, `NOT`) along with direct casting between `HEX`, `OCT`, `DEC`, and `BIN` formats.
* **State Management:** Fully functional memory cells (`MC`, `MR`, `M+`, `M-`, `MS`) and evaluation history tracking via an interactive expression label.

## 🛠 Technical Architecture Highlights

* **Precision Budgeting:** Uses `decimal` as the primary data type for standard arithmetic to prevent IEEE 754 floating-point rounding errors, explicitly casting to `double` only for performance-critical transcendental functions (`Math.Pow`, `Math.Sin`, etc.).
* **Robust Exception Handling:** Implements defensive programming boundaries checking for arithmetic overflows, domain errors (e.g., negative roots of even degrees, division by zero), and string parsing verification via `decimal.TryParse`.
* **WPF Data Binding:** Uses a clean event-driven code-behind architecture to manage UI updates asynchronously while manipulating the internal evaluator state machine.

---
*Developed as a standalone desktop utility focusing on state management and mathematical edge-case validation in C#.*