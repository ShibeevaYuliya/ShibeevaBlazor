using ShibeevaBlazor.Models;
using System.Collections.ObjectModel;

namespace ShibeevaBlazor.Services
{
    public interface IContactService
    {
        ObservableCollection<Contact> Contacts { get; }
        Contact? GetById(int id);
        void Add(Contact contact);
        void Update(Contact contact);
        void Delete(int id);
    }
}
