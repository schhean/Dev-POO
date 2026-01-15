public class Dossier
{
    private string nom_dossier;

    public Dossier(string nom)
    {
        nom_dossier = nom;
    }

    public void AfficherNom()
    {
        Console.WriteLine("└─ " + nom_dossier);
    }
}

public class Fichier
{
    private string nom_fichier;

    public Fichier(string nom)
    {
        nom_fichier = nom;
    }

    public void AfficherNom()
    {
        Console.WriteLine("└─ " + nom_fichier);
    }
}

class TestClass
{
    string[] names =
    {
        "/home/josh/project/app/src/index.js",
        "/home/peter/.bashrc",
        "/home/josh/project/app/images/logo1.png",
        "/home/josh/project/app/images/logo2.png",
        "/home/peter/.profile",
        "/home/peter/test",
        "/var/log",
        "/usr/lib/node14",
        "/home/josh/project/app/test.jpg",
        "/home/josh/project/app/images/logo3.png",
        "/opt/apache2",
        "/etc/hosts"
    };

    // HelloWorld(Console.log())

    static void Main(string[] args)
    {

        TestClass monObjet = new TestClass();

        for (int i = 0; i < monObjet.names.Length; i++)
        {
            if (i == 0)
            {
                string premierChemin = monObjet.names[i];
                string[] subs = premierChemin.Split('/');
                for (int x = 1; x < subs.Length; x++)
                {
                    string indentation = new string(' ', x * 4);

                    bool isFichier = subs[x].Contains(".");

                    Console.Write("|" + indentation);
                    if (isFichier)
                    {
                        Fichier fichier = new Fichier(subs[x]);
                        fichier.AfficherNom();
                    }
                    else
                    {
                        Dossier dossier = new Dossier(subs[x]);
                        dossier.AfficherNom();
                    }
           
                }
            }
        }
    }
}