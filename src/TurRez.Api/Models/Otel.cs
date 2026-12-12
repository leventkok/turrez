using System;


namespace TurRez.Api.Models;


public class Otel
{
	public int Id { get; set; }
	public required string Ad { get; set; }
	public required string Sehir { get; set; }
	public int Yildiz { get; set; }
	public decimal GecelikFiyat { get; set; }
}
