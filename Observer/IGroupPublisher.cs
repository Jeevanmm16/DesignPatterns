namespace ObserverGroupChatDemo
{
    // --- Publisher (Subject) contract ---
    public interface IGroupPublisher
    {
        void Join(IObserver user, bool isAdmin = false);
        void Leave(IObserver user);
        void SendMessage(IObserver sender, string text);
        void Mute(IObserver user, bool on = true);
        void MakeAdmin(IObserver user);
        void RevokeAdmin(IObserver user);

        IReadOnlyCollection<IObserver> Members { get; }
        IReadOnlyCollection<IObserver> Admins { get; }
        IReadOnlyCollection<IObserver> Muted { get; }
    }
}
