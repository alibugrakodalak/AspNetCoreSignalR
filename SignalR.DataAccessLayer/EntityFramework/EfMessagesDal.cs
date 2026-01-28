using SignalR.DataAccessLayer.Abstract;
using SignalR.DataAccessLayer.Concrete;
using SignalR.DataAccessLayer.Repositories;
using SignalR.EntityLayer.Entities;

namespace SignalR.DataAccessLayer.EntityFramework
{
	public class EfMessagesDal : GenericRepository<Message>, IMessagesDal
	{
		public EfMessagesDal(SignalRContext context) : base(context)
		{
		}
	}
}
