//if else bloklarıyla hesap makinesi yapımı
{ 
    Console.Write("Lütfen yapmak istediğiniz işlemi giriniz \n1-Toplama\n2-Çıkarma\n3-Çarpma\n4-Bölme\nSeçiminiz: ");

    string secim = Console.ReadLine();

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

    if (secim == "3")
    {
        Console.Write("Çarpmak istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Çarpmak istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"Çarpım: {sayi1} * {sayi2} = {sayi1 * sayi2}");
    }

    if (secim == "4")
    {

        Console.Write("Bölmek istediğiniz ilk sayıyı giriniz: ");

        double sayi1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Bölmek istediğiniz ikinci sayıyı giriniz: ");

        double sayi2 = Convert.ToDouble(Console.ReadLine());

        if (sayi2 == 0)
        {
            Console.WriteLine("Bir sayıyı 0'a bölemezsiniz.");
            return;
        }
        else
        {
            Console.WriteLine($"Bölüm: {sayi1} / {sayi2} = {sayi1 / sayi2}");
        }

    }
}

//switch case bloklarıyla hesap makinesi yapımı

Console.Write("Lütfen yapmak istediğiniz işlemi giriniz \n1-Toplama\n2-Çıkarma\n3-Çarpma\n4-Bölme\nSeçiminiz: ");

string secim1 = Console.ReadLine();

switch (secim1)
{
    case "1":
        Console.Write("Toplamak istediğiniz ilk sayıyı giriniz: ");
        double sayi1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Toplamak istediğiniz ikinci sayıyı giriniz: ");
        double sayi2 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Toplam: {sayi1} + {sayi2} = {sayi1 + sayi2}");
        break;
    case "2":
        Console.Write("Çıkarmak istediğiniz ilk sayıyı giriniz: ");
        double sayi3 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Çıkarmak istediğiniz ikinci sayıyı giriniz: ");
        double sayi4 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Fark: {sayi3} - {sayi4} = {sayi3 - sayi4}");
        break;
    case "3":
        Console.Write("Çarpmak istediğiniz ilk sayıyı giriniz: ");
        double sayi5 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Çarpmak istediğiniz ikinci sayıyı giriniz: ");
        double sayi6 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Çarpım: {sayi5} * {sayi6} = {sayi5 * sayi6}");
        break;
    case "4":
        Console.Write("Bölmek istediğiniz ilk sayıyı giriniz: ");
        double sayi7 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Bölmek istediğiniz ikinci sayıyı giriniz: ");
        double sayi8 = Convert.ToDouble(Console.ReadLine());
        if (sayi8 == 0)
        {
            Console.WriteLine("Bir sayıyı 0'a bölemezsiniz.");
            return;
        }
        else
        {
            Console.WriteLine($"Bölüm: {sayi7} / {sayi8} = {sayi7 / sayi8}");
        }
        break;
    default:
        Console.WriteLine("Geçersiz seçim yaptınız.");
        break;
}