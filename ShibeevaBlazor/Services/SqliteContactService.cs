using Microsoft.EntityFrameworkCore;
using ShibeevaBlazor.Data;
using ShibeevaBlazor.Models;
using System.Collections.ObjectModel;

namespace ShibeevaBlazor.Services
{
    public class SqliteContactService : IContactService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly object _lock = new();

        public ObservableCollection<Contact> Contacts { get; } = new();

        public SqliteContactService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
            LoadContacts();
        }

        private void LoadContacts()
        {
            using var context = _contextFactory.CreateDbContext();
            var list = context.Contacts.ToList();
            lock (_lock)
            {
                Contacts.Clear();
                foreach (var item in list) Contacts.Add(item);
            }
        }

        public Contact? GetById(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Contacts.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Contact contact)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Contacts.Add(contact);
            context.SaveChanges();

            lock (_lock)
            {
                Contacts.Add(contact);
            }
        }

        public void Update(Contact contact)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Contacts.Update(contact);
            context.SaveChanges();

            lock (_lock)
            {
                var existing = Contacts.FirstOrDefault(c => c.Id == contact.Id);
                if (existing != null)
                {
                    existing.FullName = contact.FullName;
                    existing.PhoneNumber = contact.PhoneNumber;
                    existing.Email = contact.Email;
                    existing.Organization = contact.Organization;
                }
            }
        }

        public void Delete(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var contact = context.Contacts.FirstOrDefault(c => c.Id == id);
            if (contact != null)
            {
                context.Contacts.Remove(contact);
                context.SaveChanges();

                lock (_lock)
                {
                    var existing = Contacts.FirstOrDefault(c => c.Id == id);
                    if (existing != null) Contacts.Remove(existing);
                }
            }
        }
    }
}
