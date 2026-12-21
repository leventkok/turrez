using System;
using System.ComponentModel.DataAnnotations;
namespace TurRez.Domain.Entities;


public class Otel
{

	
	public int Id { get; set; }

	[StringLength(100, MinimumLength =2, ErrorMessage = "Otel adı 2 ile 100 karakter arasında olmalı")]
	public required string Ad { get; set; }

	[StringLength(50, MinimumLength =2, ErrorMessage = "Şehir adı 2 ile 50 karakter arasında olmalı")]
	public required string Sehir { get; set; }

	[Range(1,5, ErrorMessage ="Yıldız 1 ile 5 arasında olmalı")]
	public int Yildiz { get; set; }

	[Range(1, 1_000_000, ErrorMessage = "Fiyat 1 ile 1.000.000 arasında olmalı")]
	public decimal GecelikFiyat { get; set; }


	public List<OdaTipi> OdaTipleri { get; set; } = [];
}
