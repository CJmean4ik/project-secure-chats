# CQRS Pattern with MediatR - Complete Guide

This guide explains how to implement the CQRS (Command Query Responsibility Segregation) pattern using MediatR in this project.

## Table of Contents
1. [What is CQRS?](#what-is-cqrs)
2. [Commands (Write Operations)](#commands-write-operations)
3. [Queries (Read Operations)](#queries-read-operations)
4. [Validators (Optional)](#validators-optional)
5. [Using MediatR](#using-mediatr)
6. [Registration](#registration)
7. [Complete Examples](#complete-examples)

---

## What is CQRS?

**CQRS** separates read operations (Queries) from write operations (Commands):
- **Commands**: Change state, return a result (e.g., `LoginCommand`, `RegisterUserCommand`)
- **Queries**: Read data, don't change state (e.g., `GetUserQuery`, `LogoutQuery`)

**MediatR** is the mediator that routes commands/queries to their handlers automatically.

---

## Commands (Write Operations)

Commands represent operations that **modify state** in your application.

### Step 1: Define the Command Contract

Create a class that implements `ICommand<TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Login;

public class LoginCommand : ICommand<Result>
{
    public string? Username { get; set; }
    public string? Email    { get; set; }
    public string Password  { get; set; }
}
```

**Key Points:**
- `ICommand<Result>` - Command that returns a `Result` type
- `ICommand` (no generic) - Command that returns nothing (void)
- Contains properties needed for the operation

### Step 2: Create the Command Handler

Create a handler that implements `ICommandHandler<TCommand, TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Login;

public class LoginHandler : ICommandHandler<LoginCommand, Result>
{
    private readonly IUserRepository _userRepository;
    // ... other dependencies

    public LoginHandler(IUserRepository userRepository /* ... */)
    {
        _userRepository = userRepository;
        // ... initialize dependencies
    }

    // Required by MediatR
    public async Task<Result> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Your business logic here
        var user = await _userRepository.GetUserAsync(request.Username);
        
        if (user == null)
            return Result.Failure(/* error */);
        
        // Process login...
        return Result.Success();
    }
}
```

**Key Points:**
- Implements `ICommandHandler<LoginCommand, Result>`
- Has a `Handle` method (required by MediatR)
- Constructor receives dependencies via DI
- Returns `Result` (or your response type)

### Step 3: (Optional) Create a Validator

Create a FluentValidation validator for the command:

```csharp
using FluentValidation;

namespace Identity.Application.Auth.Login;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обов'язковий");
        
        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Username) || !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Необхідно вказати Username або Email");
    }
}
```

**Key Points:**
- Extends `AbstractValidator<TCommand>`
- Automatically registered and executed before the handler
- Validation errors are returned as `Result.Failure`

---

## Queries (Read Operations)

Queries represent operations that **read data** without modifying state.

### Step 1: Define the Query Contract

Create a class that implements `IQuery<TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutQuery : IQuery<Result>
{
    // Add properties if needed
    // public Guid UserId { get; set; }
}
```

**Key Points:**
- `IQuery<TResponse>` - Query that returns a response type
- Contains properties needed to fetch data

### Step 2: Create the Query Handler

Create a handler that implements `IQueryHandler<TQuery, TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutHandler : IQueryHandler<LogoutQuery, Result>
{
    private readonly IUserRepository _userRepository;
    // ... other dependencies

    public LogoutHandler(IUserRepository userRepository /* ... */)
    {
        _userRepository = userRepository;
        // ... initialize dependencies
    }

    // Required by MediatR
    public async Task<Result> Handle(LogoutQuery request, CancellationToken cancellationToken)
    {
        // Your read logic here
        var user = await _userRepository.GetUserAsync(/* ... */);
        
        // Process logout...
        return Result.Success();
    }
}
```

**Key Points:**
- Implements `IQueryHandler<LogoutQuery, Result>`
- Has a `Handle` method (required by MediatR)
- Should not modify state (read-only operation)

---

## Validators (Optional)

Validators are automatically executed **before** handlers run, thanks to the `ValidationBehavior` pipeline.

### Creating a Validator

```csharp
using FluentValidation;

namespace Identity.Application.YourFeature;

public class YourCommandValidator : AbstractValidator<YourCommand>
{
    public YourCommandValidator()
    {
        RuleFor(x => x.Property1)
            .NotEmpty().WithMessage("Property1 is required");
        
        RuleFor(x => x.Property2)
            .EmailAddress().WithMessage("Invalid email format");
    }
}
```

**How it works:**
1. MediatR receives a command/query
2. `ValidationBehavior` runs first
3. Finds all validators for the request
4. Executes validation
5. If validation fails → returns `Result.Failure` with errors
6. If validation passes → continues to handler

---

## Using MediatR

### In API Controllers/Endpoints

Inject `IMediator` and use it to send commands/queries:

```csharp
using MediatR;
using Identity.Application.Auth.Login;

public class LoginEndpoint
{
    private readonly IMediator _mediator;

    public LoginEndpoint(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IResult> Login(LoginRequest request)
    {
        var command = new LoginCommand
        {
            Username = request.Username,
            Password = request.Password
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return Results.BadRequest(result.Error);

        return Results.Ok();
    }
}
```

### Key Methods

- `await _mediator.Send(command)` - Send a command/query
- `await _mediator.Publish(notification)` - Publish an event (if using events)

---

## Registration

All handlers and validators are **automatically registered** in `IdentityApplicationRegister.cs`:

```csharp
public static void AddIdentityApplicationDependencies(this IHostApplicationBuilder builder)
{
    var assembly = Assembly.GetExecutingAssembly();
    
    // Register MediatR - finds all IRequestHandler implementations
    services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(assembly);
    });
    
    // Register FluentValidation validators
    services.AddValidatorsFromAssembly(assembly);
    
    // Register ValidationBehavior pipeline
    services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
}
```

**What gets registered automatically:**
- ✅ All `ICommandHandler` implementations
- ✅ All `IQueryHandler` implementations
- ✅ All `AbstractValidator` implementations
- ✅ `ValidationBehavior` pipeline

**You don't need to manually register handlers!** Just create them and they'll be discovered.

---

## Complete Examples

### Example 1: Command with Validator

**Command:**
```csharp
public class CreateUserCommand : ICommand<Result<UserDto>>
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
}
```

**Validator:**
```csharp
public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters");
    }
}
```

**Handler:**
```csharp
public class CreateUserHandler : ICommandHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Validation already passed at this point
        
        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Email, passwordHash, request.FullName);
        
        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);
        
        return Result<UserDto>.Success(new UserDto { /* ... */ });
    }
}
```

**Usage:**
```csharp
var command = new CreateUserCommand
{
    Email = "user@example.com",
    Password = "secure123",
    FullName = "John Doe"
};

var result = await _mediator.Send(command);
```

### Example 2: Query (Read Operation)

**Query:**
```csharp
public class GetUserByIdQuery : IQuery<Result<UserDto>>
{
    public Guid UserId { get; set; }
}
```

**Handler:**
```csharp
public class GetUserByIdHandler : IQueryHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        
        if (user == null)
            return Result<UserDto>.Failure(ErrorBuilder.CreateNotFound("User not found"));
        
        return Result<UserDto>.Success(new UserDto { /* map from user */ });
    }
}
```

**Usage:**
```csharp
var query = new GetUserByIdQuery { UserId = userId };
var result = await _mediator.Send(query);
```

---

## Quick Reference

### Command Pattern
```
1. Create Command class → implements ICommand<TResponse>
2. Create Handler class → implements ICommandHandler<TCommand, TResponse>
3. (Optional) Create Validator → extends AbstractValidator<TCommand>
4. Use: await _mediator.Send(command)
```

### Query Pattern
```
1. Create Query class → implements IQuery<TResponse>
2. Create Handler class → implements IQueryHandler<TQuery, TResponse>
3. Use: await _mediator.Send(query)
```

### Key Interfaces
- `ICommand<TResponse>` - Command contract
- `ICommandHandler<TCommand, TResponse>` - Command handler contract
- `IQuery<TResponse>` - Query contract
- `IQueryHandler<TQuery, TResponse>` - Query handler contract
- `AbstractValidator<T>` - FluentValidation validator base

### Execution Flow
```
1. API receives request
2. Creates Command/Query
3. Calls _mediator.Send(command)
4. ValidationBehavior runs (if validator exists)
5. Handler.Handle() executes
6. Result returned to API
```

---

## Best Practices

1. **Commands** should be named with verbs: `CreateUser`, `UpdateUser`, `DeleteUser`
2. **Queries** should be named with "Get": `GetUserById`, `GetAllUsers`
3. **One handler per command/query** - keep handlers focused
4. **Use Result pattern** for error handling
5. **Validators are optional** but recommended for commands
6. **Queries typically don't need validators** (unless complex filtering)
7. **Keep handlers thin** - delegate to domain services when needed

---

## Troubleshooting

**Handler not found?**
- Ensure handler implements `ICommandHandler` or `IQueryHandler`
- Check that handler is in the same assembly as registration
- Verify MediatR is registered in `IdentityApplicationRegister`

**Validation not running?**
- Ensure validator extends `AbstractValidator<T>`
- Check that `ValidationBehavior` is registered
- Verify validator is in the same assembly

**Dependency injection not working?**
- Ensure dependencies are registered in Infrastructure layer
- Check constructor parameters match registered services

---

## Summary

1. **Commands** = Write operations → `ICommand<TResponse>` + `ICommandHandler`
2. **Queries** = Read operations → `IQuery<TResponse>` + `IQueryHandler`
3. **Validators** = Optional validation → `AbstractValidator<T>`
4. **MediatR** = Routes requests to handlers automatically
5. **Registration** = Automatic via `IdentityApplicationRegister`

Just create your command/query, handler, and optionally a validator - everything else is handled automatically! 🚀


