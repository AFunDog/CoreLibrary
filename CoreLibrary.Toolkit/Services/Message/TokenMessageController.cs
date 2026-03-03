using CommunityToolkit.Mvvm.Messaging;
using Zeng.CoreLibrary.Toolkit.Contacts;

namespace Zeng.CoreLibrary.Toolkit.Services.Message;

/// <summary>
/// 通过Token进行消息传输的消息控制器
/// 基于<see cref="WeakReferenceMessenger"/>
/// </summary>
/// <typeparam name="TToken"></typeparam>
/// <typeparam name="TMessage"></typeparam>
public sealed class TokenMessageController<TToken, TMessage> : IMessageController<TMessage>
    where TMessage : class where TToken : IEquatable<TToken>
{
    private TToken Token { get; }

    public TokenMessageController(TToken token)
    {
        Token = token;
    }

    public void Register<TR>(TR recipient, MessageHandler<TR, TMessage> handler) where TR : class
    {
        WeakReferenceMessenger.Default.Register(recipient, Token, handler);
    }

    public void Unregister<TR>(TR recipient) where TR : class
    {
        WeakReferenceMessenger.Default.Unregister<TMessage,TToken>(recipient, Token);
    }

    public TMessage Send(TMessage message)
    {
        return WeakReferenceMessenger.Default.Send(message, Token);
    }
}