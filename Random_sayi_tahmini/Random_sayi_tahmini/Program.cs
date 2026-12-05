Random rnd = new Random();
int sayi = rnd.Next(1, 101);
int hak = 5;
bool bildi = false;

Console.WriteLine("1 ile 100 arasında bir sayı tuttum. Toplam 5 hakkınız var.");

while (hak > 0 && !bildi)
{
    Console.Write("Tahmininiz: ");
    int tahmin = int.Parse(Console.ReadLine());
    hak--;

    if (tahmin == sayi)
    {
        bildi = true;
    }
    else if (tahmin < sayi)
    {
        Console.WriteLine($"Daha büyük bir sayı söyleyin. Kalan hakkınız: {hak}");
    }
    else
    {
        Console.WriteLine($"Daha küçük bir sayı söyleyin. Kalan hakkınız: {hak}");
    }
}

if (bildi)
    Console.WriteLine("Tebrikler! Doğru tahmin ettiniz.");
else
    Console.WriteLine($"Üzgünüm, hakkınız bitti. Doğru sayı {sayi} idi.");