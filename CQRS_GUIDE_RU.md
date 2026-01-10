# Паттерн CQRS с MediatR - Полное руководство

Это руководство объясняет, как реализовать паттерн CQRS (Command Query Responsibility Segregation) с использованием MediatR в этом проекте.

## Содержание
1. [Что такое CQRS?](#что-такое-cqrs)
2. [Команды (Операции записи)](#команды-операции-записи)
3. [Запросы (Операции чтения)](#запросы-операции-чтения)
4. [Валидаторы (Опционально)](#валидаторы-опционально)
5. [Использование MediatR](#использование-mediatr)
6. [Регистрация](#регистрация)
7. [Полные примеры](#полные-примеры)

---

## Что такое CQRS?

**CQRS** разделяет операции чтения (Queries) и операции записи (Commands):
- **Commands**: Изменяют состояние, возвращают результат (например, `LoginCommand`, `RegisterUserCommand`)
- **Queries**: Читают данные, не изменяют состояние (например, `GetUserQuery`, `LogoutQuery`)

**MediatR** - это посредник, который автоматически направляет команды/запросы к их обработчикам.

---

## Команды (Операции записи)

Команды представляют операции, которые **изменяют состояние** в вашем приложении.

### Шаг 1: Определение контракта команды

Создайте класс, который реализует `ICommand<TResponse>`:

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

**Ключевые моменты:**
- `ICommand<Result>` - Команда, которая возвращает тип `Result`
- `ICommand` (без generic) - Команда, которая ничего не возвращает (void)
- Содержит свойства, необходимые для операции

### Шаг 2: Создание обработчика команды

Создайте обработчик, который реализует `ICommandHandler<TCommand, TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Login;

public class LoginHandler : ICommandHandler<LoginCommand, Result>
{
    private readonly IUserRepository _userRepository;
    // ... другие зависимости

    public LoginHandler(IUserRepository userRepository /* ... */)
    {
        _userRepository = userRepository;
        // ... инициализация зависимостей
    }

    // Требуется MediatR
    public async Task<Result> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Ваша бизнес-логика здесь
        var user = await _userRepository.GetUserAsync(request.Username);
        
        if (user == null)
            return Result.Failure(/* ошибка */);
        
        // Обработка входа...
        return Result.Success();
    }
}
```

**Ключевые моменты:**
- Реализует `ICommandHandler<LoginCommand, Result>`
- Имеет метод `Handle` (требуется MediatR)
- Конструктор получает зависимости через DI
- Возвращает `Result` (или ваш тип ответа)

### Шаг 3: (Опционально) Создание валидатора

Создайте валидатор FluentValidation для команды:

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

**Ключевые моменты:**
- Наследуется от `AbstractValidator<TCommand>`
- Автоматически регистрируется и выполняется перед обработчиком
- Ошибки валидации возвращаются как `Result.Failure`

---

## Запросы (Операции чтения)

Запросы представляют операции, которые **читают данные** без изменения состояния.

### Шаг 1: Определение контракта запроса

Создайте класс, который реализует `IQuery<TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutQuery : IQuery<Result>
{
    // Добавьте свойства при необходимости
    // public Guid UserId { get; set; }
}
```

**Ключевые моменты:**
- `IQuery<TResponse>` - Запрос, который возвращает тип ответа
- Содержит свойства, необходимые для получения данных

### Шаг 2: Создание обработчика запроса

Создайте обработчик, который реализует `IQueryHandler<TQuery, TResponse>`:

```csharp
using Identity.Application.Contracts;
using Shared.Result;

namespace Identity.Application.Auth.Logout;

public class LogoutHandler : IQueryHandler<LogoutQuery, Result>
{
    private readonly IUserRepository _userRepository;
    // ... другие зависимости

    public LogoutHandler(IUserRepository userRepository /* ... */)
    {
        _userRepository = userRepository;
        // ... инициализация зависимостей
    }

    // Требуется MediatR
    public async Task<Result> Handle(LogoutQuery request, CancellationToken cancellationToken)
    {
        // Ваша логика чтения здесь
        var user = await _userRepository.GetUserAsync(/* ... */);
        
        // Обработка выхода...
        return Result.Success();
    }
}
```

**Ключевые моменты:**
- Реализует `IQueryHandler<LogoutQuery, Result>`
- Имеет метод `Handle` (требуется MediatR)
- Не должен изменять состояние (операция только для чтения)

---

## Валидаторы (Опционально)

Валидаторы автоматически выполняются **перед** запуском обработчиков благодаря пайплайну `ValidationBehavior`.

### Создание валидатора

```csharp
using FluentValidation;

namespace Identity.Application.YourFeature;

public class YourCommandValidator : AbstractValidator<YourCommand>
{
    public YourCommandValidator()
    {
        RuleFor(x => x.Property1)
            .NotEmpty().WithMessage("Property1 обязателен");
        
        RuleFor(x => x.Property2)
            .EmailAddress().WithMessage("Неверный формат email");
    }
}
```

**Как это работает:**
1. MediatR получает команду/запрос
2. `ValidationBehavior` выполняется первым
3. Находит все валидаторы для запроса
4. Выполняет валидацию
5. Если валидация не прошла → возвращает `Result.Failure` с ошибками
6. Если валидация прошла → продолжает к обработчику

---

## Использование MediatR

### В API контроллерах/эндпоинтах

Внедрите `IMediator` и используйте его для отправки команд/запросов:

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

### Ключевые методы

- `await _mediator.Send(command)` - Отправить команду/запрос
- `await _mediator.Publish(notification)` - Опубликовать событие (если используете события)

---

## Регистрация

Все обработчики и валидаторы **автоматически регистрируются** в `IdentityApplicationRegister.cs`:

```csharp
public static void AddIdentityApplicationDependencies(this IHostApplicationBuilder builder)
{
    var assembly = Assembly.GetExecutingAssembly();
    
    // Регистрация MediatR - находит все реализации IRequestHandler
    services.AddMediatR(cfg =>
    {
        cfg.RegisterServicesFromAssembly(assembly);
    });
    
    // Регистрация валидаторов FluentValidation
    services.AddValidatorsFromAssembly(assembly);
    
    // Регистрация пайплайна ValidationBehavior
    services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
}
```

**Что регистрируется автоматически:**
- ✅ Все реализации `ICommandHandler`
- ✅ Все реализации `IQueryHandler`
- ✅ Все реализации `AbstractValidator`
- ✅ Пайплайн `ValidationBehavior`

**Вам не нужно вручную регистрировать обработчики!** Просто создайте их, и они будут обнаружены автоматически.

---

## Полные примеры

### Пример 1: Команда с валидатором

**Команда:**
```csharp
public class CreateUserCommand : ICommand<Result<UserDto>>
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string FullName { get; set; }
}
```

**Валидатор:**
```csharp
public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Неверный формат email");
        
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен")
            .MinimumLength(8).WithMessage("Пароль должен содержать минимум 8 символов");
    }
}
```

**Обработчик:**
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
        // Валидация уже прошла на этом этапе
        
        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Email, passwordHash, request.FullName);
        
        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);
        
        return Result<UserDto>.Success(new UserDto { /* ... */ });
    }
}
```

**Использование:**
```csharp
var command = new CreateUserCommand
{
    Email = "user@example.com",
    Password = "secure123",
    FullName = "John Doe"
};

var result = await _mediator.Send(command);
```

### Пример 2: Запрос (Операция чтения)

**Запрос:**
```csharp
public class GetUserByIdQuery : IQuery<Result<UserDto>>
{
    public Guid UserId { get; set; }
}
```

**Обработчик:**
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
            return Result<UserDto>.Failure(ErrorBuilder.CreateNotFound("Пользователь не найден"));
        
        return Result<UserDto>.Success(new UserDto { /* маппинг из user */ });
    }
}
```

**Использование:**
```csharp
var query = new GetUserByIdQuery { UserId = userId };
var result = await _mediator.Send(query);
```

---

## Краткая справка

### Паттерн команды
```
1. Создать класс Command → реализует ICommand<TResponse>
2. Создать класс Handler → реализует ICommandHandler<TCommand, TResponse>
3. (Опционально) Создать Validator → наследуется от AbstractValidator<TCommand>
4. Использовать: await _mediator.Send(command)
```

### Паттерн запроса
```
1. Создать класс Query → реализует IQuery<TResponse>
2. Создать класс Handler → реализует IQueryHandler<TQuery, TResponse>
3. Использовать: await _mediator.Send(query)
```

### Ключевые интерфейсы
- `ICommand<TResponse>` - Контракт команды
- `ICommandHandler<TCommand, TResponse>` - Контракт обработчика команды
- `IQuery<TResponse>` - Контракт запроса
- `IQueryHandler<TQuery, TResponse>` - Контракт обработчика запроса
- `AbstractValidator<T>` - Базовый класс валидатора FluentValidation

### Поток выполнения
```
1. API получает запрос
2. Создает Command/Query
3. Вызывает _mediator.Send(command)
4. Выполняется ValidationBehavior (если есть валидатор)
5. Выполняется Handler.Handle()
6. Результат возвращается в API
```

---

## Лучшие практики

1. **Команды** должны называться глаголами: `CreateUser`, `UpdateUser`, `DeleteUser`
2. **Запросы** должны называться с "Get": `GetUserById`, `GetAllUsers`
3. **Один обработчик на команду/запрос** - держите обработчики сфокусированными
4. **Используйте паттерн Result** для обработки ошибок
5. **Валидаторы опциональны**, но рекомендуются для команд
6. **Запросы обычно не нуждаются в валидаторах** (если нет сложной фильтрации)
7. **Держите обработчики тонкими** - делегируйте доменным сервисам при необходимости

---

## Решение проблем

**Обработчик не найден?**
- Убедитесь, что обработчик реализует `ICommandHandler` или `IQueryHandler`
- Проверьте, что обработчик находится в той же сборке, что и регистрация
- Убедитесь, что MediatR зарегистрирован в `IdentityApplicationRegister`

**Валидация не выполняется?**
- Убедитесь, что валидатор наследуется от `AbstractValidator<T>`
- Проверьте, что `ValidationBehavior` зарегистрирован
- Убедитесь, что валидатор находится в той же сборке

**Dependency injection не работает?**
- Убедитесь, что зависимости зарегистрированы в слое Infrastructure
- Проверьте, что параметры конструктора соответствуют зарегистрированным сервисам

---

## Резюме

1. **Commands** = Операции записи → `ICommand<TResponse>` + `ICommandHandler`
2. **Queries** = Операции чтения → `IQuery<TResponse>` + `IQueryHandler`
3. **Validators** = Опциональная валидация → `AbstractValidator<T>`
4. **MediatR** = Автоматически направляет запросы к обработчикам
5. **Регистрация** = Автоматически через `IdentityApplicationRegister`

Просто создайте свою команду/запрос, обработчик и опционально валидатор - всё остальное обрабатывается автоматически! 🚀


