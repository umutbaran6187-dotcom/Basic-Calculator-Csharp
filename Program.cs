char tekrar;
bool devam=true;
int sayi1,sayi2;
while(devam){
Console.Clear();
Console.Write("1.Sayiyi Giriniz.");
sayi1=int.Parse(Console.ReadLine());
Console.Write("2.Sayiyi Giriniz.");
sayi2=int.Parse(Console.ReadLine());
Console.WriteLine("Hangi işlemi yapmak istiyorsunuz.");
Console.WriteLine("+");
Console.WriteLine("-");
Console.WriteLine("/");
Console.WriteLine("*");
char islem=char.Parse(Console.ReadLine());
if (islem == '+')
{
    int toplam=sayi1+sayi2;
    Console.WriteLine(toplam);
}
else if (islem == '-')
{
    int cikar=sayi1-sayi2;
    Console.WriteLine(cikar);
}
else if (islem == '/')
{
    double bol=(double)sayi1/sayi2;
    Console.WriteLine(bol);
}
else if (islem == '*')
{
    int carp=sayi1*sayi2;
    Console.WriteLine(carp);
}
Console.WriteLine("Başka Bir İşlem Yapmak İstiyormusunuz? E---/---H");
tekrar=char.Parse(Console.ReadLine());
if (tekrar == 'E' || tekrar == 'e')
{
devam=true;
}
else
{
devam=false;
Console.WriteLine("Program Kapatılıyor");
}
}


    

