using SignalR.BusinessLayer.Abstract;
using SignalR.DataAccessLayer.Abstract;
using SignalR.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalR.BusinessLayer.Concrete
{
    public class ContactManager : IContactService
    {
        private readonly IContactDal _contactDal;

        public ContactManager(IContactDal contactDal)
        {
            _contactDal = contactDal;
        }

        public void TAdd(ContactUs entity)
        {
            _contactDal.Add(entity);

        }

        public void TDelete(ContactUs entity)
        {
            _contactDal.Delete(entity);

        }

        public ContactUs TGetByID(int id)
        {
            return _contactDal.GetByID(id);

        }

        public List<ContactUs> TGetListAll()
        {
            return _contactDal.GetListAll();
        }

        public void TUpdate(ContactUs entity)
        {
            _contactDal.Update(entity);
        }
    }
}
