namespace Caracteristicas
{
    public class Coordenadas
    {
        public string lat {get; set; }
        public string lng {get; set; }
    }
    public class Domicilio
    {
        public string street {get; set; }
        public string suite {get; set; }
        public string city {get; set; }
        public string zipcode {get; set; }
        public Coordenadas geo {get; set; }
    }   
    public class Usuario
    {
        public int id {get; set; }
        public string name {get; set; }
        public string username {get; set; }
        public string email {get; set; }
        public Domicilio address {get; set; }
    }
}
