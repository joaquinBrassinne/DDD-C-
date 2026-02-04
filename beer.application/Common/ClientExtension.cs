using beer.domain.Entities;


namespace beer.application.Common
{
    public static class ClientExtension
    {
        public static string FullName(this Client client)
        {
            return $"{client.Name} {client.LastName}";
        }
    }
}
