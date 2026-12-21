using AracKiralamaAPI.Models;

namespace AracKiralamaAPI.Repositories
{
    public class MessageRepository : GenericRepository<ContactMessage>
    {
        public MessageRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
