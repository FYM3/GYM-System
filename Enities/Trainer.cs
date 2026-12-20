using GYMSystem.Entites.Enums;

namespace GYMSystem.Entites
{
    public class Trainer : GymUser
    {
        public Specialties Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
