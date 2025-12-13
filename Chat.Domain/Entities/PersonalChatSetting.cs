using System.ComponentModel.DataAnnotations;
using Chat.Domain.Specifications;
using Shared.Abstractions;
using Shared.Errors;
using Shared.Extensions;
using Shared.Result;

namespace Chat.Domain.Entities;

public sealed class PersonalChatSetting : Entity
{
    [Required(ErrorMessage = "Title обов'язковий для чату")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Назва чату повинна містити від 3 до 100 символів")]
    public string Title { get; private set; }
    
    [Required(ErrorMessage = "Отримувач має бути вказаний")] public Guid RecipientId { get; set; }
    
    [Required(ErrorMessage = "Творець має бути вказаний")] public Guid CreatorId { get; set; }
    
    public bool IsMuted { get; private set; }
    public bool IsPinned { get; private set; }
    public int UnreadCount { get; private set; }

    //Navigation properties
    public Guid ChatId { get; private set; }
    
    public Aggregates.Chat? Chat { get; private set; }

    public static class Specs
    {
        public static Specification<PersonalChatSetting> GetByChatIdSpecification(Guid chatId) =>
            new PersonalChatSettingByChatIdSpecification(chatId);

        public static Specification<PersonalChatSetting> GetByUserIdSpecification(Guid userId) =>
            new PersonalChatSettingsByUserIdSpecification(userId);
    }
    
    //For EF
    private PersonalChatSetting() { }

    private PersonalChatSetting(string title, Guid creatorId, Guid recipientId)
    {
        Title = title;
        IsMuted = false;
        IsPinned = false;
        UnreadCount = 0;
        CreatorId = creatorId;
        RecipientId = recipientId;
    }

    public static Result<PersonalChatSetting> CreateForUser(string title, Guid creatorId, Guid recipientId)
    {
        if (creatorId == recipientId)
        {
            return Result<PersonalChatSetting>.Failure(ErrorBuilder.CreateDomain("Не можливо створити налаштування","Отримувач і відправник мають відрізнятися"));
        }
        
        var settings = new PersonalChatSetting(title, creatorId, recipientId);
        var result = settings.ValidateProperties();
        if (result.IsFailure)
        {
            return result.MapTo<PersonalChatSetting>();
        }
        
        return Result<PersonalChatSetting>.Success(settings);
    }
    
    public void Mute() => IsMuted = true;
    
    public void Unmute() => IsMuted = false;
    
    public void Pin() => IsPinned = true;
    
    public void Unpin() => IsPinned = false;
    
    public void IncreaseUnreadCount(int count) => UnreadCount += count;
    
    public void ReadAll() => UnreadCount = 0;
}