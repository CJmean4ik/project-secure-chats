using System.ComponentModel.DataAnnotations;
using Chat.Domain.Specifications;
using Chat.Domain.Entities;
using Shared.Abstractions;
using Chat.Domain.Events;
using Shared.Extensions;
using Shared.Errors;
using Shared.Result;

namespace Chat.Domain.Aggregates;

public class Chat : AggregateRoot
{
    private readonly List<PersonalChatSetting> _settings = new List<PersonalChatSetting>();
    
    private readonly List<Message> _messages = new List<Message>();
    
    [Required] public Guid CreatorId { get; private set; }
    [Required] public Guid RecipientId { get; private set; }

    public DateTime? LastMessageAt { get; set; }
    public Guid? LastMessageBy { get; set; }

    public IReadOnlyCollection<Message> Messages => _messages;
    public IReadOnlyCollection<PersonalChatSetting> PersonalChatSettings => _settings;

    public static class Specs
    {
        public static Specification<Chat> GetChatByIdSpecification(Guid chatId) => new ChatByIdSpecification(chatId);
        public static Specification<Chat> GetChatByUserIdSpecification(Guid userId) => new ChatByUserIdSpecification(userId);
    }
    
    //For EF
    public Chat() { }
    
    private Chat(Guid creatorId, Guid recipientId)
    {
        CreatorId = creatorId;
        RecipientId = recipientId;
    }
    
    public static Result<Chat> Create(Guid creatorId, Guid recipientId, string creatorName, string recipientName)
    {
        var chat = new Chat(creatorId, recipientId);
        var result = chat.ValidateProperties();

        if (result.IsFailure)
        {
            return result.MapTo<Chat>();
        }
        
        var creatorSettingsResult = PersonalChatSetting.CreateForUser(recipientName, creatorId, recipientId);
        if(creatorSettingsResult.IsFailure)
        {
            return creatorSettingsResult.MapTo<Chat>();
        }
        
        var recipientSettingsResult = PersonalChatSetting.CreateForUser(creatorName, recipientId, creatorId);
        if(recipientSettingsResult.IsFailure)
        {
            return recipientSettingsResult.MapTo<Chat>();
        }
        
        var creatorSettings = creatorSettingsResult.Value!;
        var recipientSettings = recipientSettingsResult.Value!;
        
        chat.AddSetting(creatorSettings);
        chat.AddSetting(recipientSettings);
        chat.RaiseDomainEvent(new ChatCreatedDomainEvent(chat, creatorName));
        
        return Result<Chat>.Success(chat);
    }
    public Result<PersonalChatSetting> GetPersonalChatSetting(Guid currentUserId)
    {
        var settings= _settings.FirstOrDefault(PersonalChatSetting.Specs.GetByUserIdSpecification(currentUserId).IsSatisfiedBy);
        if (settings == null)
        {
            return Result<PersonalChatSetting>.Failure(ErrorBuilder.CreateDomain("Не вдалося отримати персональне налаштування для чату", $"Для поточного користувача не було знайдено налаштування під чат: {Id}"));
        }
        return Result<PersonalChatSetting>.Success(settings);
    }
    public Result<Message> CreateMessage(Guid senderId, string cipherText, string nonce, string signature)
    {
        var receiverId = senderId == RecipientId ? CreatorId : RecipientId;
        var messageResult = Message.Create(Id, senderId, receiverId, cipherText, nonce, signature);
        if (messageResult.IsFailure)
        {
            return messageResult;
        }

        var message = messageResult.Value!;
        _messages.Add(message);
        
        var messageCreatedEvent = new MessageCreatedDomainEvent(Id, message.Id, message.SenderId, message.ReceiverId, message.CipherText, message.Nonce, message.Signature, message.CreatedOn);
        RaiseDomainEvent(messageCreatedEvent);

        var receiverChatSettings = GetPersonalChatSetting(message.ReceiverId).Value!;
        receiverChatSettings.IncreaseUnreadCount(1);
        var messageReceiverEvent = new MessageReceiverDomainEvent(Id, message.ReceiverId, receiverChatSettings.Title, receiverChatSettings.IsMuted, receiverChatSettings.UnreadCount);
        RaiseDomainEvent(messageReceiverEvent);
        
        LastMessageAt = DateTime.UtcNow;
        LastMessageBy = senderId;
        
        return Result<Message>.Success(message);
    }
    public Result ReadAllMessage(Guid whoRead)
    {
       return ModifyPersonalSettings(whoRead, settings => settings.ReadAll());
    }
    public Result ToggleMuteForMe(Guid currentUserId)
    {
        return ModifyPersonalSettings(currentUserId, settings =>
        {
            if (settings.IsMuted)
            {
                settings.Unmute();
            }
            else
            {
                settings.Mute();
            }
        });
    }
    public Result TogglePinForMe(Guid currentUserId)
    {
        return ModifyPersonalSettings(currentUserId, settings =>
        {
            if (settings.IsMuted)
            {
                settings.Unpin();
            }
            else
            {
                settings.Pin();
            }
        });
    }
    private void AddSetting(PersonalChatSetting setting) =>  _settings.Add(setting);
    private Result ModifyPersonalSettings(Guid currentUserId, Action<PersonalChatSetting> action)
    {
        var personalSettingsResult  = GetPersonalChatSetting(currentUserId);
        if (personalSettingsResult.IsFailure)
        {
            return personalSettingsResult;
        }
        var personalSettings = personalSettingsResult.Value!;
        action.Invoke(personalSettings);
        return Result.Success();
    }
}