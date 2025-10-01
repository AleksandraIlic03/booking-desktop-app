using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.GuestService
{
    class ForumService
    {
        private readonly ForumRepository _forumRepository = new ForumRepository();
        public List<Forum> GetAll()
        {
            return _forumRepository.GetAll();
        }
    }
}
