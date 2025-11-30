// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
var MioFile = new StreamWriter("C:\\Users\\ataka\\Desktop\\cartella file desktop\\20.1.txt");
for(int i = 100; i > 0; i--)
{
    MioFile.WriteLine("{0}",i);
}
MioFile.Close();
