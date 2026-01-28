using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
    public class EfSocailMediaDal : GenericRepository<SocialMedia>, ISocialMediaDal
    {
        public EfSocailMediaDal(SignalRContext context) : base(context)
        {
        }
    }
}
