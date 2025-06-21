namespace Features.DeathRecap.Scripts.Data.Raw
{
    public enum DamageType
    {
        Physical,
        Magical,
        //This is admittedly cheating a little; it's easier to process this way for me but realistically this isn't how data about healing would be stored
        Healing
    }
}
