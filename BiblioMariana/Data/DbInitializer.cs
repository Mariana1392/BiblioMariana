using BiblioMariana.Models;



namespace BiblioMariana.Data
{
    public static class DbInitializer
    {
        public static void Seed(BiblioContext ctx)
        {
            if (ctx.Libros.Any() || ctx.Usuarios.Any()) return; 



            var libros = new List<Libro>
{
new() { Titulo = "Cien años de soledad", Autor = "G. G. Márquez", Genero = "Realismo mágico", AnioPublicacion = 1967 },
new() { Titulo = "El amor en los tiempos del cólera", Autor = "G. G. Márquez", Genero = "Novela", AnioPublicacion = 1985 },
new() { Titulo = "La ciudad y los perros", Autor = "M. V. Llosa", Genero = "Novela", AnioPublicacion = 1963 },
};


            var usuarios = new List<Usuario>
{
new() { Nombre = "Mariana López", Direccion = "Cra 1 #2-3", NumeroTelefono = "+57 300 123 4567" },
new() { Nombre = "Dairo Pérez", Direccion = "Calle 4 #5-6", NumeroTelefono = "+57 301 765 4321" }
};


            ctx.Libros.AddRange(libros);
            ctx.Usuarios.AddRange(usuarios);
            ctx.SaveChanges();


            // Un préstamo activo de ejemplo
            ctx.Prestamos.Add(new Prestamo
            {
                LibroId = libros[0].LibroId,
                UsuarioId = usuarios[0].UsuarioId,
                FechaInicio = DateTime.Today.AddDays(-2)
            });


            ctx.SaveChanges();
        }
    }
}