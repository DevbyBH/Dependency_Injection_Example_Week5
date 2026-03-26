using System.Security.Cryptography.X509Certificates;

namespace DiApp
{
    public interface IToolUser
    {
        void SetHammer(Hammer hammer);
        void SetSaw(Saw saw);
    }
    public class Hammer
    {
        public void Use()
        {
            Console.WriteLine("Hammering the Nails");
        }
    }

    public class Saw
    {
        public void Use()
        {
            Console.WriteLine("Sawing the wood");
        }
    }

    public class Builder:IToolUser
    {
        private Hammer _hammer;
        private Saw _saw;
        public void BuildHouse ()
        {
            _hammer.Use();
            _saw.Use();
            Console.WriteLine("House is Built!");
        }

        public void SetHammer(Hammer hammer)
        {
            _hammer = hammer;
        }

        public void SetSaw(Saw saw)
        {
            _saw = saw;
        }
    }

    //   public class Builder
    //   {
    //    private Hammer _hammer;
    // private Saw _saw;
    //public Saw Saw { get; set; }

    // Constructor Injection (Can be injected when a class needs)
    //    public Builder( Hammer hammer, Saw saw)
    //    {
    // _hammer = hammer;
    // _saw = saw;
    //}
    //public void BuildHouse()
    //        {
    // _hammer.Use();
    // _saw.Use();
    //Console.WriteLine("House is built");
    //}
    //}

    internal class Program
    {
        static void Main(string[] args)
        {
            Hammer hammer = new Hammer();
            Saw saw = new Saw();
            //Builder builder = new Builder(hammer, saw);
            Builder builder = new Builder();
            builder.SetHammer(hammer);
            builder.SetSaw(saw);
            builder.BuildHouse();
        }
    }
}