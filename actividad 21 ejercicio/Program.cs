using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace actividad_21_ejercicio
{
	public class Animal
	{
		private int codigo;
		private string nombre;
		private int edad;
		private double peso;
		private DateTime fechadenacimiento;
		private double temperatura;
		private string propietario;
		private string telefono;

		public int Codigo
		{
			get { return codigo; }
			set { codigo = value; }

		}
		public string Nombre
		{
			get { return nombre; }
			set { nombre = value; }

		}
		public int Edad
		{
			get { return edad; }
			set { edad = value; }

		}
		public double Peso
		{
			get { return peso; }
			set { peso = value; }

		}
		public DateTime FechaDeNacimiento
		{
			get { return fechadenacimiento; }
			set { fechadenacimiento = value; }
		}
		public double Temperatura
		{
			get { return temperatura; }
			set { temperatura = value; }
		}
		public string Propietario
		{
			get { return propietario; }
			set { propietario = value; }
		}
		public string Telefono
		{
			get { return telefono; }
			set { telefono = value; }
		}

		public virtual void MostrarDatos()
		{
			Console.WriteLine($"codigo: {Codigo} Nombre: {Nombre}  Edad: {Edad} Peso: {Peso} fecha de nacimiento: {FechaDeNacimiento}  Temperatura: {Temperatura} Propietario: {Propietario}  Telefono: {Telefono}");

		}
		
	}
	internal class Program
	{

		static void Main(string[] args)
		{
			Dictionary<string, Animal > animales = new Dictionary<string, Animal >();
			int opcion =0;
			do
			{
				
				Console.WriteLine("Bienvenido al sistema de registro veterinario: ");
				Console.ReadLine();
				Console.WriteLine("Eliga una opcion: ");
				Console.WriteLine("1. Registrar mascota: ");
				Console.WriteLine("2. Mostrar registro: ");
				Console.WriteLine("3. Buscar mascota: ");			
				Console.WriteLine("4. Guardar informacion en archivo: ");
				Console.WriteLine("5. salir: ");

				if(int.TryParse(Console.ReadLine(), out opcion))

				switch(opcion)
				{
					case 1:
							
						break;
					case 2:
						Console.WriteLine("ingrese el codigo del animalito, para mostrar informacion: ");
						break;
					case 3:
						Console.WriteLine("ingrese el codigo del animalito para inciar busqueda: ");
						break;
					case 4:
						Console.WriteLine("la informacion ya se encuentra guardada: ");
						break;
					case 5:
						Console.WriteLine("Gracias por utilizar el sistema: ");
						break;
					default:
						Console.WriteLine("ingreso un opcion invalida: ");
						break;
				}

			} while (opcion != 5);

		}
	}

}
