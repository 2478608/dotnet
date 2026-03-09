using ServiceContracts;

namespace Services
{
    public class CitiesService : ICityServices
    {
        private List<string> _cities ;

        public CitiesService()
        {
            _cities = new List<string>()
            {
                "London",
                "Paris",
                "New York",
                "Tokyo",
                "Sydney"
            };            
        }

        public List<string> GetCities()
        {
            return _cities;
        }




    }
}
