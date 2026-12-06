namespace Classes.Scripts
{
    public interface IDamageble
    {
        public int Strength { get; set;}
        public void Damage(int damage);
        
    }
}