<div align="center">

# 🧮 NumeriSolve — Numerical Methods Solver

**A powerful Windows desktop application for solving numerical methods problems interactively.**

[![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?style=for-the-badge&logo=windows)](https://www.microsoft.com/windows)
[![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Framework](https://img.shields.io/badge/.NET_Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

</div>

---

## 📖 Overview

**NumeriSolve** is a feature-rich Windows Forms desktop application built with **C#** and **.NET Framework 4.7.2** that brings the world of numerical methods to life through an intuitive graphical interface.

Designed for **engineering students**, **mathematics enthusiasts**, and **academics**, the app covers three major domains of numerical analysis:

- 🔁 **Root-Finding Methods** — locate roots of nonlinear equations
- 🔢 **Linear System Solvers** — solve systems of simultaneous equations
- 📉 **Optimization Methods** — find minima and maxima of functions

Each solver accepts standard mathematical notation, computes results iteratively, and displays a **full step-by-step iteration table** — making it ideal for learning, verification, and coursework.

---

## ✨ Features

### 🔁 Chapter 1 — Root-Finding Methods
| Method | Description |
|--------|-------------|
| **Bisection** | Bracketing method that halves the search interval each step |
| **False Position (Regula Falsi)** | Improved bracketing using linear interpolation |
| **Simple Fixed-Point Iteration** | Iterative substitution to converge to a fixed point |
| **Newton-Raphson** | Fast open method using derivative information |
| **Secant Method** | Derivative-free open method using finite differences |

### 🔢 Chapter 2 — Linear System Solvers
| Method | Description |
|--------|-------------|
| **Gaussian Elimination** | Row reduction to upper triangular form |
| **Gauss-Jordan Elimination** | Full reduction to reduced row echelon form |
| **LU Decomposition** | Factorization into lower and upper triangular matrices |
| **Cramer's Rule** | Determinant-based direct solution |

### 📉 Chapter 3 — Optimization Methods
| Method | Description |
|--------|-------------|
| **Golden Section Search** | Bracket narrowing using the golden ratio (min/max) |
| **Gradient-Based Optimization** | Derivative-driven minimization/maximization |

### 🌟 General Features
- ✅ **Custom function parser** — accepts natural math expressions (`sin(x)`, `cos(x)`, `sqrt(x)`, `exp(x)`, `log(x)`, `x^n`)
- ✅ **Iteration tables** — every step shown in a sortable `DataGridView`
- ✅ **Configurable tolerance** — set your own error threshold (`ε`)
- ✅ **Symbolic math engine** — powered by [AngouriMath](https://github.com/asc-community/AngouriMath) for advanced expression evaluation
- ✅ **Multi-chapter navigation** — clean side-panel layout for switching between method categories
- ✅ **Windows Forms UI** — responsive, native, and lightweight

---

## 🛠️ Tech Stack

| Component | Technology |
|-----------|------------|
| **Language** | C# |
| **Framework** | .NET Framework 4.7.2 |
| **UI Toolkit** | Windows Forms (WinForms) |
| **Math Engine** | AngouriMath 1.3.0 |
| **Parser Runtime** | ANTLR4 Runtime 4.9.2 |
| **IDE** | Visual Studio 2019 / 2022 |
| **Target OS** | Windows 10 / 11 |

---

## 📸 Screenshots

> 💡 *Replace the placeholders below with actual screenshots from your application.*

### Main Dashboard
![Main Dashboard](screenshots/main_dashboard.png)

### Bisection Method — Step-by-Step Table
![Bisection Method](screenshots/bisection_method.png)

### Linear Systems — Gaussian Elimination
![Gaussian Elimination](screenshots/gaussian_elimination.png)

### Optimization — Golden Section Search
![Golden Section](screenshots/golden_section.png)

---

## 🚀 Getting Started

### Prerequisites

Before running the project, make sure you have:

- [Visual Studio 2019 or 2022](https://visualstudio.microsoft.com/) (Community edition is free)
- **.NET Framework 4.7.2** SDK (included with Visual Studio)
- Windows 10 or later

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/your-username/NumeriSolve.git
cd NumeriSolve
```

**2. Open the solution in Visual Studio**

```
File → Open → Project/Solution → select "Numrical App.sln"
```

**3. Restore NuGet packages**

Visual Studio will prompt you automatically. Alternatively, open the **Package Manager Console** and run:

```powershell
Update-Package -reinstall
```

**4. Build the solution**

```
Build → Build Solution  (or press Ctrl+Shift+B)
```

**5. Run the application**

```
Debug → Start Debugging  (or press F5)
```

The application will launch and open the main dashboard.

---

## 📋 Usage

### Root-Finding (Chapter 1)

1. Launch the app — the **Chapter 1** dashboard opens by default.
2. Click a method from the side panel (e.g., **Bisection**).
3. Enter your equation in the input field using standard notation:
   - Polynomials: `x^3 - 2x + 1`
   - Trigonometric: `sin(x) - 0.5`
   - Exponential: `exp(x) - 3`
4. Provide the required bounds (`xl`, `xu`) and the tolerance (`ε`).
5. Click **Solve** — the iteration table populates instantly with all intermediate steps and the final root is displayed.

### Linear Systems (Chapter 2)

1. Navigate to **Chapter 2** using the navigation panel.
2. Select a method (e.g., **Gauss-Jordan**).
3. Input the coefficients of your system matrix and the constants vector.
4. Press **Solve** to view the solution vector and elimination steps.

### Optimization (Chapter 3)

1. Navigate to **Chapter 3** from the navigation panel.
2. Select **Golden Section** or **Gradient** method.
3. Enter your function, bounds, number of iterations, and whether to find a **minimum** or **maximum**.
4. Click **Solve** to see the bracketing steps and the optimal `x` value.

---

## 🗂️ Project Structure

```
NumeriSolve/
│
├── Numrical App.sln                  # Visual Studio solution file
│
└── Numrical App/                     # Main project directory
    ├── Program.cs                    # Application entry point
    │
    ├── Form1.cs                      # Splash / startup form
    ├── MainForm.cs                   # Chapter 1 — Root-Finding dashboard
    ├── MainFormch2.cs                # Chapter 2 — Linear Systems dashboard
    ├── MainFormCh3.cs                # Chapter 3 — Optimization dashboard
    │
    ├── BisectionForm.cs              # Bisection method solver
    ├── FalsePoitionForm.cs           # False Position method solver
    ├── SimpleFixedForm.cs            # Fixed-Point Iteration solver
    ├── NewtonForm.cs                 # Newton-Raphson method solver
    ├── SecantForm.cs                 # Secant method solver
    │
    ├── Gauss.cs                      # Gaussian Elimination solver
    ├── GaussJordan.cs                # Gauss-Jordan Elimination solver
    ├── LUdocomposition.cs            # LU Decomposition solver
    ├── Cramer.cs                     # Cramer's Rule solver
    │
    ├── GoldenSection.cs              # Golden Section optimization solver
    ├── Gradient.cs                   # Gradient-based optimization solver
    │
    ├── Resources/                    # Icons and image assets
    ├── Properties/                   # Assembly info and app settings
    ├── App.config                    # Runtime configuration
    ├── packages.config               # NuGet dependency manifest
    └── mathematics.ico               # Application icon
```

---

## 🔮 Future Improvements

- [ ] **📊 Graph plotting** — visualize the function and the iterative convergence path using `OxyPlot` or `LiveCharts`
- [ ] **🖨️ Export results** — save iteration tables to PDF or Excel (`.xlsx`)
- [ ] **🧩 Additional methods** — Muller's method, Regula Falsi with Illinois modification, Conjugate Gradient
- [ ] **⚡ WPF migration** — modernize the UI using WPF with MVVM for a richer visual experience
- [ ] **🌐 Localization** — full English/Arabic language toggle throughout the UI
- [ ] **📱 .NET MAUI port** — cross-platform desktop version supporting macOS and Linux
- [ ] **🧪 Unit tests** — automated test coverage for all numerical kernels to ensure accuracy

---

## 🤝 Contributing

Contributions are welcome and appreciated! Here's how you can help:

1. **Fork** this repository
2. **Create** a feature branch:
   ```bash
   git checkout -b feature/add-muller-method
   ```
3. **Commit** your changes with a descriptive message:
   ```bash
   git commit -m "feat: add Muller's method for complex roots"
   ```
4. **Push** to your fork:
   ```bash
   git push origin feature/add-muller-method
   ```
5. **Open a Pull Request** — describe what you changed and why.

> Please follow clean code practices and add comments where the algorithm logic is non-trivial.

---

## 📄 License

This project is licensed under the **MIT License** — you are free to use, modify, and distribute it with attribution.

```
MIT License

Copyright (c) 2026

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.
```

---

<div align="center">

Made with ❤️ using **C# & .NET Framework**

⭐ If this project helped you, consider giving it a star on GitHub!

</div>
