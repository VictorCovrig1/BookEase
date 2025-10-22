using CountryData.Standard;

namespace BookEase.Client.Services
{
    public class CountryService
    {
        private readonly CountryHelper _helper;

        public CountryService(CountryHelper helper)
        {
            _helper = helper;
        }

        public async Task<IEnumerable<Country>> GetCountryDataAsync()
        {
            var countries = _helper.GetCountryData();
            return await Task.FromResult(countries);
        }
    }
}
