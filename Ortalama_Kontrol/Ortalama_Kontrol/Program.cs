Console.Write("Öğrencinin 1. sınav notunu giriniz: ");

double sinav1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Öğrencinin 2. sınav notunu giriniz: ");

double sinav2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Öğrencinin sözlü notunu giriniz: ");

double sozlu = Convert.ToDouble(Console.ReadLine());

if (sinav1 < 0 || sinav1 > 100 || sinav2 < 0 || sinav2 > 100 || sozlu < 0 || sozlu > 100)
{
    Console.WriteLine("Notlar 0 ile 100 arasında olmalıdır.");
    return;
}

double ortalama = (sinav1 + sinav2 + sozlu) / 3;

if (ortalama < 25)
{
    Console.WriteLine("Öğrencinin not aralığı: 0");
}
else if (ortalama < 45)
{
    Console.WriteLine("Öğrencinin not aralığı: 1");
}
else if (ortalama < 55)
{
    Console.WriteLine("Öğrencinin not aralığı: 2");
}
else if (ortalama < 70)
{
    Console.WriteLine("Öğrencinin not aralığı: 3");
}
else if (ortalama < 85)
{
    Console.WriteLine("Öğrencinin not aralığı: 4");
}
else
{
    Console.WriteLine("Öğrencinin not aralığı: 5");
}
