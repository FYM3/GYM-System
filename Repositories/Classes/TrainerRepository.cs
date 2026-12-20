using GYMSystem.Context;
using GYMSystem.Entites;
using GYMSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDBContext gymDBContext;

        public TrainerRepository(GymDBContext gymDBContext) :base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

    }
}
