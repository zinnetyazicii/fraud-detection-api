public class IslemVerisi
{
    public float Tutar { get; set; }
    public float IslemSaati { get; set; } 
    
    // Yanına ? ekledik, böylece hata gidecek
    public string? Konum { get; set; } 
    
    public bool SupheliMi { get; set; } 
}

public class TahminSonucu
{
    // Buraya da ? ekleyelim ki tahmin sonucu henüz oluşmadıysa hata vermesin
    public double[]? Tahmin { get; set; }
}