using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Chat.Domain.Entities;
using Chat.Domain.Events;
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
        
        var recipientSettingsResult = PersonalChatSetting.CreateForUser(creatorName, creatorId, recipientId);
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
    
    private void AddSetting(PersonalChatSetting setting) =>  _settings.Add(setting);

    public Result CreateMessage(Guid senderId, string ciperText, string nonce, string signature)
    {
        var receiverId = senderId == RecipientId ? CreatorId : RecipientId;
        var messageResult = Message.Create(senderId, receiverId, ciperText, nonce, signature);
        if (messageResult.IsFailure)
        {
            return messageResult;
        }

        var message = messageResult.Value!;
        _messages.Add(message);
        
        var messageCreatedEvent = new MessageCreatedDomainEvent(Id, message.Id, message.SenderId, message.ReceiverId, message.CiperText, message.Nonce, message.Signature, message.CreatedOn);
        RaiseDomainEvent(messageCreatedEvent);

        var receiverChatSettings = GetPersonalChatSetting(message.ReceiverId).Value!;
        receiverChatSettings.IncreaseUnreadCount(1);
        var messageReceiverEvent = new MessageReceiverDomainEvent(Id, message.ReceiverId, receiverChatSettings.Title, receiverChatSettings.IsMuted, receiverChatSettings.UnreadCount);
        RaiseDomainEvent(messageReceiverEvent);
        
        return Result.Success();
    }
    
    public Result ReadAllMessage(Guid whoRead)
    {
        var personalSettingsResult  = GetPersonalChatSetting(whoRead);
        if (personalSettingsResult.IsFailure)
        {
            return personalSettingsResult;
        }

        var personalSettings = personalSettingsResult.Value!;
        personalSettings.ReadAll();
        return Result.Success();
    }
    
    
}