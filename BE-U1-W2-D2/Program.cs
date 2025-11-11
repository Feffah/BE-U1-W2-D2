using BE_U1_W2_D2;

CV curriculum = new CV();

Console.WriteLine("""

1. Crea il tuo curriculum

""");

int scelta = int.Parse(Console.ReadLine());


List<CV> Info = new List<CV>();
switch (scelta)
{
    case 1:
        try
        {
            CV cv = new CV();

            Console.WriteLine("\nINFORMAZIONI PERSONALI");

            do
            {
                Console.WriteLine("\nNome:");
                cv.InformazioniPersonali.Nome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Nome))
                {
                    Console.WriteLine("Campo vuoto, inserisci il tuo nome");
                }
            } while (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Nome));



            Console.WriteLine("\nInserisci il tuo Cognome:");
            cv.InformazioniPersonali.Cognome = Console.ReadLine();

            Console.WriteLine("\nInserisci il tuo Telefono:");
            cv.InformazioniPersonali.Telefono = Console.ReadLine();

            Console.WriteLine("\nInserisci la tua Email:");
            cv.InformazioniPersonali.Email = Console.ReadLine();

            Info.Add(cv);
        }

        catch (FormatException ex)
        
        { 
            Console.WriteLine("Errore nell'inserimento dei dati");
        }
        break;
}