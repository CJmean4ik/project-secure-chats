using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Chat.Domain.Entities;
using Chat.Domain.Specifications;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.Aggregates;

public class Chat : AggregateRoot
{
    private readonly List<PersonalChatSetting> _settings = new List<PersonalChatSetting>();
    
    private readonly List<Message> _messages = new List<Message>();
    
    [Required] public Guid CreatorId { get; private set; }
    [Required] public Guid RecipientId { get; private set; }
    
    
    [NotMapped] public string? Title { get; private set; }
    
    [NotMapped] public bool IsMuted { get; private set; }
    
    [NotMapped] public bool IsPinned { get; private set; }
    
    [NotMapped] public int UnreadCount { get; private set; }

    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    
    public static class Specs
    {
        private static Specification<Chat> GetChatByIdSpecification(Guid chatId) => new ChatByIdSpecification(chatId);
        
        private static Specification<Chat> GetChatByUserIdSpecification(Guid userId) => new ChatByUserIdSpecification(userId);
    }

    //For EF
    private Chat() { }
    private Chat(Guid creatorId, Guid recipientId)
    {
        CreatorId = creatorId;
        RecipientId = recipientId;
    }

    public static Result<Chat> Create(Guid creatorId, Guid recipientId)
    {
        var chat = new Chat(creatorId, recipientId);
        var result = chat.ValidateProperties();

        if (result.IsFailure)
        {
            return result.MapTo<Chat>();
        }
        
        return Result<Chat>.Success(chat);
    }

    public Result ApplySettings(Guid currentUserId)
    {
        var spec = PersonalChatSetting.Specs.GetByUserIdSpecification(currentUserId);
        var settings = _settings.Where(spec.IsSatisfiedBy).FirstOrDefault();

        if (settings == null)
        {
            return Result<Chat>.Failure(ErrorBuilder.CreateDomain("Не вдалося застосувати персональне налаштування для чату", $"Для поточно користувача не було знайдено налаштування під чат: {Id}"));
        }
        
        Title = settings.Title;
        IsMuted = settings.IsMuted;
        IsPinned = settings.IsPinned;
        UnreadCount = settings.UnreadCount;
        
        return Result.Success();
    }

    public Result AddPersonalSettings(string creatorName, string recipientName)
    {
        var creatorSettingsResult = PersonalChatSetting.Create(recipientName, CreatorId, RecipientId);
        if(creatorSettingsResult.IsFailure)
        {
            return creatorSettingsResult;
        }
        
        var recipientSettingsResult = PersonalChatSetting.Create(creatorName, CreatorId, RecipientId);
        if(recipientSettingsResult.IsFailure)
        {
            return recipientSettingsResult;
        }

        var creatorSettings = creatorSettingsResult.Value!;
        var recipientSettings = recipientSettingsResult.Value!;
        
        _settings.Add(recipientSettings);
        _settings.Add(creatorSettings);
        
        Title = creatorSettings.Title;
        IsMuted = creatorSettings.IsMuted;
        IsPinned = creatorSettings.IsPinned;
        UnreadCount = creatorSettings.UnreadCount;
        
        return Result.Success();
    }

}