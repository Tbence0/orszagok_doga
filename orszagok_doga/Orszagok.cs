public class Orszagok
{
    public string Nev { get; set; }
    public int Nepesseg { get; set; }
    public string Kontinens { get; set; }

    public Orszagok(string nev, int nepesseg, string kontinens)
    {
        Nev = nev;
        Nepesseg = nepesseg;
        Kontinens = kontinens;
    }
}
