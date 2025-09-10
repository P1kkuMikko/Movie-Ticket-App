namespace BaseConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string name = "";
            int age = 0;
            int ticketType = 0;
            double originalPrice = 0;
            double finalPrice = 0;
            string ticketTypeName = "";

            while (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Anna nimesi:");
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Nimi ei voi olla tyhjä. Yritä uudelleen.");
                }
            }

            bool validAge = false;
            while (!validAge)
            {
                Console.WriteLine("Anna ikäsi:");
                string ageInput = Console.ReadLine();

                if (int.TryParse(ageInput, out age) && age > 0)
                {
                    validAge = true;
                }
                else
                {
                    Console.WriteLine("Ikä tulee olla positiivinen kokonaisluku. Yritä uudelleen.");
                }
            }

            bool validTicketType = false;
            while (!validTicketType)
            {
                Console.WriteLine("Valitse lipputyyppi:");
                Console.WriteLine("1: Lastenlippu (alle 12-vuotiaille)");
                Console.WriteLine("2: Aikuisten lippu (12-64-vuotiaille)");
                Console.WriteLine("3: Seniorilippu (65-vuotiaille ja vanhemmille)");

                string ticketInput = Console.ReadLine();

                if (int.TryParse(ticketInput, out ticketType) && ticketType >= 1 && ticketType <= 3)
                {
                    switch (ticketType)
                    {
                        case 1:
                            if (age < 12)
                            {
                                validTicketType = true;
                                originalPrice = 5;
                                ticketTypeName = "lastenlipun";
                                Console.WriteLine($"Lastenlippu maksaa {originalPrice:0.00} €");
                            }
                            else
                            {
                                Console.WriteLine("Lastenlippu on tarkoitettu alle 12-vuotiaille. Valitse toinen lipputyyppi.");
                            }
                            break;

                        case 2:
                            if (age >= 12 && age <= 64)
                            {
                                validTicketType = true;
                                originalPrice = 10;
                                ticketTypeName = "aikuisten lipun";
                                Console.WriteLine($"Aikuisten lippu maksaa {originalPrice:0.00} €");
                            }
                            else
                            {
                                Console.WriteLine("Aikuisten lippu on tarkoitettu 12-64-vuotiaille. Valitse toinen lipputyyppi.");
                            }
                            break;

                        case 3:
                            if (age >= 65)
                            {
                                validTicketType = true;
                                originalPrice = 7;
                                ticketTypeName = "seniorilipun";
                                Console.WriteLine($"Seniorilippu maksaa {originalPrice:0.00} €");
                            }
                            else
                            {
                                Console.WriteLine("Seniorilippu on tarkoitettu 65-vuotiaille ja vanhemmille. Valitse toinen lipputyyppi.");
                            }
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Virheellinen valinta. Valitse 1, 2 tai 3.");
                }
            }

            finalPrice = originalPrice;

            Console.WriteLine("Onko sinulla alennuskoodi? (Kyllä/Ei)");

            string hasDiscountCode = Console.ReadLine();

            if (hasDiscountCode.Equals("Kyllä", StringComparison.OrdinalIgnoreCase) ||
                hasDiscountCode.Equals("K", StringComparison.OrdinalIgnoreCase))
            {
                bool validCode = false;
                while (!validCode)
                {
                    Console.WriteLine("Syötä alennuskoodi (tai kirjoita 'Peruuta' palataksesi):");
                    string discountCode = Console.ReadLine();

                    if (discountCode.Equals("ALE20", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Alennuskoodi hyväksytty! Saat 20 % alennusta.");
                        finalPrice = originalPrice * 0.8;
                        validCode = true;
                    }
                    else if (discountCode.Equals("Peruuta", StringComparison.OrdinalIgnoreCase) ||
                             discountCode.Equals("Ei", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Alennuskoodin käyttö peruutettu.");
                        validCode = true;
                    }
                    else
                    {
                        Console.WriteLine("Virheellinen alennuskoodi. Yritä uudelleen tai kirjoita 'Peruuta'.");
                    }
                }
            }

            if (finalPrice == originalPrice)
            {
                Console.WriteLine($"Hei {name}, valitsit {ticketTypeName}. Hinta: {finalPrice:0.00} €.");
            }
            else
            {
                Console.WriteLine($"Hei {name}, valitsit {ticketTypeName}. Alkuperäinen hinta: {originalPrice:0.00} €. Alennettu hinta: {finalPrice:0.00} €");
            }
        }

    }
}