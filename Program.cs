/*
 * Created by SharpDevelop.
 * User: Usuario
 * Date: 17/4/2026
 * Time: 11:31 p. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.IO;

namespace TallerDesafíosIUJO
{
	class Program
	{
		public static void Main(string[] args)
		{
			Console.WriteLine("====Iniciando Desafíos del Taller====");
			
			Desafio1();
			Desafio2();
			Desafio3();
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
		
		//DESAFÍO 1: validación de seguridad y manejo de strings
		public static void Desafio1(){
				
				Console.WriteLine("Primer Desafío");
				
				string datos = "   Fabiana;clave:123";
				
				string datosLimpios = datos.Trim();
				
				//Separamos usuario y clave usando ;
				string[] partes = datosLimpios.Split(';');
				string nombre = partes[0].Trim().ToUpper();
				string clave = partes[1].Trim().ToLower().Replace(':',' ');
				
				Console.WriteLine(datos);
				Console.WriteLine(datosLimpios);
				
				//Verificamos si la clave tiene el patrón inseguro
				if(clave.Contains("123")){
					
					using (StreamWriter sw = new StreamWriter("Seguridad.txt",true)){
						
						sw.WriteLine("Clave débil detectada");
					}
					
					Console.WriteLine("Alerta: se detectó una clave débil y se guardo el aviso");
					
				}
				
				else{
					
					Console.WriteLine("La clave es segura");
					
				}
				
				Console.WriteLine(string.Format("nombre: {0} | clave: {1}", nombre, clave));
				
		}
		
		//DESAFÍO 2: Clonación de archivos
		public static void Desafio2(){
			
			Console.WriteLine("\n Segundo Desafío");
			
			string origen = "avatar.jpg";
			string destino = "respaldo.jpg";
			
			if (File.Exists(origen)){
				
				//Lectura y escritura de byte a byte
				using (FileStream fsOrigen = new FileStream(origen, FileMode.Open, FileAccess.Read))
					using (FileStream fsDestino = new FileStream(destino, FileMode.Create, FileAccess.Write)){
					
					byte[] buffer = new Byte[1024];
					int bytesLeidos;
					
					//Ciclo while de lectura y transferencia de datos
					while ((bytesLeidos = fsOrigen.Read(buffer, 0, buffer.Length))>0){
						
						fsDestino.Write(buffer, 0, bytesLeidos);
						
					}
				
				}
				Console.WriteLine("Imagen clonada byte a byte con éxito");
			}
			
			else{
				
				Console.WriteLine("Error: No se encontró el archivo avatar.jpg");
			}
			
		}
		
		//DESAFÍO 3: Gestión de archivos por tamaño y extensión
		public static void Desafio3(){
			
			
			Console.WriteLine("\n Tercer Desafío");
			
			string rutaCarpeta = AppDomain.CurrentDomain.BaseDirectory;
			string[] archivos = Directory.GetFiles(rutaCarpeta);
			
			foreach (string archivo in archivos){
				
				FileInfo info = new FileInfo(archivo);
				
				// funciona cuando pesa más de 5KB (5120 bytes)
				// Y No es uno de los archivos esenciales del proyecto
				// si borramos info.Extension != ".jpg" de inmediato se borra la imagen
				
				if (info.Length > 5120 && info.Name != "Seguridad.txt" && info.Extension != ".exe" && info.Extension != ".jpg" && info.Extension != ".pdb"){
					
					Console.WriteLine("Borrando archivo pesado: " +info.Name);
					info.Delete();
				}
			}
		}
	}
}
