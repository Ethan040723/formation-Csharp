namespace ConsoleApp1;

public class Detail
{
    private string rue1;

    private int code;

    private string ville;

    public Detail(string rue1, int code, string ville)
    {
        this.rue1 = rue1;
        this.code = code;
        this.ville = ville;
    }

    public string Rue
    {
        get => rue1;
        set => rue1 = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int Codepostal
    {
        get => code;
        set => code = value;
        
    }
    public string Ville
    {
        get => ville;
        set => ville = value;
    }
}