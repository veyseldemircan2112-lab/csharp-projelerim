//if else bloklarıyla hesap makinesi yapımı

string secim;
do
{
    Console.Write("Lütfen yapmak istediğiniz işlemi giriniz \n1-Toplama\n2-Çıkarma\n3-Çarpma\n4-Bölme\n0-Çıkış\nSeçiminiz: ");

    secim = Console.ReadLine();

    if (secim != "1" && secim != "2" && secim != "3" && secim != "4" && secim != "0")
    {
        Console.WriteLine("Geçersiz seçim yaptınız.");
        continue;
    }

    if (secim == "1")
    {
        Console.Write("Toplamak istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Toplamak istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Toplam: {sayi1} + {sayi2} = {sayi1 + sayi2}");
    }

    else if (secim == "2")
    {
        Console.Write("Çıkarmak istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Çıkarmak istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Fark: {sayi1} - {sayi2} = {sayi1 - sayi2}");
    }

    else if (secim == "3")
    {
        Console.Write("Çarpmak istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Çarpmak istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Çarpım: {sayi1} * {sayi2} = {sayi1 * sayi2}");
    }

    else if (secim == "4")
    {

        Console.Write("Bölmek istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Bölmek istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        if (sayi2 == 0)
        {
            Console.WriteLine("Bir sayıyı 0'a bölemezsiniz.");

        }
        else
        {
            Console.WriteLine($"Bölüm: {sayi1} / {sayi2} = {sayi1 / sayi2}");
        }

    }

} while (secim != "0");

Console.WriteLine("Hesap makinesinden çıkış yapılıyor...");


//switch case bloklarıyla hesap makinesi yapımı

string secim1;
do
{
    Console.Write("Lütfen yapmak istediğiniz işlemi giriniz \n1-Toplama\n2-Çıkarma\n3-Çarpma\n4-Bölme\n0-Çıkış\nSeçiminiz: ");

    secim1 = Console.ReadLine();

    switch (secim1)
    {
        case "1":
            {
                Console.Write("Toplamak istediğiniz ilk sayıyı giriniz: ");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Toplamak istediğiniz ikinci sayıyı giriniz: ");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"Toplam: {sayi1} + {sayi2} = {sayi1 + sayi2}");
                break;
            }
        case "2":
            {
                Console.Write("Çıkarmak istediğiniz ilk sayıyı giriniz: ");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Çıkarmak istediğiniz ikinci sayıyı giriniz: ");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"Fark: {sayi1} - {sayi2} = {sayi1 - sayi2}");
                break;
            }
        case "3":
            {
                Console.Write("Çarpmak istediğiniz ilk sayıyı giriniz: ");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Çarpmak istediğiniz ikinci sayıyı giriniz: ");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine($"Çarpım: {sayi1} * {sayi2} = {sayi1 * sayi2}");
                break;
            }
        case "4":
            {
                Console.Write("Bölmek istediğiniz ilk sayıyı giriniz: ");
                double sayi1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Bölmek istediğiniz ikinci sayıyı giriniz: ");
                double sayi2 = Convert.ToDouble(Console.ReadLine());
                if (sayi2 == 0)
                {
                    Console.WriteLine("Bir sayıyı 0'a bölemezsiniz.");

                }
                else
                {
                    Console.WriteLine($"Bölüm: {sayi1} / {sayi2} = {sayi1 / sayi2}");
                }
                break;
            }
        case "0":
            {
                Console.WriteLine("Hesap makinesinden çıkış yapılıyor...");
                break;
            }
        default:
            Console.WriteLine("Geçersiz seçim yaptınız.");
            break;
    }
} while (secim1 != "0");

