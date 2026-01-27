using CommunityToolkit.Mvvm.Messaging;
using Zeng.CoreLibrary.Toolkit.Contacts;

namespace Zeng.CoreLibrary.Toolkit.Services.Message;

public sealed class MulitMessageController<TToken, TMessage> : IMessageController<TMessage>
    where TMessage : class where TToken : IEquatable<TToken>
{
    private List<IMessageController<TMessage>> Controllers { get; }

    public MulitMessageController(IEnumerable<IMessageController<TMessage>> controllers)
    {
        Controllers = [..controllers];
    }

    public void Register<TR>(TR recipient, MessageHandler<TR, TMessage> handler) where TR : class
    {
        Controllers.ForEach(c => c.Register(recipient, handler));
    }

    public void Unregister<TR>(TR recipient) where TR : class
    {
        Controllers.ForEach(c => c.Unregister(recipient));
    }

    public void Send(TMessage message)
    {
        Controllers.ForEach(c => c.Send(message));
    }
}