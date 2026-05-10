using Microsoft.ML;
using Microsoft.ML.TimeSeries;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/kontrol-et", (IslemVerisi yeniIslem) =>
{
    try 
    {
        var mlContext = new MLContext();

        // 1. Veri miktarını artırarak modeli kararlı hale getirdik
        var gecmisVeriler = new List<IslemVerisi>
        {
            new IslemVerisi { Tutar = 100 }, new IslemVerisi { Tutar = 110 },
            new IslemVerisi { Tutar = 120 }, new IslemVerisi { Tutar = 115 },
            new IslemVerisi { Tutar = 105 }, new IslemVerisi { Tutar = 130 },
            new IslemVerisi { Tutar = 125 }, new IslemVerisi { Tutar = 118 },
            new IslemVerisi { Tutar = 112 }, new IslemVerisi { Tutar = 122 },
            new IslemVerisi { Tutar = 108 }, new IslemVerisi { Tutar = 128 }
        };

        var veriView = mlContext.Data.LoadFromEnumerable(gecmisVeriler);

        var pipeline = mlContext.Transforms.DetectIidSpike(
            outputColumnName: nameof(TahminSonucu.Tahmin),
            inputColumnName: nameof(IslemVerisi.Tutar),
            confidence: 95.0,
            pvalueHistoryLength: 5);

        var model = pipeline.Fit(veriView);
        var engine = mlContext.Model.CreatePredictionEngine<IslemVerisi, TahminSonucu>(model);
        var sonuc = engine.Predict(yeniIslem);

        bool anomaliMi = sonuc.Tahmin != null && sonuc.Tahmin[0] == 1;
        bool limitAsimi = yeniIslem.Tutar > 10000;
        bool riskli = anomaliMi || limitAsimi;

        string mesaj = riskli 
            ? (limitAsimi ? "Yüksek tutar limiti aşıldı!" : "Yapay zeka şüpheli hareket tespit etti!") 
            : "İşlem güvenli.";

        return Results.Ok(new { 
            Durum = riskli ? "Şüpheli" : "Güvenli", 
            Aciklama = mesaj,
            RiskSkoru = sonuc.Tahmin?[1] ?? 0
        });
    }
    catch (Exception ex)
    {
        // Eğer ML kısmında bir hata olursa sistem çökmez, kural tabanlı devam eder.
        bool limitAsimi = yeniIslem.Tutar > 10000;
        return Results.Ok(new { 
            Durum = limitAsimi ? "Şüpheli" : "Güvenli", 
            Aciklama = limitAsimi ? "Yüksek tutar uyarısı (Kural Tabanlı)" : "İşlem normal (Kural Tabanlı)",
            HataDetay = "ML Modeli Isınma Aşamasında"
        });
    }
});

app.Run();