namespace ConsoleApp1;

public class Profil
{
    private int id;
    private string nom;
    private string prenom;
    private string datenaissance;
    private Detail address;
    private int taille;
    private DateTime today = DateTime.Now;
    public string Nom
    {
        get { return nom; }
        set { nom = value; }
    }

    public int Id
    {
        get => id;
        set => id = value;
    }

    public int Taille
    {
        get => taille;
        set => taille = value;
    }

    public string Prenom
    {
        get { return prenom; }
        set { prenom = value; }
    }

    public string Datenaissance
    {
        get { return datenaissance; }
        set { datenaissance = value; }
    }

    public Detail  Address
    {
        get { return address; }
        set { address = value ?? throw new ArgumentNullException(nameof(value)); }
    }

    public DateTime Today
    {
        get { return today; }
        set { today = value; }
    }

    public DateTime Date()
    {
        DateTime date = DateTime.ParseExact(datenaissance, "dd/MM/yyyy", null);
        return date;
    }
    public int YearsOld()
    {
        
        DateTime date = DateTime.ParseExact(datenaissance, "dd/MM/yyyy", null);
        if (today.Month < date.Month)
        {
            return (today.Year-date.Year)-1;
        }
        if (today.Month == date.Month && today.Day < date.Day)
        {
            return (today.Year-date.Year)-1;
        }
        else
        {
            return (today.Year - date.Year);
        }
        
    }
}