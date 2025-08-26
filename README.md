# Polymorphism Demo - .NET Project

## Overview

Software design patterns and object-oriented programming concepts are fundamental building blocks for creating robust and maintainable software systems. They provide tried and tested solutions to common problems in software design and development. Object-oriented programming principles like polymorphism, inheritance, and encapsulation are not just theoretical concepts but practical tools that enable developers to write more flexible, extensible, and maintainable code.

**Polymorphism** is demonstrated in this project. Polymorphism is one of the core principles of object-oriented programming that allows objects of different types to be treated as instances of the same type through a common interface. It enables a single interface to represent different underlying forms (data types). The word "polymorphism" comes from Greek, meaning "many forms." This concept allows for runtime method resolution, where the actual method called depends on the runtime type of the object, not the compile-time type of the reference.

Real-world applications of polymorphism include:

- **Framework Development**: Base classes defining common interfaces while derived classes provide specific implementations
- **Plugin Architecture**: Different plugins implementing the same interface can be used interchangeably
- **GUI Applications**: Different UI controls inheriting from a base control class but providing specific behavior
- **Game Development**: Different game entities (players, enemies, NPCs) sharing common behaviors but with specific implementations
- **Data Processing**: Different data sources (files, databases, APIs) implementing common data access interfaces

## Design

This project demonstrates a classic animal hierarchy that showcases various aspects of polymorphism and inheritance in C#. The system is designed around a base `Animal` class that defines common behavior, with specialized derived classes that override and extend this behavior.

### Class Hierarchy

The project implements a multi-level inheritance hierarchy:

1. **Animal** (Base Class): Defines the fundamental `MakeSound()` virtual method
2. **AnimalKing** (Intermediate Class): Extends Animal and adds `ShowDominance()` method
3. **Concrete Animals**: `Cat`, `Dog` (inherit from Animal), and `Lion` (inherits from AnimalKing)

### Key Polymorphic Concepts Demonstrated

- **Method Overriding**: Each derived class provides its own implementation of `MakeSound()`
- **Virtual/Override Keywords**: Proper use of C# polymorphism mechanisms
- **Multi-level Inheritance**: Lion inherits from AnimalKing, which inherits from Animal
- **Upcasting**: Creating derived objects through base class references
- **Runtime Polymorphism**: Same method call producing different behaviors based on actual object type

![Polymorphism Class Diagram](uml.png)

## Project Structure

```
polymorphism-demo-dotnet/
├── Animals/                          # Main library project
│   ├── Animal.cs                     # Base animal class
│   ├── AnimalKing.cs                 # Intermediate class for royal animals
│   ├── Cat.cs                        # Cat implementation
│   ├── Dog.cs                        # Dog implementation
│   ├── Lion.cs                       # Lion implementation (inherits from AnimalKing)
│   └── Animals.csproj                # Project file
├── UnitTests/                        # Test project
│   ├── PolymorphismUnitTests.cs      # Comprehensive polymorphism tests
│   └── UnitTests.csproj              # Test project file
├── polymorphism-demo.sln             # Solution file
├── polymorphism-class-diagram.puml   # PlantUML diagram source
├── polymorphism-class-diagram.md     # Mermaid diagram source
├── uml.png                           # Generated UML diagram
└── README.md                         # This file
```

## Key Features

### 1. Inheritance Hierarchy
- **Single Inheritance**: Cat and Dog inherit directly from Animal
- **Multi-level Inheritance**: Lion inherits from AnimalKing, which inherits from Animal
- **Method Overriding**: All derived classes override the `MakeSound()` method

### 2. Polymorphic Behavior
- Same method calls produce different outputs based on the actual object type
- Demonstrates runtime method resolution
- Shows the power of virtual method dispatch

### 3. Access Control Through References
- Different reference types (Animal, AnimalKing, Lion) expose different method sets
- Demonstrates how polymorphism can control interface accessibility

## How to Run

### Prerequisites
- .NET 6.0 or later
- Visual Studio, Visual Studio Code, or any .NET-compatible IDE

### Running the Tests

1. **Clone the repository**:
   ```bash
   git clone <repository-url>
   cd polymorphism-demo-dotnet
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Build the solution**:
   ```bash
   dotnet build
   ```

4. **Run all tests**:
   ```bash
   dotnet test UnitTests
   ```

5. **Run tests with detailed output**:
   ```bash
   dotnet test UnitTests --logger "console;verbosity=detailed"
   ```

6. **Run specific test method**:
   ```bash
   dotnet test UnitTests --filter "Test_PolymorphicBehavior"
   ```

### Test Coverage

The project includes comprehensive unit tests that demonstrate:

- **Object Creation**: All animals can be created as Animal type
- **Upcasting**: Lion can be referenced as AnimalKing
- **Type Safety**: AnimalKing cannot be downcast to Lion without explicit casting
- **Polymorphic Behavior**: Same method calls produce different behaviors
- **Inheritance Chain**: Multi-level inheritance verification
- **Method Accessibility**: Different reference types expose appropriate method sets