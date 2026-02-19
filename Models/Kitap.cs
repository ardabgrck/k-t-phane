using Microsoft.AspNetCore.SignalR; 

public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Yazar { get; set; }
    public int Kategori { get; set; }
    public string SayfaSayisi { get; set; }
}