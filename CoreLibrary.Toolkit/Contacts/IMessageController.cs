using CommunityToolkit.Mvvm.Messaging;

namespace Zeng.CoreLibrary.Toolkit.Contacts;

public interface IMessageController<T> where T : class
{
    void Register<TR>(TR recipient, MessageHandler<TR,T> handler) where TR : class;
    void Unregister<TR>(TR recipient) where TR : class;
    void Send(T message);
}