using UnityEngine;

namespace Features.DeathRecap.Scripts.Data.Raw
{
    public class Actor
    {
        public ActorType Type;
        public string Name;
        public Color IconColor;
    }
    public enum ActorType
    {
        Mob,
        Player,
        Environmental,
    }
}
