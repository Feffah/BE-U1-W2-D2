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

            do //NOME
            {
                Console.WriteLine("\nNome:");
                cv.InformazioniPersonali.Nome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Nome))
                {
                    Console.WriteLine("Campo vuoto, inserisci il tuo nome");
                }
            } while (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Nome));




            do//COGNOME
            {
                Console.WriteLine("\nCognome:");
                cv.InformazioniPersonali.Cognome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Cognome))
                {
                    Console.WriteLine("Campo vuoto, inserisci il tuo cognome");
                }
            } while (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Cognome));



            do//TELEFONO
            {
                Console.WriteLine("\nTelefono:");
                cv.InformazioniPersonali.Telefono = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Telefono))
                {
                    Console.WriteLine("Campo vuoto, inserisci il tuo numero di telefono");
                }else if (cv.InformazioniPersonali.Telefono.Length != 10)
                {
                    Console.WriteLine("Numero di telefono non valido");
                }
            } while (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Telefono) || cv.InformazioniPersonali.Telefono.Length != 10));



            do//EMAIL
            {
                Console.WriteLine("\nEmail:");
                cv.InformazioniPersonali.Email = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Email))
                {
                    Console.WriteLine("Campo vuoto, inserisci la tua mail");

                }
            } while (string.IsNullOrWhiteSpace(cv.InformazioniPersonali.Email));


            Info.Add(cv);
        }

        catch (FormatException ex)
        
        { 
            Console.WriteLine("Errore nell'inserimento dei dati");
        }
        break;
}