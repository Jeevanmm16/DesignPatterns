using System;
using System.Collections.Generic;
using System.Linq;

namespace ObserverGroupChatDemo
{
    // --- Observer contract ---
    public interface IObserver
    {
        string Name { get; }
        void Update(string from, string text);
    }

    // --- Concrete Subject (Publisher) ---
    public class GroupChat : IGroupPublisher
    {
        private readonly HashSet<IObserver> _members = new();
        private readonly HashSet<IObserver> _admins = new();
        private readonly HashSet<IObserver> _muted = new();

        public string GroupName { get; }

        public GroupChat(string groupName) => GroupName = groupName;

        public IReadOnlyCollection<IObserver> Members => _members;
        public IReadOnlyCollection<IObserver> Admins => _admins;
        public IReadOnlyCollection<IObserver> Muted => _muted;

        public void Join(IObserver user, bool isAdmin = false)
        {
            if (_members.Add(user) && isAdmin) _admins.Add(user);
        }

        public void Leave(IObserver user)
        {
            _members.Remove(user);
            _admins.Remove(user);
            _muted.Remove(user);
        }

        public void MakeAdmin(IObserver user)
        {
            if (_members.Contains(user)) _admins.Add(user);
        }

        public void RevokeAdmin(IObserver user)
        {
            _admins.Remove(user);
        }

        public void Mute(IObserver user, bool on = true)
        {
            if (!_members.Contains(user)) return;
            if (on) _muted.Add(user);
            else _muted.Remove(user);
        }

        public void SendMessage(IObserver sender, string text)
        {
            if (!_members.Contains(sender))
                throw new InvalidOperationException($"{sender.Name} is not a member of {GroupName}.");

            // Admin-only sending rule (like "only admins can send" groups)
            if (!_admins.Contains(sender))
                throw new InvalidOperationException("Only admins can send messages in this group.");

            foreach (var m in _members)
            {
                if (_muted.Contains(m)) continue;     // muted: no notification
                m.Update(sender.Name, text);
            }
        }
    }

    // --- Concrete Observer ---
    public class Phone : IObserver
    {
        public string Name { get; }

        public Phone(string name) => Name = name;

        public void Update(string from, string text)
            => Console.WriteLine($"📲 {Name} received from {from}: {text}");
    }

    // --- Program / Demo ---
    internal class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var group = new GroupChat("Family");

            // Seed a few users
            var alice = new Phone("Alice");   // Admin
            var bob = new Phone("Bob");       // Member
            var charlie = new Phone("Charlie");// Member

            group.Join(alice, isAdmin: true);
            group.Join(bob);
            group.Join(charlie);

            Console.WriteLine($"Group '{group.GroupName}' created.");
            PrintState(group);

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========= MENU =========");
                Console.WriteLine("1) Send message (ADMIN only)");
                Console.WriteLine("2) Mute member");
                Console.WriteLine("3) Unmute member");
                Console.WriteLine("4) Add member");
                Console.WriteLine("5) Remove member");
                Console.WriteLine("6) Make admin");
                Console.WriteLine("7) Revoke admin");
                Console.WriteLine("8) List state");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            {
                                var sender = PromptUser(group, "Sender (must be admin)");
                                if (sender is null) break;
                                Console.Write("Message: ");
                                var text = Console.ReadLine() ?? "";
                                group.SendMessage(sender, text);
                                break;
                            }
                        case "2":
                            {
                                var user = PromptUser(group, "Who to mute");
                                if (user is null) break;
                                group.Mute(user, on: true);
                                Console.WriteLine($"Muted: {user.Name}");
                                break;
                            }
                        case "3":
                            {
                                var user = PromptUser(group, "Who to unmute");
                                if (user is null) break;
                                group.Mute(user, on: false);
                                Console.WriteLine($"Unmuted: {user.Name}");
                                break;
                            }
                        case "4":
                            {
                                Console.Write("New member name: ");
                                var name = (Console.ReadLine() ?? "").Trim();
                                if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Invalid name."); break; }
                                if (FindByName(group, name) != null) { Console.WriteLine("Name already exists."); break; }
                                var p = new Phone(name);
                                Console.Write("Make admin? (y/N): ");
                                var admin = (Console.ReadLine() ?? "").Trim().Equals("y", StringComparison.OrdinalIgnoreCase);
                                group.Join(p, admin);
                                Console.WriteLine($"Joined: {p.Name} (admin={admin})");
                                break;
                            }
                        case "5":
                            {
                                var user = PromptUser(group, "Who to remove");
                                if (user is null) break;
                                group.Leave(user);
                                Console.WriteLine($"Removed: {user.Name}");
                                break;
                            }
                        case "6":
                            {
                                var user = PromptUser(group, "Make admin (pick member)");
                                if (user is null) break;
                                group.MakeAdmin(user);
                                Console.WriteLine($"Now admin: {user.Name}");
                                break;
                            }
                        case "7":
                            {
                                var user = PromptUser(group, "Revoke admin (pick admin)");
                                if (user is null) break;
                                group.RevokeAdmin(user);
                                Console.WriteLine($"Admin revoked: {user.Name}");
                                break;
                            }
                        case "8":
                            PrintState(group);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️  {ex.Message}");
                }
            }
        }

        // --- Helpers ---
        private static IObserver? PromptUser(GroupChat group, string prompt)
        {
            if (group.Members.Count == 0) { Console.WriteLine("No members."); return null; }

            Console.WriteLine($"{prompt}. Available members:");
            Console.WriteLine(string.Join(", ", group.Members.Select(m => m.Name)));
            Console.Write("Enter name: ");
            var name = (Console.ReadLine() ?? "").Trim();
            var user = FindByName(group, name);
            if (user == null) Console.WriteLine("No such member.");
            return user;
        }

        private static IObserver? FindByName(GroupChat group, string name)
            => group.Members.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        private static void PrintState(GroupChat group)
        {
            Console.WriteLine("----- GROUP STATE -----");
            Console.WriteLine($"Members: {FormatList(group.Members)}");
            Console.WriteLine($"Admins : {FormatList(group.Admins)}");
            Console.WriteLine($"Muted  : {FormatList(group.Muted)}");
            Console.WriteLine("-----------------------");
        }

        private static string FormatList(IEnumerable<IObserver> people)
            => people.Any() ? string.Join(", ", people.Select(p => p.Name)) : "(none)";
    }
}
