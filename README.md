# Factory Design Pattern - Notification System

A comprehensive console application demonstrating the **Factory Design Pattern** in C# with a notification system example. This project showcases clean architecture principles, SOLID design patterns, and modern C# features.

## 📋 Table of Contents

- [Overview](#overview)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [How It Works](#how-it-works)
- [Design Pattern Explained](#design-pattern-explained)
- [Getting Started](#getting-started)
- [AI-Assisted Development Opportunities](#ai-assisted-development-opportunities)
- [Contributing](#contributing)
- [License](#license)

## 🎯 Overview

This project demonstrates the **Factory Design Pattern** through a notification system that can send different types of notifications (Email, SMS, Push Notification). The factory pattern encapsulates the object creation logic, making the system extensible and maintainable.

### Key Features

- ✅ Clean Architecture with DDD-inspired layers
- ✅ SOLID principles implementation
- ✅ Dependency Injection using Microsoft.Extensions.DependencyInjection
- ✅ Modern C# 12 features (Primary Constructors, Switch Expressions)
- ✅ Extensible design for adding new notification types

## 📁 Project Structure

```
DesignPatterns.Factory/
├── Domain/                          # Core domain layer
│   └── Notifications/
│       ├── INotification.cs         # Notification interface
│       ├── EmailNotification.cs     # Email implementation
│       ├── SmsNotification.cs       # SMS implementation
│       └── PushNotification.cs      # Push notification implementation
├── Infrastructure/                  # Infrastructure layer
│   └── Factories/
│       └── NotificationFactory.cs   # Factory implementation
├── Application/                     # Application services layer
│   └── Services/
│       └── NotificationSender.cs    # Notification sender service
├── Common/                          # Shared components
│   └── Enums/
│       └── NotificationType.cs      # Notification type enumeration
└── Program.cs                       # Entry point
```

## 🏗️ Architecture

The project follows a layered architecture approach:

### 1. **Domain Layer**
Contains the core business logic and domain entities. The `INotification` interface defines the contract for all notification types.

```csharp
public interface INotification
{
    void Send(string message);
}
```

### 2. **Infrastructure Layer**
Houses the `NotificationFactory` which is responsible for creating notification instances based on the notification type.

```csharp
public sealed class NotificationFactory
{
    public INotification CreateNotification(NotificationType notificationType)
    {
        return notificationType switch
        {
            NotificationType.Email => serviceProvider.GetRequiredService<EmailNotification>(),
            NotificationType.Sms => serviceProvider.GetRequiredService<SmsNotification>(),
            NotificationType.PushNotification => serviceProvider.GetRequiredService<PushNotification>(),
            _ => throw new NotSupportedException()
        };
    }
}
```

### 3. **Application Layer**
Contains application services that orchestrate the business logic. The `NotificationSender` uses the factory to create and send notifications.

### 4. **Common Layer**
Shared components like enumerations and constants used across the application.

## ⚙️ How It Works

### Dependency Injection Setup

```csharp
var services = new ServiceCollection();

// Register notification implementations
services.AddTransient<EmailNotification>();
services.AddTransient<SmsNotification>();
services.AddTransient<PushNotification>();

// Register factory and service
services.AddSingleton<NotificationFactory>();
services.AddTransient<NotificationSender>();

var provider = services.BuildServiceProvider();
```

### Usage

```csharp
var sender = provider.GetRequiredService<NotificationSender>();

sender.SendNotification(NotificationType.Email, "Send welcome mail to Muhammet");
sender.SendNotification(NotificationType.Sms, "Send welcome SMS to Muhammet");
sender.SendNotification(NotificationType.PushNotification, "Send welcome Push Notification to Muhammet");
```

### Output

```
[EMAIL] Send welcome mail to Muhammet
[SMS] Send welcome SMS to Muhammet
[PUSHNOTIFICATION] Send welcome Push Notification to Muhammet
```

## 🎓 Design Pattern Explained

### What is the Factory Pattern?

The **Factory Pattern** is a creational design pattern that provides an interface for creating objects without specifying their exact classes. It encapsulates object creation logic in a separate class (the factory).

### Benefits in This Project

1. **Separation of Concerns**: Object creation is separated from business logic
2. **Flexibility**: Easy to add new notification types without modifying existing code
3. **Testability**: Mock factories can be easily created for unit testing
4. **Maintainability**: Centralized object creation logic
5. **SOLID Compliance**: 
   - **Single Responsibility**: Each class has one responsibility
   - **Open/Closed**: Open for extension, closed for modification
   - **Liskov Substitution**: All notifications are interchangeable via `INotification`
   - **Interface Segregation**: Small, focused interfaces
   - **Dependency Inversion**: Depends on abstractions, not concretions

### When to Use Factory Pattern?

- ✅ When object creation logic is complex
- ✅ When the exact type is determined at runtime
- ✅ When you want to decouple object creation from usage
- ✅ When managing multiple similar classes

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 / VS Code / Rider

### Running the Application

```bash
# Clone the repository
git clone <your-repo-url>

# Navigate to project directory
cd DesignPatterns.Factory

# Restore dependencies
dotnet restore

# Run the application
dotnet run
```

## 🤖 AI-Assisted Development Opportunities

This project is designed to be beginner-friendly and welcomes contributions! You can use AI assistance (ChatGPT, GitHub Copilot, Claude, Gemini, etc.) to help implement the following enhancements:

### 🎯 Beginner-Friendly Improvements

#### 1. **Add New Notification Types**
**AI Prompt Example:**
> "Help me add a WhatsAppNotification class to this Factory Pattern project. It should implement INotification interface and follow the same pattern as EmailNotification."

**What to do:**
- Create a new notification class (e.g., `WhatsAppNotification`, `TelegramNotification`)
- Add the type to `NotificationType` enum
- Update the factory's switch expression
- Register the new type in DI container

#### 2. **Implement Unit Tests**
**AI Prompt Example:**
> "Generate xUnit tests for the NotificationFactory class. Include tests for each notification type and edge cases."

**What to do:**
- Create a test project
- Add tests for factory creation logic
- Test each notification type
- Add tests for error scenarios

#### 3. **Add Logging**
**AI Prompt Example:**
> "Add ILogger support to all notification classes using Microsoft.Extensions.Logging. Show me how to configure it in Program.cs."

**What to do:**
- Add `ILogger<T>` to notification classes
- Log notification sending events
- Configure logging in `Program.cs`

#### 4. **Implement Async/Await**
**AI Prompt Example:**
> "Convert the Send method to async SendAsync with Task return type. Update all related code accordingly."

**What to do:**
- Change `Send` to `SendAsync`
- Return `Task` from the method
- Update all callers to use `await`

#### 5. **Add Configuration Support**
**AI Prompt Example:**
> "Add appsettings.json support to configure notification settings like SMTP host, API keys, etc."

**What to do:**
- Create `appsettings.json`
- Define configuration classes
- Bind configuration to notification classes

#### 6. **Implement Factory Method Pattern**
**AI Prompt Example:**
> "Refactor this Simple Factory to use the Factory Method pattern. Create abstract factory base class and concrete factory implementations."

**What to do:**
- Create abstract factory base class
- Implement concrete factories for each type
- Refactor client code

#### 7. **Add Retry Logic**
**AI Prompt Example:**
> "Add Polly library for retry logic with exponential backoff when sending notifications fails."

**What to do:**
- Install Polly NuGet package
- Configure retry policies
- Wrap notification sending in retry logic

#### 8. **Create a Builder Pattern**
**AI Prompt Example:**
> "Create a NotificationBuilder class to build complex notifications with subject, body, recipients, etc."

**What to do:**
- Implement builder pattern
- Add fluent API
- Integrate with existing factory

#### 9. **Add Validation**
**AI Prompt Example:**
> "Add FluentValidation to validate notification messages before sending. Email should have valid email format, SMS should have length limits, etc."

**What to do:**
- Install FluentValidation
- Create validators for each type
- Integrate validation in send process

#### 10. **Implement Abstract Factory Pattern**
**AI Prompt Example:**
> "Extend this to Abstract Factory pattern to support different notification providers (SendGrid, Twilio, Firebase)."

**What to do:**
- Create provider abstractions
- Implement concrete providers
- Update factory to support providers

### 🎨 Advanced Improvements

- **Add a Plugin System**: Load notification types dynamically from assemblies
- **Implement CQRS Pattern**: Separate command and query responsibilities
- **Add Event Sourcing**: Track notification history
- **Create REST API**: Expose notification sending via API
- **Add Message Queue Support**: Integrate RabbitMQ/Azure Service Bus
- **Implement Circuit Breaker**: Handle service failures gracefully
- **Add Metrics & Monitoring**: Application Insights or Prometheus
- **Create Docker Support**: Containerize the application

### 💡 How to Get AI Help

1. **Choose your AI assistant** (ChatGPT, Claude, Gemini, GitHub Copilot, etc.)
2. **Share the relevant code** from this repository
3. **Ask specific questions** using the prompt examples above
4. **Review and understand** the AI-generated code before implementing
5. **Test thoroughly** to ensure correctness
6. **Follow existing code style** and patterns

## 🤝 Contributing

Contributions are welcome! This project is perfect for practicing design patterns and clean code principles.

### How to Contribute

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/new-notification-type`)
3. **Commit** your changes (`git commit -m 'Add WhatsApp notification support'`)
4. **Push** to the branch (`git push origin feature/new-notification-type`)
5. **Open** a Pull Request

### Pull Request Guidelines

- ✅ Follow existing code style and conventions
- ✅ Add/update unit tests for your changes
- ✅ Update README if adding new features
- ✅ Ensure all tests pass
- ✅ Keep commits atomic and well-described
- ✅ Reference any related issues

### Beginner-Friendly Issues

Look for issues tagged with:
- `good first issue` - Perfect for newcomers
- `help wanted` - We'd love your contribution
- `ai-assisted` - Great opportunities to practice with AI tools

## 📚 Learning Resources

### Factory Pattern
- [Refactoring Guru - Factory Pattern](https://refactoring.guru/design-patterns/factory-method)
- [Microsoft Docs - Factory Pattern](https://docs.microsoft.com/en-us/azure/architecture/patterns/)
- [Design Patterns: Elements of Reusable Object-Oriented Software (GoF Book)](https://en.wikipedia.org/wiki/Design_Patterns)

### Clean Architecture
- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [SOLID Principles](https://www.digitalocean.com/community/conceptual-articles/s-o-l-i-d-the-first-five-principles-of-object-oriented-design)

### C# Best Practices
- [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [C# Design Patterns](https://www.dofactory.com/net/design-patterns)

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

---

## 🎯 Next Steps in Your Learning Journey

After mastering the Factory Pattern, consider exploring:

1. **Abstract Factory Pattern** - Create families of related objects
2. **Builder Pattern** - Construct complex objects step by step
3. **Prototype Pattern** - Clone existing objects
4. **Singleton Pattern** - Ensure single instance creation
5. **Dependency Injection** - Advanced IoC patterns

---

**Happy Coding! 🚀**

*Feel free to open issues for questions, suggestions, or just to say hi!*
