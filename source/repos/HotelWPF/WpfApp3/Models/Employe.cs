namespace WpfApp3.Models
{
	public class Employe
	{
		public int Id { get; set; }
		public string Matricule { get; set; }
		public string Nom { get; set; } 
		public string Prenom { get; set; } 
		public string Tel { get; set; }
		public string Mail { get; set; }
		public double Salaire { get; set; }
		public DateTime DateAmbauche { get; set; }
	}
}
