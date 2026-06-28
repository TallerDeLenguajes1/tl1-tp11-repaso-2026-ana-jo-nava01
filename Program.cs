using System.Text.Json;
using Microsoft.VisualBasic;

//Leo el archivo productos1.json
string path = "productos1.json";
if(!File.Exists(path)) {
    Console.WriteLine("Ese archivo no existe");
} else
{
    string json = File.ReadAllText(path);
    //Deserealizo el contenido a una lista
    List<Producto> lista_productos = JsonSerializer.Deserialize<List<Producto>>(json);
    
    //Genero nueva lista con la informacion pedida
    List<ProductoInfo> lista_info = new List<ProductoInfo>();
    foreach(var producto in lista_productos)
    {
        ProductoInfo info = new ProductoInfo();
        info.Nombre = producto.Nombre;
        if(producto.Stock < 3)
        {
            info.NecesitaRepo = true;
        } else
        {
            info.NecesitaRepo = false;
        }
        info.ValorTotalStock = producto.Stock * producto.Precio;
        lista_info.Add(info);
    }

    //Serializo la lista nueva a un json
    string serializado = JsonSerializer.Serialize(lista_info);
    File.WriteAllText("Reporte.json", serializado);
}

//Creo la clase que corresponde a la clase presente en el archivo json
public class Producto
{
    public int Id{ get; set; }
    public string Nombre{ get; set; }
    public double Precio{ get; set; }
    public int Stock{ get; set; }
    public string Categoria{ get; set; }
}

public class ProductoInfo
{
    public string Nombre{ get; set; }
    public double ValorTotalStock{ get; set; }
    public bool NecesitaRepo{ get; set; }
}